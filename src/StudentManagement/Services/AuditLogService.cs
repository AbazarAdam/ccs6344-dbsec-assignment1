using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditLogService> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(string action, string? tableName, string? recordId, string? details = null)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userId = httpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var remoteIp = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;
            if (remoteIp == "::1")
            {
                remoteIp = "127.0.0.1";
            }

            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = Truncate(action, 50),
                TableName = Truncate(tableName ?? string.Empty, 50),
                RecordId = Truncate(recordId ?? string.Empty, 50),
                Timestamp = DateTime.UtcNow,
                IPAddress = Truncate(remoteIp, 45),
                Details = string.IsNullOrWhiteSpace(details) ? null : Truncate(details, 500)
            };

            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to write an audit log entry.");
        }
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
