using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<ApplicationDbContext>();

        foreach (var roleName in new[] { "Admin", "Registrar", "Lecturer" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        await EnsureUserAsync(userManager, "admin", "admin@example.test", "Admin@12345", "Admin", "Dummy Administrator");
        await EnsureUserAsync(userManager, "registrar", "registrar@example.test", "Registrar@12345", "Registrar", "Dummy Registrar");
        var lecturer1 = await EnsureUserAsync(userManager, "lecturer1", "lecturer1@example.test", "Lecturer@12345", "Lecturer", "Dummy Lecturer 1");

        var lecturers = new[]
        {
            ("Dummy Lecturer 1", "lecturer1@example.test", "Computer Science"),
            ("Dummy Lecturer 2", "lecturer2@example.test", "Information Systems"),
            ("Dummy Lecturer 3", "lecturer3@example.test", "Cybersecurity")
        };

        foreach (var (fullName, email, department) in lecturers)
        {
            if (!await db.Lecturers.AnyAsync(lecturer => lecturer.Email == email))
            {
                db.Lecturers.Add(new Lecturer
                {
                    FullName = fullName,
                    Email = email,
                    Department = department,
                    UserId = email == "lecturer1@example.test" ? lecturer1.Id : null
                });
            }
        }

        await db.SaveChangesAsync();

        var courses = new[]
        {
            ("CS101", "Introduction to Computing", 3),
            ("CS102", "Programming Fundamentals", 4),
            ("CS201", "Database Systems", 4),
            ("CS301", "Database Security", 3),
            ("CS302", "Web Application Development", 4)
        };

        var lecturerRows = await db.Lecturers.OrderBy(lecturer => lecturer.LecturerId).ToListAsync();
        for (var i = 0; i < courses.Length; i++)
        {
            var (code, name, credits) = courses[i];
            if (!await db.Courses.AnyAsync(course => course.CourseCode == code))
            {
                db.Courses.Add(new Course
                {
                    CourseCode = code,
                    CourseName = name,
                    Credits = credits,
                    LecturerId = lecturerRows[i % lecturerRows.Count].LecturerId
                });
            }
        }

        await db.SaveChangesAsync();

        for (var i = 1; i <= 10; i++)
        {
            var studentNumber = $"STU{i:D4}";
            if (!await db.Students.AnyAsync(student => student.StudentNumber == studentNumber))
            {
                db.Students.Add(new Student
                {
                    StudentNumber = studentNumber,
                    FullName = $"Dummy Student {i:00}",
                    ICPassport = $"000101-01-{i:D4}",
                    Email = $"student{i:00}@example.test",
                    Phone = $"010-000-{i:D4}",
                    Program = "Bachelor of Computer Science",
                    YearOfStudy = ((i - 1) % 5) + 1,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await db.SaveChangesAsync();

        var students = await db.Students.OrderBy(student => student.StudentId).Take(10).ToListAsync();
        var courseRows = await db.Courses.OrderBy(course => course.CourseId).Take(5).ToListAsync();

        foreach (var student in students)
        {
            var studentIndex = students.IndexOf(student);
            var courseIndexes = new[] { studentIndex % 5, (studentIndex + 2) % 5 };

            foreach (var courseIndex in courseIndexes)
            {
                var course = courseRows[courseIndex];
                var semester = "2026-1";
                if (!await db.Enrollments.AnyAsync(enrollment =>
                    enrollment.StudentId == student.StudentId &&
                    enrollment.CourseId == course.CourseId &&
                    enrollment.Semester == semester))
                {
                    db.Enrollments.Add(new Enrollment
                    {
                        StudentId = student.StudentId,
                        CourseId = course.CourseId,
                        Semester = semester,
                        Status = "Enrolled",
                        EnrolledAt = DateTime.UtcNow
                    });
                }
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string userName,
        string email,
        string password,
        string role,
        string fullName)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create dummy user '{userName}': {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}
