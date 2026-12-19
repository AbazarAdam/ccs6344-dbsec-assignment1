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
public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLog;

    public EnrollmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuditLogService auditLog)
    {
        _context = context;
        _userManager = userManager;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index()
    {
        var query = _context.Enrollments.Include(item => item.Student).Include(item => item.Course)
            .ThenInclude(course => course.Lecturer).AsQueryable();

        if (User.IsInRole("Lecturer"))
        {
            var userId = _userManager.GetUserId(User);
            query = query.Where(item =>
                item.Course.Lecturer != null && item.Course.Lecturer.UserId == userId);
        }

        return View(await query.OrderBy(item => item.Semester)
            .ThenBy(item => item.Student.StudentNumber)
            .AsNoTracking()
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var enrollment = await _context.Enrollments
            .Include(item => item.Student)
            .Include(item => item.Course)
                .ThenInclude(course => course.Lecturer)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.EnrollmentId == id);

        if (enrollment is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Lecturer"))
        {
            var userId = _userManager.GetUserId(User);
            if (enrollment.Course.Lecturer?.UserId != userId)
            {
                return Forbid();
            }
        }

        return View(enrollment);
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View(new Enrollment { Status = "Enrolled" });
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("StudentId,CourseId,Semester,Grade,Status")] Enrollment enrollment)
    {
        if (!IsValidGrade(enrollment.Grade))
        {
            ModelState.AddModelError("Grade", "Grade must be A, A-, B+, B, B-, C+, C, C-, D+, D, E, or F.");
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(enrollment);
        }

        if (await _context.Enrollments.AnyAsync(item =>
            item.StudentId == enrollment.StudentId &&
            item.CourseId == enrollment.CourseId &&
            item.Semester == enrollment.Semester))
        {
            ModelState.AddModelError(string.Empty,
                "This student is already enrolled in this course for this semester.");
            await LoadDropdownsAsync();
            return View(enrollment);
        }

        enrollment.EnrolledAt = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(enrollment.Status))
        {
            enrollment.Status = "Enrolled";
        }

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Create", "Enrollments", enrollment.EnrollmentId.ToString(), null);
        TempData["Success"] = "Enrollment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Edit(int id)
    {
        var enrollment = await _context.Enrollments
            .Include(item => item.Student)
            .Include(item => item.Course)
            .FirstOrDefaultAsync(item => item.EnrollmentId == id);
        if (enrollment is null)
        {
            return NotFound();
        }

        await LoadDropdownsAsync();
        return View(enrollment);
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("EnrollmentId,Semester,Grade,Status")] Enrollment enrollment)
    {
        if (id != enrollment.EnrollmentId)
        {
            return NotFound();
        }

        if (!IsValidGrade(enrollment.Grade))
        {
            ModelState.AddModelError("Grade", "Grade must be A, A-, B+, B, B-, C+, C, C-, D+, D, E, or F.");
        }

        if (!ModelState.IsValid)
        {
            var existingForView = await _context.Enrollments
                .Include(item => item.Student)
                .Include(item => item.Course)
                .FirstOrDefaultAsync(item => item.EnrollmentId == id);
            if (existingForView is null)
            {
                return NotFound();
            }

            existingForView.Semester = enrollment.Semester;
            existingForView.Grade = enrollment.Grade;
            existingForView.Status = enrollment.Status;
            await LoadDropdownsAsync();
            return View(existingForView);
        }

        var existing = await _context.Enrollments.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        if (await _context.Enrollments.AnyAsync(item =>
            item.EnrollmentId != id &&
            item.StudentId == existing.StudentId &&
            item.CourseId == existing.CourseId &&
            item.Semester == enrollment.Semester))
        {
            ModelState.AddModelError(string.Empty,
                "This student is already enrolled in this course for this semester.");
            existing.Semester = enrollment.Semester;
            existing.Grade = enrollment.Grade;
            existing.Status = enrollment.Status;
            await LoadDropdownsAsync();
            return View(existing);
        }

        existing.Semester = enrollment.Semester;
        existing.Grade = enrollment.Grade;
        existing.Status = string.IsNullOrWhiteSpace(enrollment.Status) ? "Enrolled" : enrollment.Status;
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Update", "Enrollments", id.ToString(), null);
        TempData["Success"] = "Enrollment updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _context.Enrollments.Include(item => item.Student)
            .Include(item => item.Course).AsNoTracking()
            .FirstOrDefaultAsync(item => item.EnrollmentId == id);
        return enrollment is null ? NotFound() : View(enrollment);
    }

    [Authorize(Roles = "Admin,Registrar")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment is null)
        {
            return NotFound();
        }

        try
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync("Delete", "Enrollments", id.ToString(), null);
            TempData["Success"] = "Enrollment deleted successfully.";
        }
        catch (DbUpdateException)
        {
            _context.Entry(enrollment).State = EntityState.Detached;
            await _auditLog.LogAsync("DeleteBlocked", "Enrollments", id.ToString(), "FK constraint prevented deletion");
            TempData["Error"] = "Cannot delete enrollment because it is referenced by other data.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync()
    {
        ViewBag.Students = await _context.Students
            .OrderBy(student => student.StudentNumber)
            .Select(student => new SelectListItem
            {
                Value = student.StudentId.ToString(),
                Text = $"{student.StudentNumber} - {student.FullName}"
            })
            .AsNoTracking()
            .ToListAsync();

        ViewBag.Courses = await _context.Courses
            .OrderBy(course => course.CourseCode)
            .Select(course => new SelectListItem
            {
                Value = course.CourseId.ToString(),
                Text = $"{course.CourseCode} - {course.CourseName}"
            })
            .AsNoTracking()
            .ToListAsync();
    }

    private static bool IsValidGrade(string? grade)
    {
        if (string.IsNullOrWhiteSpace(grade))
        {
            return true;
        }

        return new[] { "A", "A-", "B+", "B", "B-", "C+", "C", "C-", "D+", "D", "E", "F" }
            .Contains(grade.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
