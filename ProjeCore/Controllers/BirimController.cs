using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;

namespace ProjeCore.Controllers;

public class BirimController(Context context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await context.Birims.AsNoTracking().OrderBy(b => b.BirimAd)
            .Select(b => new DepartmentSummary(b.BirimID, b.BirimAd, b.Personels.Count)).ToListAsync());

    [HttpGet]
    public IActionResult AddBirim() => View(new DepartmentInput());

    [HttpPost]
    public async Task<IActionResult> AddBirim(DepartmentInput input)
    {
        await ValidateName(input);
        if (!ModelState.IsValid) return View(input);
        context.Birims.Add(new Birim { BirimAd = input.BirimAd });
        await context.SaveChangesAsync();
        TempData["Success"] = "Department created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BirimGetir(int id)
    {
        var item = await context.Birims.FindAsync(id);
        return item is null ? NotFound() : View(new DepartmentInput { BirimID = id, BirimAd = item.BirimAd });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateBirim(DepartmentInput input)
    {
        var item = await context.Birims.FindAsync(input.BirimID);
        if (item is null) return NotFound();
        await ValidateName(input, item.BirimID);
        if (!ModelState.IsValid) return View("BirimGetir", input);
        item.BirimAd = input.BirimAd;
        await context.SaveChangesAsync();
        TempData["Success"] = "Department updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteBirim(int id)
    {
        var item = await context.Birims.FindAsync(id);
        if (item is null) return NotFound();
        if (await context.Personels.AnyAsync(p => p.BirimID == id))
        {
            TempData["Error"] = "Move or remove the department's personnel before deleting it.";
            return RedirectToAction(nameof(Index));
        }
        context.Birims.Remove(item);
        try
        {
            await context.SaveChangesAsync();
            TempData["Success"] = "Department deleted.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "The department could not be deleted. Check whether it has personnel.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BirimDetay(int id)
    {
        var department = await context.Birims.AsNoTracking().SingleOrDefaultAsync(b => b.BirimID == id);
        if (department is null) return NotFound();
        ViewBag.Department = department.BirimAd;
        return View(await context.Personels.AsNoTracking().Where(p => p.BirimID == id)
            .OrderBy(p => p.Soyad).ThenBy(p => p.Ad).ToListAsync());
    }

    private async Task ValidateName(DepartmentInput input, int? existingId = null)
    {
        input.BirimAd = (input.BirimAd ?? "").Trim();
        if (input.BirimAd.Length == 0) ModelState.AddModelError(nameof(input.BirimAd), "Enter a department name.");
        else
        {
            var normalized = input.BirimAd.ToLowerInvariant();
            if (await context.Birims.AnyAsync(b => b.BirimAd.ToLower() == normalized && b.BirimID != existingId))
                ModelState.AddModelError(nameof(input.BirimAd), "A department with this name already exists.");
        }
    }
}
