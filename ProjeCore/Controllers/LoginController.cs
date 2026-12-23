using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;
using ProjeCore.Services;
using System.Security.Claims;

namespace ProjeCore.Controllers;

public class LoginController(Context context, IPasswordHasher<Admin> hasher) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginInput { ReturnUrl = returnUrl });
    }

    [HttpPost, AllowAnonymous, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if (!ModelState.IsValid) return View(input);
        var username = input.Username.Trim();
        var admin = await context.Admins.SingleOrDefaultAsync(a => a.Username == username);
        PasswordVerificationResult result;
        if (admin is null)
        {
            // Do comparable expensive password work for unknown users too.
            _ = hasher.HashPassword(new Admin(), input.Password);
            result = PasswordVerificationResult.Failed;
        }
        else result = DatabaseInitializer.Verify(hasher, admin, input.Password);

        if (admin is null || result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(input);
        }
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.PasswordHash = DatabaseInitializer.Hash(hasher, admin, input.Password);
            await context.SaveChangesAsync();
        }
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, admin.AdminID.ToString()),
            new Claim(ClaimTypes.Name, admin.Username)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties
        {
            IsPersistent = input.RememberMe
        });
        return Url.IsLocalUrl(input.ReturnUrl) ? LocalRedirect(input.ReturnUrl!) : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> LogOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
