using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using 作业6.Data;
using 作业6.Models;

namespace 作业6.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private const int PageSize = 5;
    private const long MaxFileSize = 2 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private static readonly HashSet<string> AllowedContentTypes = ["image/jpeg", "image/jpg", "image/png", "application/octet-stream"];

    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public StudentsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        searchString = searchString?.Trim();
        pageNumber = Math.Max(pageNumber, 1);

        var query = _context.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(student =>
                student.FirstName.Contains(searchString) ||
                student.LastName.Contains(searchString) ||
                student.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        var students = await query
            .OrderBy(student => student.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return View(new StudentIndexViewModel
        {
            Students = students,
            SearchString = searchString,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            TotalPages = totalPages
        });
    }

    public IActionResult Create() => View();

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id.Value);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student, IFormFile? profileImage)
    {
        string? savedImagePath = null;
        if (profileImage is not null)
        {
            var extension = Path.GetExtension(profileImage.FileName).ToLowerInvariant();

            if (profileImage.Length == 0)
            {
                ModelState.AddModelError(nameof(profileImage), "Бос файлды жүктеу мүмкін емес.");
                return View(student);
            }

            if (profileImage.Length > MaxFileSize)
            {
                ModelState.AddModelError(nameof(profileImage), "Сурет өлшемі 2 МБ-тан аспауы керек.");
                return View(student);
            }

            if (!AllowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(profileImage), "Тек JPG, JPEG немесе PNG суреттерін жүктеуге болады.");
                return View(student);
            }

            var contentType = profileImage.ContentType?.ToLowerInvariant() ?? string.Empty;
            if (!AllowedContentTypes.Contains(contentType))
            {
                ModelState.AddModelError(nameof(profileImage), "Файл түрі JPEG немесе PNG болуы керек.");
                return View(student);
            }

            if (!await IsValidImageContentAsync(profileImage, extension))
            {
                ModelState.AddModelError(nameof(profileImage), "Файлдың мазмұны жарамды JPEG немесе PNG суреті емес.");
                return View(student);
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            var uploadDirectory = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadDirectory);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadDirectory, fileName);

            await using var stream = new FileStream(filePath, FileMode.CreateNew);
            await profileImage.CopyToAsync(stream);
            savedImagePath = $"/uploads/{fileName}";
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        student.ProfileImagePath = savedImagePath;
        _context.Add(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static async Task<bool> IsValidImageContentAsync(IFormFile file, string extension)
    {
        await using var stream = file.OpenReadStream();
        var header = new byte[8];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

        var isJpeg = extension is ".jpg" or ".jpeg" &&
                     bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = extension == ".png" && bytesRead >= 8 &&
                    header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                    header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;

        return isJpeg || isPng;
    }
}
