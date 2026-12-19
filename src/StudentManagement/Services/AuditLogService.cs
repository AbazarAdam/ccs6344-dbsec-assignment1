using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(
        IServiceScopeFactory scopeFactory,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditLogService> logger)
    {
        _scopeFactory = scopeFactory;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(string action, string? tableName, string? recordId, string? details = null)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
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

            db.AuditLogs.Add(auditLog);
            await db.SaveChangesAsync();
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
