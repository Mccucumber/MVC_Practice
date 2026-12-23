using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UzmanlikController : Controller
    {
        private readonly AppDbContext _db;

        public UzmanlikController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var liste = await _db.Set<Uzmanlik>().OrderBy(u => u.Ad).ToListAsync();
            return View(liste);
        }

        public IActionResult Ekle()
        {
            return View("Form", new Uzmanlik());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Uzmanlik model)
        {
            if (ModelState.IsValid && string.IsNullOrWhiteSpace(model.Ad))
                ModelState.AddModelError("Ad", "Ad boş olamaz.");

            if (!ModelState.IsValid)
                return View("Form", model);

            _db.Add(new Uzmanlik { Ad = model.Ad });
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var uzmanlik = await _db.Set<Uzmanlik>().FindAsync(id);
            if (uzmanlik == null)
                return NotFound();

            return View("Form", uzmanlik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Uzmanlik model)
        {
            var uzmanlik = await _db.Set<Uzmanlik>().FindAsync(id);
            if (uzmanlik == null)
                return NotFound();

            if (ModelState.IsValid && string.IsNullOrWhiteSpace(model.Ad))
                ModelState.AddModelError("Ad", "Ad boş olamaz.");

            if (!ModelState.IsValid)
                return View("Form", model);

            uzmanlik.Ad = model.Ad;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var uzmanlik = await _db.Set<Uzmanlik>().FindAsync(id);
            if (uzmanlik == null)
                return NotFound();

            if (await _db.Veterinerler.AnyAsync(v => v.Uzmanliklar.Any(u => u.Id == id)))
            {
                TempData["Hata"] = "Bu uzmanlık bir veterinere atanmış, silinemez.";
                return RedirectToAction("Index");
            }
            try
            {
                _db.Remove(uzmanlik);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Bu uzmanlık kullanıldığı için silinemedi.";
            }

            return RedirectToAction("Index");
        }
    }
}