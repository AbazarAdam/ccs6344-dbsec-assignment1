using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers;

[Authorize(Roles = "Admin")]
public class AuditLogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuditLogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? filterAction,
        string? tableName,
        string? userId,
        DateTime? from,
        DateTime? to,
        int page = 1)
    {
        const int pageSize = 50;
        IQueryable<AuditLog> query = _context.AuditLogs.Include(log => log.User)
            .AsNoTracking()
            .OrderByDescending(log => log.Timestamp);

        if (!string.IsNullOrWhiteSpace(filterAction))
        {
            query = query.Where(log => log.Action == filterAction);
        }

        if (!string.IsNullOrWhiteSpace(tableName))
        {
            query = query.Where(log => log.TableName == tableName);
        }

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(log =>
                log.User != null &&
                log.User.UserName != null &&
                log.User.UserName.Contains(userId));
        }

        if (from.HasValue)
        {
            var fromUtc = from.Value.ToUniversalTime();
            query = query.Where(log => log.Timestamp >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = to.Value.ToUniversalTime().AddDays(1);
            query = query.Where(log => log.Timestamp <= toUtc);
        }

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)total / pageSize);
        if (totalPages < 1)
        {
            totalPages = 1;
        }

        page = Math.Clamp(page, 1, totalPages);
        var results = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Actions = new[]
        {
            "Login", "LoginFailed", "LoginLocked", "Logout", "Create", "Update",
            "Delete", "DeleteBlocked", "AccessDenied"
        };
        ViewBag.TableNames = new[]
        {
            "Students", "Lecturers", "Courses", "Enrollments", "AspNetUsers", "Authorize"
        };
        ViewBag.Action = filterAction;
        ViewBag.CurrentAction = filterAction;
        ViewBag.TableName = tableName;
        ViewBag.UserId = userId;
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.Total = total;

        return View(results);
    }

    public async Task<IActionResult> Details(long id)
    {
        var log = await _context.AuditLogs.Include(item => item.User).AsNoTracking()
            .FirstOrDefaultAsync(item => item.LogId == id);
        return log is null ? NotFound() : View(log);
    }
}
