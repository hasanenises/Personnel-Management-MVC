using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjeCore.Models;
using System.Security.Claims;

namespace ProjeCore.Controllers
{	
	[AllowAnonymous]
	public class LoginController : Controller
	{
		Context c = new Context();
		[HttpGet]
		public IActionResult Login()
		{
			return View();
		}
		public async Task<IActionResult> Login (Admin a)
		{
			var bilgiler = c.Admins.FirstOrDefault(x=>x.Username == a.Username && x.Password == a.Password);
			if(bilgiler != null)
			{
				var claims = new List<Claim>
				{
					new Claim(ClaimTypes.Name, a.Username)
				};
				var useridentity = new ClaimsIdentity(claims, "Login");
				ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);
				await HttpContext.SignInAsync(principal);
				return RedirectToAction("Index", "Personelim");
			}
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> LogOut()
		{
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
			return RedirectToAction("Login", "Login"); 
		}
	}
}
