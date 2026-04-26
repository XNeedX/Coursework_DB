using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using MusicStore.Presentation.Models.Auth;
using MusicStore.Presentation.Security;
using System.Security.Cryptography;
using System.Text;

namespace MusicStore.Presentation.Controllers;

public class AuthController : Controller
{
    private readonly MusicShopContext _context;
    private readonly IPasswordHasher<MusicStore.Domain.Models.Employee> _passwordHasher;

    public AuthController(
        MusicShopContext context,
        IPasswordHasher<MusicStore.Domain.Models.Employee> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        var employee = await _context.Employees
            .Include(e => e.Position)
            .SingleOrDefaultAsync(e => e.Login == model.Login);

        if (employee is null || string.IsNullOrWhiteSpace(employee.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        var isPasswordValid = await VerifyPasswordAsync(employee, model.Password);
        if (!isPasswordValid)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        string role;
        try
        {
            role = UserRoles.FromPositionTitle(employee.Position?.Title);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()),
            new(ClaimTypes.Name, employee.FullName),
            new(ClaimTypes.Role, role),
            new("position_title", employee.Position?.Title ?? string.Empty)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = false,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private async Task<bool> VerifyPasswordAsync(MusicStore.Domain.Models.Employee employee, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(employee.PasswordHash))
        {
            return false;
        }

        // Main path: ASP.NET Core Identity format.
        try
        {
            var verification = _passwordHasher.VerifyHashedPassword(employee, employee.PasswordHash, providedPassword);
            if (verification is PasswordVerificationResult.Success)
            {
                return true;
            }

            if (verification is PasswordVerificationResult.SuccessRehashNeeded)
            {
                employee.PasswordHash = _passwordHasher.HashPassword(employee, providedPassword);
                await _context.SaveChangesAsync();
                return true;
            }
        }
        catch (FormatException)
        {
            // Stored value is not in ASP.NET Identity format, try legacy formats below.
        }

        // Legacy fallback: plain text (temporary migration compatibility).
        if (employee.PasswordHash == providedPassword)
        {
            employee.PasswordHash = _passwordHasher.HashPassword(employee, providedPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        var sha256Hex = ComputeSha256Hex(providedPassword);
        if (employee.PasswordHash.Equals(sha256Hex, StringComparison.OrdinalIgnoreCase))
        {
            employee.PasswordHash = _passwordHasher.HashPassword(employee, providedPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        var md5Hex = ComputeMd5Hex(providedPassword);
        if (employee.PasswordHash.Equals(md5Hex, StringComparison.OrdinalIgnoreCase))
        {
            employee.PasswordHash = _passwordHasher.HashPassword(employee, providedPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    private static string ComputeSha256Hex(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string ComputeMd5Hex(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var hash = MD5.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
