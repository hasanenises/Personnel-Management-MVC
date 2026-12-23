using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;
using System.Diagnostics;

namespace ProjeCore.Controllers;

public class HomeController(Context context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var distribution = await context.Birims.AsNoTracking().OrderBy(b => b.BirimAd)
            .Select(b => new DepartmentSummary(b.BirimID, b.BirimAd, b.Personels.Count)).ToListAsync();
        var cities = await context.Personels.Select(p => p.City).Distinct().CountAsync();
        return View(new DashboardMetrics(distribution.Sum(d => d.Count), distribution.Count, cities, distribution));
    }

    [HttpGet]
    public IActionResult Privacy() => View();

    [AllowAnonymous, ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
