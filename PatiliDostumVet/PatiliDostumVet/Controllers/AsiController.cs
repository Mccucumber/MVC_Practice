using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers
{
    // Asi kayitlarini sadece Admin ve Veteriner girer
    [Authorize(Roles = "Admin,Veteriner")]
    public class AsiController : Controller
    {
        private readonly HayvanServisi _hayvanServisi;
        private readonly AsiServisi _asiServisi;

        public AsiController(HayvanServisi hayvanServisi, AsiServisi asiServisi)
        {
            _hayvanServisi = hayvanServisi;
            _asiServisi = asiServisi;
        }

        // Hayvan listesi
        public async Task<IActionResult> Index(string arama)
        {
            ViewData["Arama"] = arama;
            return View(await _hayvanServisi.TumHayvanlar(arama));
        }

        // Bir hayvanin asilari (id = hayvan id)
        public async Task<IActionResult> Kayitlar(int id)
        {
            var hayvan = await _hayvanServisi.Getir(id);
            if (hayvan == null)
                return NotFound();

            ViewBag.Asilar = await _asiServisi.HayvaninAsilari(id);
            return View(hayvan);
        }

        public async Task<IActionResult> Ekle(int hayvanId)
        {
            var hayvan = await _hayvanServisi.Getir(hayvanId);
            if (hayvan == null)
                return NotFound();

            return FormGoster(new AsiKaydi { EvcilHayvanId = hayvanId, YapildigiTarih = DateTime.Today }, hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int hayvanId, AsiKaydi form)
        {
            var hayvan = await _hayvanServisi.Getir(hayvanId);
            if (hayvan == null)
                return NotFound();

            form.Id = 0;
            form.EvcilHayvanId = hayvanId;
            var hata = _asiServisi.Kontrol(form, hayvan);
            if (hata != null)
                ModelState.AddModelError("", hata);
            if (!ModelState.IsValid)
                return FormGoster(form, hayvan);

            await _asiServisi.Ekle(hayvanId, form);
            return RedirectToAction("Kayitlar", new { id = hayvanId });
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var asi = await _asiServisi.Getir(id);
            if (asi == null)
                return NotFound();

            return FormGoster(asi, await _hayvanServisi.Getir(asi.EvcilHayvanId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, AsiKaydi form)
        {
            var asi = await _asiServisi.Getir(id);
            if (asi == null)
                return NotFound();

            var hayvan = await _hayvanServisi.Getir(asi.EvcilHayvanId);
            form.Id = id;
            form.EvcilHayvanId = asi.EvcilHayvanId;
            var hata = _asiServisi.Kontrol(form, hayvan);
            if (hata != null)
                ModelState.AddModelError("", hata);
            if (!ModelState.IsValid)
                return FormGoster(form, hayvan);

            await _asiServisi.Guncelle(asi, form);
            return RedirectToAction("Kayitlar", new { id = asi.EvcilHayvanId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var asi = await _asiServisi.Getir(id);
            if (asi == null)
                return NotFound();

            await _asiServisi.Sil(asi);
            return RedirectToAction("Kayitlar", new { id = asi.EvcilHayvanId });
        }

        private IActionResult FormGoster(AsiKaydi model, EvcilHayvan hayvan)
        {
            ViewBag.Hayvan = hayvan;
            return View("Form", model);
        }
    }
}
