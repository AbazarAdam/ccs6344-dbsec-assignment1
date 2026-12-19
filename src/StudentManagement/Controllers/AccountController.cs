using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using StudentManagement.Models.ViewModels;
using StudentManagement.Services;
using System.Security.Claims;

namespace StudentManagement.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IAuditLogService _auditLog;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IAuditLogService auditLog)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _auditLog = auditLog;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByNameAsync(model.Username);
        if (user is null)
        {
            await _auditLog.LogAsync("LoginFailed", "AspNetUsers", model.Username, "Invalid credentials");
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        if (!user.IsActive)
        {
            await _auditLog.LogAsync("LoginFailed", "AspNetUsers", model.Username, "Account disabled");
            ModelState.AddModelError(string.Empty, "Account is disabled.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            await _auditLog.LogAsync("LoginLocked", "AspNetUsers", model.Username, "Account locked due to failed attempts");
            ModelState.AddModelError(string.Empty, "Account locked. Try again in 15 minutes.");
            return View(model);
        }

        if (result.Succeeded)
        {
            await _auditLog.LogAsync(
                "Login",
                "AspNetUsers",
                user.UserName,
                $"Role: {string.Join(",", await _userManager.GetRolesAsync(user))}");
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var user = await _userManager.GetUserAsync(User);
        var userName = user?.UserName ?? "unknown";
        await _signInManager.SignOutAsync();
        await _auditLog.LogAsync("Logout", "AspNetUsers", userName, null);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public async Task<IActionResult> AccessDenied()
    {
        var roles = string.Join(",", User.Claims
            .Where(claim => claim.Type == ClaimTypes.Role)
            .Select(claim => claim.Value));
        await _auditLog.LogAsync(
            "AccessDenied",
            "Authorize",
            null,
            $"Path blocked for role: {roles}");
        return View();
    }
}
