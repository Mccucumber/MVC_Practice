using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VeterinerController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<Kullanici> _kullaniciYonetici;

        public VeterinerController(AppDbContext db, UserManager<Kullanici> kullaniciYonetici)
        {
            _db = db;
            _kullaniciYonetici = kullaniciYonetici;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.Veterinerler.Include(v => v.Klinik).Include(v => v.Uzmanliklar).ToListAsync());
        }

        public async Task<IActionResult> Ekle()
        {
            return await FormGoster(new VeterinerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(VeterinerViewModel model)
        {
            model.Id = 0;
            if (string.IsNullOrEmpty(model.Eposta) || string.IsNullOrEmpty(model.Sifre))
                ModelState.AddModelError("", "E-posta ve şifre zorunlu.");
            if (!ModelState.IsValid)
                return await FormGoster(model);

            if (await _kullaniciYonetici.FindByEmailAsync(model.Eposta) != null)
            {
                ModelState.AddModelError("", "Bu e-posta kullanılıyor.");
                return await FormGoster(model);
            }

            var kullanici = new Kullanici { UserName = model.Eposta, Email = model.Eposta, AdSoyad = model.AdSoyad };
            var sonuc = await _kullaniciYonetici.CreateAsync(kullanici, model.Sifre);
            if (!sonuc.Succeeded)
            {
                ModelState.AddModelError("", "Hesap oluşturulamadı.");
                return await FormGoster(model);
            }
            await _kullaniciYonetici.AddToRoleAsync(kullanici, "Veteriner");

            var veteriner = new Veteriner { KullaniciId = kullanici.Id };
            await Doldur(veteriner, model);
            _db.Veterinerler.Add(veteriner);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var v = await _db.Veterinerler.Include(x => x.Uzmanliklar).Include(x => x.Hizmetler)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (v == null)
                return NotFound();

            return await FormGoster(new VeterinerViewModel
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                KlinikId = v.KlinikId,
                Biyografi = v.Biyografi,
                UzmanlikIdler = v.Uzmanliklar.Select(u => u.Id).ToList(),
                HizmetIdler = v.Hizmetler.Select(h => h.Id).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, VeterinerViewModel model)
        {
            var v = await _db.Veterinerler.Include(x => x.Uzmanliklar).Include(x => x.Hizmetler)
                .Include(x => x.Kullanici).FirstOrDefaultAsync(x => x.Id == id);
            if (v == null)
                return NotFound();

            model.Id = id;
            if (!ModelState.IsValid)
                return await FormGoster(model);

            await Doldur(v, model);
            v.Kullanici.AdSoyad = model.AdSoyad;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var v = await _db.Veterinerler.Include(x => x.Musaitlikler).Include(x => x.Kullanici)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (v == null)
                return NotFound();

            try
            {
                var kullanici = v.Kullanici;
                _db.RemoveRange(v.Musaitlikler);
                _db.Remove(v);
                await _db.SaveChangesAsync();
                await _kullaniciYonetici.DeleteAsync(kullanici);
            }
            catch (DbUpdateException)
            {
                TempData["Hata"] = "Randevusu olan veteriner silinemez.";
            }

            return RedirectToAction("Index");
        }

        // Formdaki bilgileri veterinere aktarir
        private async Task Doldur(Veteriner v, VeterinerViewModel m)
        {
            v.AdSoyad = m.AdSoyad;
            v.KlinikId = m.KlinikId;
            v.Biyografi = m.Biyografi;
            v.Uzmanliklar = await _db.Uzmanliklar.Where(u => m.UzmanlikIdler.Contains(u.Id)).ToListAsync();
            // Sadece kendi klinigindeki hizmetler
            v.Hizmetler = await _db.Hizmetler
                .Where(h => m.HizmetIdler.Contains(h.Id) && h.KlinikId == m.KlinikId).ToListAsync();
        }

        private async Task<IActionResult> FormGoster(VeterinerViewModel model)
        {
            ViewBag.Klinikler = new SelectList(await _db.Klinikler.ToListAsync(), "Id", "Ad");
            ViewBag.Uzmanliklar = await _db.Uzmanliklar.ToListAsync();
            ViewBag.Hizmetler = await _db.Hizmetler.Include(h => h.Klinik).ToListAsync();
            return View("Form", model);
        }
    }
}