using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

public class AuditLog
{
    public long LogId { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TableName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string RecordId { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(45)]
    public string IPAddress { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Details { get; set; }
}
