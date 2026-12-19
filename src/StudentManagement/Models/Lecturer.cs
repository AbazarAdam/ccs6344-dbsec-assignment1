using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

public class Lecturer
{
    public int LecturerId { get; set; }

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Department { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
