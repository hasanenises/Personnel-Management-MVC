using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;

namespace ProjeCore.Controllers;

public class PersonelimController(Context context) : Controller
{
    private const int PageSize = 12;

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? departmentId, int page = 1)
    {
        var term = (search ?? "").Trim();
        if (term.Length > 100) term = term[..100];
        var query = context.Personels.AsNoTracking().Include(p => p.Birim).AsQueryable();
        if (term.Length > 0)
        {
            var normalized = term.ToLowerInvariant();
            query = query.Where(p => (p.Ad + " " + p.Soyad).ToLower().Contains(normalized)
                || p.City.ToLower().Contains(normalized));
        }
        if (departmentId is > 0) query = query.Where(p => p.BirimID == departmentId);
        var total = await query.CountAsync();
        var pageCount = Math.Max(1, (total + PageSize - 1) / PageSize);
        page = Math.Clamp(page, 1, pageCount);
        var items = await query.OrderBy(p => p.Soyad).ThenBy(p => p.Ad).ThenBy(p => p.PersonelID)
            .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();
        return View(new PersonnelPage(items, term, departmentId, page, pageCount, total, await Departments(departmentId)));
    }

    [HttpGet]
    public async Task<IActionResult> AddPersonel()
    {
        ViewBag.Departments = await Departments();
        return View(new PersonnelInput());
    }

    [HttpPost]
    public async Task<IActionResult> AddPersonel(PersonnelInput input)
    {
        await ValidateInput(input);
        if (!ModelState.IsValid)
        {
            ViewBag.Departments = await Departments(input.BirimID);
            return View(input);
        }
        var item = new Personel();
        Apply(input, item);
        context.Personels.Add(item);
        return await SavePersonnel(input, nameof(AddPersonel), "Personnel record created.");
    }

    [HttpGet]
    public async Task<IActionResult> PersonelGetir(int id)
    {
        var item = await context.Personels.FindAsync(id);
        if (item is null) return NotFound();
        ViewBag.Departments = await Departments(item.BirimID);
        return View(new PersonnelInput
        {
            PersonelID = id, Ad = item.Ad, Soyad = item.Soyad, City = item.City, BirimID = item.BirimID
        });
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePersonel(PersonnelInput input)
    {
        var item = await context.Personels.FindAsync(input.PersonelID);
        if (item is null) return NotFound();
        await ValidateInput(input);
        if (!ModelState.IsValid)
        {
            ViewBag.Departments = await Departments(input.BirimID);
            return View("PersonelGetir", input);
        }
        Apply(input, item);
        return await SavePersonnel(input, "PersonelGetir", "Personnel record updated.");
    }

    [HttpPost]
    public async Task<IActionResult> DeletePersonel(int id)
    {
        var item = await context.Personels.FindAsync(id);
        if (item is null) return NotFound();
        context.Personels.Remove(item);
        await context.SaveChangesAsync();
        TempData["Success"] = "Personnel record deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> Departments(int? selected = null)
        => new(await context.Birims.AsNoTracking().OrderBy(b => b.BirimAd).ToListAsync(),
            nameof(Birim.BirimID), nameof(Birim.BirimAd), selected);

    private async Task ValidateInput(PersonnelInput input)
    {
        input.Ad = (input.Ad ?? "").Trim(); input.Soyad = (input.Soyad ?? "").Trim(); input.City = (input.City ?? "").Trim();
        if (input.Ad.Length == 0) ModelState.AddModelError(nameof(input.Ad), "Enter a first name.");
        if (input.Soyad.Length == 0) ModelState.AddModelError(nameof(input.Soyad), "Enter a last name.");
        if (input.City.Length == 0) ModelState.AddModelError(nameof(input.City), "Enter a city.");
        if (!await context.Birims.AnyAsync(b => b.BirimID == input.BirimID))
            ModelState.AddModelError(nameof(input.BirimID), "Choose an existing department.");
    }

    private static void Apply(PersonnelInput input, Personel item)
    {
        item.Ad = input.Ad; item.Soyad = input.Soyad; item.City = input.City; item.BirimID = input.BirimID;
    }

    private async Task<IActionResult> SavePersonnel(PersonnelInput input, string view, string message)
    {
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Unable to save. Check that the department still exists.");
            ViewBag.Departments = await Departments(input.BirimID);
            return View(view, input);
        }
        TempData["Success"] = message;
        return RedirectToAction(nameof(Index));
    }
}
