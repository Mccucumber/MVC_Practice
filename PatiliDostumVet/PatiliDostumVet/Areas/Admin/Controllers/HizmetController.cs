using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HizmetController : Controller
    {
        private readonly AppDbContext _db;

        public HizmetController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var liste = await _db.Hizmetler.Include(h => h.Klinik).OrderBy(h => h.Ad).ToListAsync();
            return View(liste);
        }

        public async Task<IActionResult> Ekle()
        {
            return await FormGoster(new Hizmet());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Hizmet model)
        {
            model.Id = 0;
            return await Kaydet(model);
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var hizmet = await _db.Hizmetler.FindAsync(id);
            if (hizmet == null)
                return NotFound();

            return await FormGoster(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Hizmet model)
        {
            if (!await _db.Hizmetler.AnyAsync(h => h.Id == id))
                return NotFound();

            model.Id = id;
            return await Kaydet(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var hizmet = await _db.Hizmetler.FindAsync(id);
            if (hizmet == null)
                return NotFound();

            try
            {
                _db.Hizmetler.Remove(hizmet);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Randevusu olan hizmet silinemez. Pasif yapabilirsin.";
            }

            return RedirectToAction("Index");
        }

        private async Task<IActionResult> Kaydet(Hizmet model)
        {
            if (!await _db.Klinikler.AnyAsync(k => k.Id == model.KlinikId))
                ModelState.AddModelError("KlinikId", "Klinik seç.");

            if (!ModelState.IsValid)
                return await FormGoster(model);

            _db.Hizmetler.Update(model); // Id 0 ise yeni kayit ekler
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        private async Task<IActionResult> FormGoster(Hizmet model)
        {
            var klinikler = await _db.Klinikler.OrderBy(k => k.Ad).ToListAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "Id", "Ad");
            return View("Form", model);
        }
    }
}