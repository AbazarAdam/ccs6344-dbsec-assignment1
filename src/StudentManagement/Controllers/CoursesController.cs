using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[Authorize(Roles = "Admin,Registrar,Lecturer")]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLog;

    public CoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuditLogService auditLog)
    {
        _context = context;
        _userManager = userManager;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Courses.Include(course => course.Lecturer).AsQueryable();

        if (User.IsInRole("Lecturer"))
        {
            var userId = _userManager.GetUserId(User);
            query = query.Where(course => course.Lecturer != null && course.Lecturer.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(course =>
                EF.Functions.Like(course.CourseCode, $"%{term}%") ||
                EF.Functions.Like(course.CourseName, $"%{term}%"));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(course => course.CourseCode).AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _context.Courses
            .Include(item => item.Lecturer)
            .Include(item => item.Enrollments)
                .ThenInclude(enrollment => enrollment.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.CourseId == id);

        if (course is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Lecturer"))
        {
            var userId = _userManager.GetUserId(User);
            if (course.Lecturer?.UserId != userId)
            {
                return Forbid();
            }
        }

        return View(course);
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Create()
    {
        await LoadLecturersAsync();
        return View(new Course());
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("CourseCode,CourseName,Credits,LecturerId")] Course course)
    {
        if (!ModelState.IsValid)
        {
            await LoadLecturersAsync();
            return View(course);
        }

        if (await _context.Courses.AnyAsync(item => item.CourseCode == course.CourseCode))
        {
            ModelState.AddModelError("CourseCode", "Course code already exists.");
            await LoadLecturersAsync();
            return View(course);
        }

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Create", "Courses", course.CourseId.ToString(), null);
        TempData["Success"] = "Course created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        await LoadLecturersAsync();
        return View(course);
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("CourseId,CourseCode,CourseName,Credits,LecturerId")] Course course)
    {
        if (id != course.CourseId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadLecturersAsync();
            return View(course);
        }

        if (await _context.Courses.AnyAsync(item =>
            item.CourseCode == course.CourseCode && item.CourseId != id))
        {
            ModelState.AddModelError("CourseCode", "Course code already exists.");
            await LoadLecturersAsync();
            return View(course);
        }

        var existing = await _context.Courses.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.CourseCode = course.CourseCode;
        existing.CourseName = course.CourseName;
        existing.Credits = course.Credits;
        existing.LecturerId = course.LecturerId;
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Update", "Courses", id.ToString(), null);
        TempData["Success"] = "Course updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses.Include(item => item.Lecturer).AsNoTracking()
            .FirstOrDefaultAsync(item => item.CourseId == id);
        return course is null ? NotFound() : View(course);
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        try
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync("Delete", "Courses", id.ToString(), null);
            TempData["Success"] = "Course deleted successfully.";
        }
        catch (DbUpdateException)
        {
            _context.Entry(course).State = EntityState.Detached;
            await _auditLog.LogAsync("DeleteBlocked", "Courses", id.ToString(), "FK constraint prevented deletion");
            TempData["Error"] = "Cannot delete course with existing enrollments.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLecturersAsync()
    {
        ViewBag.Lecturers = await _context.Lecturers
            .OrderBy(lecturer => lecturer.FullName)
            .Select(lecturer => new SelectListItem
            {
                Value = lecturer.LecturerId.ToString(),
                Text = lecturer.FullName
            })
            .AsNoTracking()
            .ToListAsync();
    }
}
