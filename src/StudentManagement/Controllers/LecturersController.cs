using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[Authorize(Roles = "Admin,Registrar")]
public class LecturersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLog;

    public LecturersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuditLogService auditLog)
    {
        _context = context;
        _userManager = userManager;
        _auditLog = auditLog;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Lecturers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(lecturer =>
                EF.Functions.Like(lecturer.FullName, $"%{term}%") ||
                EF.Functions.Like(lecturer.Email, $"%{term}%"));
        }

        ViewBag.Search = search;
        return View(await query.Include(lecturer => lecturer.User)
            .OrderBy(lecturer => lecturer.FullName).AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var lecturer = await _context.Lecturers.Include(item => item.User).AsNoTracking()
            .FirstOrDefaultAsync(item => item.LecturerId == id);
        return lecturer is null ? NotFound() : View(lecturer);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLecturerUsersAsync();
        return View(new Lecturer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FullName,Email,Department,UserId")] Lecturer lecturer)
    {
        if (!ModelState.IsValid)
        {
            await LoadLecturerUsersAsync();
            return View(lecturer);
        }

        if (!string.IsNullOrWhiteSpace(lecturer.UserId) &&
            await _context.Lecturers.AnyAsync(item => item.UserId == lecturer.UserId))
        {
            ModelState.AddModelError("UserId", "This lecturer account is already linked.");
            await LoadLecturerUsersAsync();
            return View(lecturer);
        }

        _context.Lecturers.Add(lecturer);
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Create", "Lecturers", lecturer.LecturerId.ToString(), null);
        TempData["Success"] = "Lecturer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var lecturer = await _context.Lecturers.FindAsync(id);
        if (lecturer is null)
        {
            return NotFound();
        }

        await LoadLecturerUsersAsync(id);
        return View(lecturer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("LecturerId,FullName,Email,Department,UserId")] Lecturer lecturer)
    {
        if (id != lecturer.LecturerId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadLecturerUsersAsync(id);
            return View(lecturer);
        }

        if (!string.IsNullOrWhiteSpace(lecturer.UserId) &&
            await _context.Lecturers.AnyAsync(item =>
                item.UserId == lecturer.UserId && item.LecturerId != id))
        {
            ModelState.AddModelError("UserId", "This lecturer account is already linked.");
            await LoadLecturerUsersAsync(id);
            return View(lecturer);
        }

        var existing = await _context.Lecturers.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.FullName = lecturer.FullName;
        existing.Email = lecturer.Email;
        existing.Department = lecturer.Department;
        existing.UserId = lecturer.UserId;
        await _context.SaveChangesAsync();
        await _auditLog.LogAsync("Update", "Lecturers", id.ToString(), null);
        TempData["Success"] = "Lecturer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var lecturer = await _context.Lecturers.Include(item => item.Courses).AsNoTracking()
            .FirstOrDefaultAsync(item => item.LecturerId == id);
        return lecturer is null ? NotFound() : View(lecturer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var lecturer = await _context.Lecturers.FindAsync(id);
        if (lecturer is null)
        {
            return NotFound();
        }

        try
        {
            _context.Lecturers.Remove(lecturer);
            await _context.SaveChangesAsync();
            await _auditLog.LogAsync("Delete", "Lecturers", id.ToString(), null);
            TempData["Success"] = "Lecturer deleted successfully.";
        }
        catch (DbUpdateException)
        {
            _context.Entry(lecturer).State = EntityState.Detached;
            await _auditLog.LogAsync("DeleteBlocked", "Lecturers", id.ToString(), "FK constraint prevented deletion");
            TempData["Error"] = "Cannot delete lecturer assigned to courses.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLecturerUsersAsync(int? excludeLecturerId = null)
    {
        var users = await _userManager.GetUsersInRoleAsync("Lecturer");
        var linkedUserIds = await _context.Lecturers
            .Where(lecturer => !excludeLecturerId.HasValue || lecturer.LecturerId != excludeLecturerId.Value)
            .Select(lecturer => lecturer.UserId)
            .ToListAsync();

        ViewBag.LecturerUsers = users
            .Where(user => !linkedUserIds.Contains(user.Id))
            .Select(user => new SelectListItem
            {
                Value = user.Id,
                Text = $"{user.FullName} ({user.UserName})"
            })
            .ToList();
    }
}
