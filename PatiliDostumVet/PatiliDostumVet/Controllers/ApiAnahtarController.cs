using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers
{
    // Giris yapan herkes kendi API anahtarini yonetir
    [Authorize]
    public class ApiAnahtarController : Controller
    {
        private readonly ApiAnahtariServisi _anahtarServisi;
        private readonly UserManager<Kullanici> _kullaniciYonetici;

        public ApiAnahtarController(ApiAnahtariServisi anahtarServisi, UserManager<Kullanici> kullaniciYonetici)
        {
            _anahtarServisi = anahtarServisi;
            _kullaniciYonetici = kullaniciYonetici;
        }

        private string KullaniciId => _kullaniciYonetici.GetUserId(User);

        public async Task<IActionResult> Index()
        {
            return View(await _anahtarServisi.Listele(KullaniciId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Uret(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100)
                TempData["Hata"] = "Anahtar adı 1 ile 100 karakter arasında olmalı.";
            else
                TempData["YeniAnahtar"] = await _anahtarServisi.Uret(KullaniciId, ad);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Iptal(int id)
        {
            if (!await _anahtarServisi.IptalEt(id, KullaniciId))
                return NotFound();

            return RedirectToAction("Index");
        }
    }
}
