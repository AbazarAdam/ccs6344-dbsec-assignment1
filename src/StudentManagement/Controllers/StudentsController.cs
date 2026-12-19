using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[Authorize(Roles = "Admin,Registrar")]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLog;

    public StudentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuditLogService auditLog)
    {
        _context = context;
        _userManager = userManager;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Students.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(student =>
                EF.Functions.Like(student.StudentNumber, $"%{term}%") ||
                EF.Functions.Like(student.FullName, $"%{term}%") ||
                EF.Functions.Like(student.Email, $"%{term}%"));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(student => student.StudentNumber).AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.StudentId == id);
        return student is null ? NotFound() : View(student);
    }

    public IActionResult Create()
    {
        return View(new Student { YearOfStudy = 1, Status = "Active" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("StudentNumber,FullName,ICPassport,Email,Phone,Program,YearOfStudy,Status")] Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        if (await _context.Students.AnyAsync(item => item.StudentNumber == student.StudentNumber))
        {
            ModelState.AddModelError("StudentNumber", "Student number already exists.");
            return View(student);
        }

        student.CreatedAt = DateTime.UtcNow;
        student.CreatedByUserId = _userManager.GetUserId(User);
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Create", "Students", student.StudentId.ToString(), null);
        TempData["Success"] = "Student created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _context.Students.FindAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("StudentId,StudentNumber,FullName,ICPassport,Email,Phone,Program,YearOfStudy,Status")] Student student)
    {
        if (id != student.StudentId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(student);
        }

        if (await _context.Students.AnyAsync(item =>
            item.StudentNumber == student.StudentNumber && item.StudentId != id))
        {
            ModelState.AddModelError("StudentNumber", "Student number already exists.");
            return View(student);
        }

        var existing = await _context.Students.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.StudentNumber = student.StudentNumber;
        existing.FullName = student.FullName;
        existing.ICPassport = student.ICPassport;
        existing.Email = student.Email;
        existing.Phone = student.Phone;
        existing.Program = student.Program;
        existing.YearOfStudy = student.YearOfStudy;
        existing.Status = student.Status;

        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Update", "Students", id.ToString(), null);
        TempData["Success"] = "Student updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.StudentId == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        try
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync("Delete", "Students", id.ToString(), null);
            TempData["Success"] = "Student deleted successfully.";
        }
        catch (DbUpdateException)
        {
            _context.Entry(student).State = EntityState.Detached;
            await _auditLog.LogAsync("DeleteBlocked", "Students", id.ToString(), "FK constraint prevented deletion");
            TempData["Error"] = "Cannot delete student with existing enrollments. Delete enrollments first.";
        }

        return RedirectToAction(nameof(Index));
    }
}
