using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required]
    [MaxLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string CourseName { get; set; } = string.Empty;

    [Range(1, 6)]
    public int Credits { get; set; }

    public int? LecturerId { get; set; }
    public Lecturer? Lecturer { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
