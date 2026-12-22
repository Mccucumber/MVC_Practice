using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class KlinikController : Controller
    {
        private readonly AppDbContext _db;

        public KlinikController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.Klinikler.OrderBy(k => k.Ad).ToListAsync());
        }

        public IActionResult Ekle()
        {
            return View("Form", new Klinik());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Klinik model)
        {
            model.Id = 0;
            if (!ModelState.IsValid)
                return View("Form", model);

            // Yeni klinige varsayilan saatler: 09-18, pazar kapali
            for (int i = 0; i < 7; i++)
            {
                model.CalismaSaatleri.Add(new KlinikCalismaSaati
                {
                    Gun = (DayOfWeek)i,
                    Acilis = new TimeSpan(9, 0, 0),
                    Kapanis = new TimeSpan(18, 0, 0),
                    Kapali = i == 0
                });
            }

            _db.Klinikler.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var klinik = await _db.Klinikler.FindAsync(id);
            if (klinik == null)
                return NotFound();

            return View("Form", klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Klinik model)
        {
            if (!await _db.Klinikler.AnyAsync(k => k.Id == id))
                return NotFound();

            model.Id = id;
            if (!ModelState.IsValid)
                return View("Form", model);

            _db.Klinikler.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var klinik = await _db.Klinikler.FindAsync(id);
            if (klinik == null)
                return NotFound();

            try
            {
                _db.Klinikler.Remove(klinik);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Hizmeti veya veterineri olan klinik silinemez.";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Saatler(int id)
        {
            var klinik = await _db.Klinikler.Include(k => k.CalismaSaatleri).FirstOrDefaultAsync(k => k.Id == id);
            if (klinik == null)
                return NotFound();

            return View(klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Saatler(int id, List<KlinikCalismaSaati> saatler)
        {
            var kayitlar = await _db.KlinikCalismaSaatleri.Where(s => s.KlinikId == id).ToListAsync();

            if (!ModelState.IsValid || saatler.Any(s => !s.Kapali && s.Acilis >= s.Kapanis))
            {
                TempData["Hata"] = "Saatleri kontrol et. Açılış, kapanıştan önce olmalı.";
                return RedirectToAction("Saatler", new { id });
            }

            foreach (var kayit in kayitlar)
            {
                var yeni = saatler.FirstOrDefault(s => s.Id == kayit.Id);
                if (yeni == null)
                    continue;

                kayit.Acilis = yeni.Acilis;
                kayit.Kapanis = yeni.Kapanis;
                kayit.Kapali = yeni.Kapali;
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}