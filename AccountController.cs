using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers;

public class AccountController(AppDbContext db, IPasswordHasher<AppUser> hasher) : Controller
{
    [HttpGet]
    public IActionResult Register() => View("~/Views/AccountRegister.cshtml", new AccountInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(AccountInput input)
    {
        if (!ModelState.IsValid) return View("~/Views/AccountRegister.cshtml", input);
        var username = input.Username.Trim();
        var normalized = username.ToUpperInvariant();
        if (await db.Users.AnyAsync(x => x.NormalizedUsername == normalized))
        {
            ModelState.AddModelError(nameof(input.Username), "This username is already in use.");
            return View("~/Views/AccountRegister.cshtml", input);
        }

        var user = new AppUser { Username = username, NormalizedUsername = normalized };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        await SignIn(user);
        return RedirectToAction("Index", "Notes");
    }

    [HttpGet]
    public IActionResult Login() => View("~/Views/AccountLogin.cshtml", new AccountInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AccountInput input)
    {
        if (!ModelState.IsValid) return View("~/Views/AccountLogin.cshtml", input);
        var normalized = input.Username.Trim().ToUpperInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.NormalizedUsername == normalized);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View("~/Views/AccountLogin.cshtml", input);
        }

        await SignIn(user);
        return RedirectToAction("Index", "Notes");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private async Task SignIn(AppUser user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
