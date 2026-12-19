using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _db;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Admin"))
        {
            ViewBag.Role = "Admin";
            ViewBag.StudentCount = await _db.Students.CountAsync();
            ViewBag.CourseCount = await _db.Courses.CountAsync();
            ViewBag.EnrollmentCount = await _db.Enrollments.CountAsync();
            ViewBag.AuditLogCount = await _db.AuditLogs.CountAsync();
        }
        else if (User.IsInRole("Registrar"))
        {
            ViewBag.Role = "Registrar";
            ViewBag.StudentCount = await _db.Students.CountAsync();
            ViewBag.EnrollmentCount = await _db.Enrollments.CountAsync();
        }
        else if (User.IsInRole("Lecturer"))
        {
            ViewBag.Role = "Lecturer";
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewBag.CourseCount = await _db.Courses.CountAsync(course =>
                course.Lecturer != null && course.Lecturer.UserId == userId);
            ViewBag.EnrollmentCount = await _db.Enrollments.CountAsync(enrollment =>
                enrollment.Course.Lecturer != null &&
                enrollment.Course.Lecturer.UserId == userId);
        }
        else
        {
            ViewBag.Role = "Unknown";
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
