using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Semester { get; set; } = string.Empty;

    [MaxLength(2)]
    public string? Grade { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Enrolled";

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
