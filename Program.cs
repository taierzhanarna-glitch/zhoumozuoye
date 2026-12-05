using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using 作业6.Data;
using 作业6.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddSingleton<PasswordService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();
    context.Database.Migrate();

    if (!context.AdminUsers.Any())
    {
        context.AdminUsers.Add(new 作业6.Models.AdminUser
        {
            Username = "admin",
            DisplayName = "Жүйе әкімшісі",
            PasswordHash = passwordService.Hash("Admin@123456")
        });
        context.SaveChanges();
    }

    if (!context.Students.Any())
    {
        context.Students.AddRange(
            new 作业6.Models.Student { FirstName = "张", LastName = "三", Specialty = "计算机科学" },
            new 作业6.Models.Student { FirstName = "李", LastName = "四", Specialty = "软件工程" },
            new 作业6.Models.Student { FirstName = "王", LastName = "五", Specialty = "信息管理" },
            new 作业6.Models.Student { FirstName = "赵", LastName = "六", Specialty = "计算机科学" },
            new 作业6.Models.Student { FirstName = "陈", LastName = "七", Specialty = "网络工程" },
            new 作业6.Models.Student { FirstName = "刘", LastName = "八", Specialty = "软件工程" });
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
