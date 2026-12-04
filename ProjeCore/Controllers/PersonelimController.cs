using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjeCore.Models;

namespace ProjeCore.Controllers
{
	public class PersonelimController : Controller
	{
		Context c = new Context();
		public IActionResult Index()
		{
			var values = c.Personels.Include(x => x.Birim).ToList();
			return View(values);
		}
		[HttpGet]
		public IActionResult AddPersonel()
		{
			List<SelectListItem> values = (from x in c.Birims.ToList()
										   select new SelectListItem
										   {
											   Text = x.BirimAd,
											   Value = x.BirimID.ToString()
										   }).ToList();	
			ViewBag.v = values;
			return View();
		}
		public IActionResult AddPersonel(Personel p)
		{
			var values = c.Birims.Where(x => x.BirimID == p.Birim.BirimID).FirstOrDefault();
			p.Birim = values;
			c.Personels.Add(p);
			c.SaveChanges();
			return RedirectToAction("Index");
		}
		public IActionResult DeletePersonel(int id)
		{
			var value = c.Personels.Find(id);
			c.Personels.Remove(value);
			c.SaveChanges();
			return RedirectToAction("Index");
		}
		public IActionResult PersonelGetir(int id)
		{
			List<SelectListItem> val = (from x in c.Birims.ToList()
										select new SelectListItem
										{
											Text = x.BirimAd,
											Value = x.BirimID.ToString()
										}).ToList();
			ViewBag.va = val;
			var value = c.Personels.Find(id);
			return View("PersonelGetir", value);
		}
		public IActionResult UpdatePersonel(Personel p)
		{
			var value = c.Personels.Find(p.PersonelID);
			value.Ad = p.Ad;
			value.Soyad = p.Soyad;
			value.City = p.City;
			value.BirimID = p.BirimID;
			c.SaveChanges();
			return RedirectToAction("Index");
		}
	}
}
