using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using 作业6.Data;
using 作业6.Models;

namespace 作业6.Controllers;

[Authorize]
public class AnalyticsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnalyticsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var totalStudents = await _context.Students.CountAsync();
        var studentsWithAvatar = await _context.Students.CountAsync(student => student.ProfileImagePath != null && student.ProfileImagePath != "");
        var specialtyCounts = await _context.Students
            .AsNoTracking()
            .GroupBy(student => student.Specialty)
            .Select(group => new SpecialtyCountViewModel
            {
                Specialty = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.Specialty)
            .ToListAsync();

        var recentStudents = await _context.Students
            .AsNoTracking()
            .OrderByDescending(student => student.Id)
            .Take(5)
            .ToListAsync();

        return View(new AnalyticsViewModel
        {
            TotalStudents = totalStudents,
            SpecialtyCount = specialtyCounts.Count,
            StudentsWithAvatar = studentsWithAvatar,
            StudentsWithoutAvatar = totalStudents - studentsWithAvatar,
            SpecialtyCounts = specialtyCounts,
            RecentStudents = recentStudents
        });
    }
}
