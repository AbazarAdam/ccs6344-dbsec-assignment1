// Auth: cookie auth via ASP.NET Core Identity. Passwords hashed with PBKDF2. Lockout: 5 failed → 15 min. Cookie: HttpOnly, SameSite=Lax, SecurePolicy=SameAsRequest (dev) / Always (prod).
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models.ViewModels;

public class LoginViewModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
