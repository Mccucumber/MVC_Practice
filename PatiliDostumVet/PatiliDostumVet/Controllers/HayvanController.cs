using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers
{
    // Uyenin kendi hayvanlari
    [Authorize(Roles = "Uye")]
    public class HayvanController : Controller
    {
        private readonly HayvanServisi _hayvanServisi;
        private readonly AsiServisi _asiServisi;
        private readonly UserManager<Kullanici> _kullaniciYonetici;

        public HayvanController(HayvanServisi hayvanServisi, AsiServisi asiServisi, UserManager<Kullanici> kullaniciYonetici)
        {
            _hayvanServisi = hayvanServisi;
            _asiServisi = asiServisi;
            _kullaniciYonetici = kullaniciYonetici;
        }

        // Giris yapan kullanicinin id'si
        private string KullaniciId => _kullaniciYonetici.GetUserId(User);

        public async Task<IActionResult> Index()
        {
            ViewBag.Yaklasan = await _asiServisi.YaklasanAsilar(KullaniciId);
            return View(await _hayvanServisi.SahibinHayvanlari(KullaniciId));
        }

        public async Task<IActionResult> Detay(int id)
        {
            var hayvan = await _hayvanServisi.SahibinHayvani(id, KullaniciId);
            if (hayvan == null)
                return NotFound();

            ViewBag.Asilar = await _asiServisi.HayvaninAsilari(id);
            return View(hayvan);
        }

        public IActionResult Ekle()
        {
            return View("Form", new EvcilHayvan { DogumTarihi = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(EvcilHayvan model)
        {
            model.Id = 0;
            TarihKontrol(model);
            if (!ModelState.IsValid)
                return View("Form", model);

            await _hayvanServisi.Ekle(model, KullaniciId);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var hayvan = await _hayvanServisi.SahibinHayvani(id, KullaniciId);
            if (hayvan == null)
                return NotFound();

            return View("Form", hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, EvcilHayvan model)
        {
            var hayvan = await _hayvanServisi.SahibinHayvani(id, KullaniciId);
            if (hayvan == null)
                return NotFound();

            model.Id = id;
            TarihKontrol(model);
            if (!ModelState.IsValid)
                return View("Form", model);

            await _hayvanServisi.Guncelle(hayvan, model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var hayvan = await _hayvanServisi.SahibinHayvani(id, KullaniciId);
            if (hayvan == null)
                return NotFound();

            if (!await _hayvanServisi.Sil(hayvan))
                TempData["Hata"] = "Randevusu veya aşı kaydı olan hayvan silinemez.";

            return RedirectToAction("Index");
        }

        private void TarihKontrol(EvcilHayvan model)
        {
            if (model.DogumTarihi.Date > DateTime.Today)
                ModelState.AddModelError("DogumTarihi", "Doğum tarihi ileri bir tarih olamaz.");
        }
    }
}
