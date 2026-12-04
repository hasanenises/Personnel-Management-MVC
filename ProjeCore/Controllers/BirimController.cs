using Microsoft.AspNetCore.Mvc;
using ProjeCore.Models;

namespace ProjeCore.Controllers
{
	public class BirimController : Controller
	{
		Context c = new Context();
		public IActionResult Index()
		{
			var values = c.Birims.ToList();
			return View(values);
		}
		[HttpGet]
		public IActionResult AddBirim()
		{
			return View();
		}
		[HttpPost]
		public IActionResult AddBirim(Birim b)
		{
			c.Birims.Add(b);
			c.SaveChanges();
			return RedirectToAction("Index");
		}
		public IActionResult DeleteBirim(int id)
		{
			var value = c.Birims.Find(id);
			c.Birims.Remove(value);
			c.SaveChanges();
			return RedirectToAction("Index");
		}
		public IActionResult BirimGetir(int id)
		{
			var value = c.Birims.Find(id);
			return View("BirimGetir", value);
		}
		public IActionResult UpdateBirim(Birim b)
		{
			var value = c.Birims.Find(b.BirimID);
			value.BirimAd = b.BirimAd;
			c.SaveChanges();
			return RedirectToAction("Index");
		}
		public IActionResult BirimDetay(int id)
		{
			var values = c.Personels.Where(x => x.BirimID == id).ToList();
			var brmad = c.Birims.Where(x => x.BirimID == id).Select(y => y.BirimAd).FirstOrDefault();
			ViewBag.brm = brmad;
			return View(values);
		}
	}
}
