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
            if (string.IsNullOrEmpty(model.Eposta))
                ModelState.AddModelError("", "E-posta zorunlu.");
            if (!ModelState.IsValid)
                return await FormGoster(model);

            // Bu e-posta ile hesap varsa onu kullaniriz, yoksa yeni hesap aciyoruz
            var kullanici = await _kullaniciYonetici.FindByEmailAsync(model.Eposta);
            if (kullanici == null)
            {
                if (string.IsNullOrEmpty(model.Sifre))
                {
                    ModelState.AddModelError("", "Yeni hesap için şifre zorunlu.");
                    return await FormGoster(model);
                }

                kullanici = new Kullanici { UserName = model.Eposta, Email = model.Eposta, AdSoyad = model.AdSoyad };
                var sonuc = await _kullaniciYonetici.CreateAsync(kullanici, model.Sifre);
                if (!sonuc.Succeeded)
                {
                    ModelState.AddModelError("", "Hesap oluşturulamadı.");
                    return await FormGoster(model);
                }
            }
            else if (await _db.Veterinerler.AnyAsync(v => v.KullaniciId == kullanici.Id))
            {
                ModelState.AddModelError("", "Bu hesap zaten veteriner olarak kayıtlı.");
                return await FormGoster(model);
            }

            // Eski rolleri (Admin, Uye) kalir, ustune Veteriner eklenir
            if (!await _kullaniciYonetici.IsInRoleAsync(kullanici, "Veteriner"))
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

            if (await _db.Randevular.AnyAsync(r => r.VeterinerId == id))
            {
                TempData["Hata"] = "Randevusu olan veteriner silinemez.";
                return RedirectToAction("Index");
            }

            var kullanici = v.Kullanici;
            _db.RemoveRange(v.Musaitlikler);
            _db.Remove(v);
            await _db.SaveChangesAsync();
            await _kullaniciYonetici.RemoveFromRoleAsync(kullanici, "Veteriner");

            // Baska rolu ve hayvani yoksa hesabi da sil (Admin ve Uye hesaplari kalir)
            var roller = await _kullaniciYonetici.GetRolesAsync(kullanici);
            var hayvaniVar = await _db.EvcilHayvanlar.AnyAsync(h => h.SahipId == kullanici.Id);
            if (roller.Count == 0 && !hayvaniVar)
                await _kullaniciYonetici.DeleteAsync(kullanici);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Musaitlik(int id)
        {
            var v = await _db.Veterinerler.Include(x => x.Musaitlikler).FirstOrDefaultAsync(x => x.Id == id);
            if (v == null)
                return NotFound();

            return View(v);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Musaitlik(int id, List<VeterinerMusaitlik> gunler, List<DayOfWeek> secilenGunler)
        {
            var v = await _db.Veterinerler.Include(x => x.Musaitlikler).FirstOrDefaultAsync(x => x.Id == id);
            if (v == null)
                return NotFound();

            var secilenler = gunler.Where(g => secilenGunler.Contains(g.Gun)).ToList();

            if (!ModelState.IsValid || secilenler.Any(g => g.Baslangic >= g.Bitis))
            {
                TempData["Hata"] = "Saatleri kontrol et. Başlangıç, bitişten önce olmalı.";
                return RedirectToAction("Musaitlik", new { id });
            }

            // Eski saatleri silip secilen gunleri bastan ekliyoruz
            _db.VeterinerMusaitlikleri.RemoveRange(v.Musaitlikler);
            foreach (var g in secilenler)
            {
                _db.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
                {
                    VeterinerId = id,
                    Gun = g.Gun,
                    Baslangic = g.Baslangic,
                    Bitis = g.Bitis
                });
            }

            await _db.SaveChangesAsync();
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