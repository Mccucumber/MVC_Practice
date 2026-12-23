using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Areas.Vet.Controllers
{
    // Randevu onay, red ve muayene notu (Admin veya ilgili veteriner)
    [Area("Vet")]
    [Authorize(Roles = "Admin,Veteriner")]
    public class RandevuController : Controller
    {
        private readonly RandevuServisi _randevuServisi;
        private readonly UserManager<Kullanici> _kullaniciYonetici;

        public RandevuController(RandevuServisi randevuServisi, UserManager<Kullanici> kullaniciYonetici)
        {
            _randevuServisi = randevuServisi;
            _kullaniciYonetici = kullaniciYonetici;
        }

        private Task<Randevu> RandevuGetir(int id)
        {
            return _randevuServisi.YetkiliRandevu(id, _kullaniciYonetici.GetUserId(User), User.IsInRole("Admin"));
        }

        public async Task<IActionResult> Index(RandevuDurumu? durum)
        {
            ViewData["Durum"] = durum;
            return View(await _randevuServisi.YetkiliRandevular(_kullaniciYonetici.GetUserId(User), User.IsInRole("Admin"), durum));
        }

        public async Task<IActionResult> Detay(int id)
        {
            var randevu = await RandevuGetir(id);
            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Onayla(int id)
        {
            var randevu = await RandevuGetir(id);
            if (randevu == null)
                return NotFound();

            TempData["Hata"] = await _randevuServisi.Onayla(randevu);
            return RedirectToAction("Detay", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reddet(int id, string neden)
        {
            var randevu = await RandevuGetir(id);
            if (randevu == null)
                return NotFound();

            TempData["Hata"] = await _randevuServisi.Reddet(randevu, neden);
            return RedirectToAction("Detay", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotYaz(int id, string metin)
        {
            var randevu = await RandevuGetir(id);
            if (randevu == null)
                return NotFound();

            TempData["Hata"] = await _randevuServisi.NotYaz(randevu, metin);
            return RedirectToAction("Detay", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sil(int id)
        {
            var randevu = await RandevuGetir(id);
            if (randevu == null)
                return NotFound();

            await _randevuServisi.Sil(randevu);
            return RedirectToAction("Index");
        }
    }
}
