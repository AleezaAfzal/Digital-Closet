using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

public class AccountController(UserRepository userRepository) : Controller
{
    private readonly UserRepository _userRepository = userRepository;

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string fullName, string email, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            password != confirmPassword)
        {
            ViewBag.Error = "Please fill all fields correctly.";
            return View();
        }

        var existing = await _userRepository.GetByEmailAsync(email);
        if (existing is not null)
        {
            ViewBag.Error = "Email already registered.";
            return View();
        }

        var user = new AppUser
        {
            FullName = fullName,
            Email = email,
            PasswordHash = HashPassword(password)
        };

        await _userRepository.CreateAsync(user);
        await SignInAsync(user);

        return RedirectToAction("Step1", "Onboarding");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user is null || user.PasswordHash != HashPassword(password))
        {
            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        await SignInAsync(user);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private async Task SignInAsync(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }
}

