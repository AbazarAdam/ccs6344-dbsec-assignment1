using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lecturer> Lecturers => Set<Lecturer>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.FullName).IsRequired().HasMaxLength(150);
            entity.Property(user => user.IsActive).HasDefaultValue(true);
            entity.Property(user => user.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        builder.Entity<Student>(entity =>
        {
            entity.ToTable("Students", table => table.HasCheckConstraint(
                "CK_Students_YearOfStudy",
                "[YearOfStudy] >= 1 AND [YearOfStudy] <= 5"));
            entity.HasKey(student => student.StudentId);
            entity.Property(student => student.StudentId).UseIdentityColumn();
            entity.Property(student => student.StudentNumber).IsRequired().HasMaxLength(20);
            entity.Property(student => student.FullName).IsRequired().HasMaxLength(150);
            entity.Property(student => student.ICPassport).IsRequired().HasMaxLength(20).HasColumnName("IC_Passport");
            entity.Property(student => student.Email).IsRequired().HasMaxLength(100);
            entity.Property(student => student.Phone).HasMaxLength(20);
            entity.Property(student => student.Program).IsRequired().HasMaxLength(100);
            entity.Property(student => student.YearOfStudy);
            entity.Property(student => student.Status).HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(student => student.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(student => student.StudentNumber).IsUnique();
            entity.HasOne(student => student.CreatedByUser)
                .WithMany()
                .HasForeignKey(student => student.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Lecturer>(entity =>
        {
            entity.ToTable("Lecturers");
            entity.HasKey(lecturer => lecturer.LecturerId);
            entity.Property(lecturer => lecturer.LecturerId).UseIdentityColumn();
            entity.Property(lecturer => lecturer.FullName).IsRequired().HasMaxLength(150);
            entity.Property(lecturer => lecturer.Email).IsRequired().HasMaxLength(100);
            entity.Property(lecturer => lecturer.Department).HasMaxLength(100);
            entity.HasOne(lecturer => lecturer.User)
                .WithMany()
                .HasForeignKey(lecturer => lecturer.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses", table => table.HasCheckConstraint(
                "CK_Courses_Credits",
                "[Credits] >= 1 AND [Credits] <= 6"));
            entity.HasKey(course => course.CourseId);
            entity.Property(course => course.CourseId).UseIdentityColumn();
            entity.Property(course => course.CourseCode).IsRequired().HasMaxLength(20);
            entity.Property(course => course.CourseName).IsRequired().HasMaxLength(150);
            entity.Property(course => course.Credits);
            entity.HasIndex(course => course.CourseCode).IsUnique();
            entity.HasOne(course => course.Lecturer)
                .WithMany(lecturer => lecturer.Courses)
                .HasForeignKey(course => course.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollments");
            entity.HasKey(enrollment => enrollment.EnrollmentId);
            entity.Property(enrollment => enrollment.EnrollmentId).UseIdentityColumn();
            entity.Property(enrollment => enrollment.Semester).IsRequired().HasMaxLength(20);
            entity.Property(enrollment => enrollment.Grade).HasMaxLength(2);
            entity.Property(enrollment => enrollment.Status).HasMaxLength(20).HasDefaultValue("Enrolled");
            entity.Property(enrollment => enrollment.EnrolledAt).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(enrollment => new { enrollment.StudentId, enrollment.CourseId, enrollment.Semester }).IsUnique();
            entity.HasOne(enrollment => enrollment.Student)
                .WithMany(student => student.Enrollments)
                .HasForeignKey(enrollment => enrollment.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(enrollment => enrollment.Course)
                .WithMany(course => course.Enrollments)
                .HasForeignKey(enrollment => enrollment.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(log => log.LogId);
            entity.Property(log => log.LogId).UseIdentityColumn();
            entity.Property(log => log.Action).HasMaxLength(50);
            entity.Property(log => log.TableName).HasMaxLength(50);
            entity.Property(log => log.RecordId).HasMaxLength(50);
            entity.Property(log => log.Timestamp).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(log => log.IPAddress).HasMaxLength(45);
            entity.Property(log => log.Details).HasMaxLength(500);
            entity.HasOne(log => log.User)
                .WithMany()
                .HasForeignKey(log => log.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
