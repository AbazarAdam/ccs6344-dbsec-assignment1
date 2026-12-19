namespace StudentManagement.Services;

public interface IAuditLogService
{
    Task LogAsync(string action, string? tableName, string? recordId, string? details = null);
}
