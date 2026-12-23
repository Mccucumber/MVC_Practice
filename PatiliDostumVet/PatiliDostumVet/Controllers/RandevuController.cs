using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers
{
    // Uyenin kendi randevulari
    [Authorize(Roles = "Uye")]
    public class RandevuController : Controller
    {
        private readonly RandevuServisi _randevuServisi;
        private readonly HayvanServisi _hayvanServisi;
        private readonly UserManager<Kullanici> _kullaniciYonetici;

        public RandevuController(RandevuServisi randevuServisi, HayvanServisi hayvanServisi, UserManager<Kullanici> kullaniciYonetici)
        {
            _randevuServisi = randevuServisi;
            _hayvanServisi = hayvanServisi;
            _kullaniciYonetici = kullaniciYonetici;
        }

        private string KullaniciId => _kullaniciYonetici.GetUserId(User);

        public async Task<IActionResult> Index()
        {
            return View(await _randevuServisi.SahibinRandevulari(KullaniciId));
        }

        public async Task<IActionResult> Detay(int id)
        {
            var randevu = await _randevuServisi.SahibinRandevusu(id, KullaniciId);
            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        public async Task<IActionResult> Ekle()
        {
            return await FormGoster(new RandevuViewModel { Tarih = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(RandevuViewModel model)
        {
            model.Id = 0;
            if (!ModelState.IsValid)
                return await FormGoster(model);

            var hata = await _randevuServisi.Olustur(KullaniciId, model.EvcilHayvanId, model.VeterinerId,
                model.HizmetId, model.Tarih.Date + model.Saat.Value);
            if (hata != null)
            {
                ModelState.AddModelError("", hata);
                return await FormGoster(model);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var r = await _randevuServisi.SahibinRandevusu(id, KullaniciId);
            if (r == null)
                return NotFound();

            return await FormGoster(new RandevuViewModel
            {
                Id = r.Id,
                EvcilHayvanId = r.EvcilHayvanId,
                HizmetId = r.HizmetId,
                VeterinerId = r.VeterinerId,
                Tarih = r.Baslangic.Date,
                Saat = r.Baslangic.TimeOfDay
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, RandevuViewModel model)
        {
            var randevu = await _randevuServisi.SahibinRandevusu(id, KullaniciId);
            if (randevu == null)
                return NotFound();

            model.Id = id;
            if (!ModelState.IsValid)
                return await FormGoster(model);

            var hata = await _randevuServisi.Guncelle(randevu, KullaniciId, model.EvcilHayvanId, model.VeterinerId,
                model.HizmetId, model.Tarih.Date + model.Saat.Value);
            if (hata != null)
            {
                ModelState.AddModelError("", hata);
                return await FormGoster(model);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Iptal(int id)
        {
            var randevu = await _randevuServisi.SahibinRandevusu(id, KullaniciId);
            if (randevu == null)
                return NotFound();

            TempData["Hata"] = await _randevuServisi.IptalEt(randevu);
            return RedirectToAction("Index");
        }

        // Formdaki jQuery istekleri icin
        public async Task<IActionResult> Veterinerler(int hizmetId)
        {
            var liste = await _randevuServisi.HizmetiVerenler(hizmetId);
            return Json(liste.Select(v => new { id = v.Id, ad = v.AdSoyad }));
        }

        public async Task<IActionResult> Saatler(int veterinerId, int hizmetId, DateTime tarih, int hayvanId, int randevuId)
        {
            var saatler = await SaatListesi(veterinerId, hizmetId, tarih, hayvanId, randevuId);
            return Json(saatler.Select(s => s.ToString(@"hh\:mm")));
        }

        private async Task<List<TimeSpan>> SaatListesi(int veterinerId, int hizmetId, DateTime tarih, int hayvanId, int randevuId)
        {
            // Baskasinin hayvan veya randevu id'si gonderilirse dikkate alinmaz
            if (await _hayvanServisi.SahibinHayvani(hayvanId, KullaniciId) == null)
                hayvanId = 0;
            if (await _randevuServisi.SahibinRandevusu(randevuId, KullaniciId) == null)
                randevuId = 0;

            return await _randevuServisi.UygunSaatler(veterinerId, hizmetId, tarih, hayvanId, randevuId);
        }

        private async Task<IActionResult> FormGoster(RandevuViewModel model)
        {
            ViewBag.Hayvanlar = await _hayvanServisi.SahibinHayvanlari(KullaniciId);
            ViewBag.Hizmetler = await _randevuServisi.Hizmetler();
            ViewBag.Veterinerler = await _randevuServisi.HizmetiVerenler(model.HizmetId);
            ViewBag.Saatler = await SaatListesi(model.VeterinerId, model.HizmetId, model.Tarih, model.EvcilHayvanId, model.Id);
            return View("Form", model);
        }
    }
}
