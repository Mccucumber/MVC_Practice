using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers.Api
{
    [ApiController]
    [Route("api/hayvanlar")]
    [Authorize(AuthenticationSchemes = ApiAnahtariDogrulama.Sema)]
    public class HayvanlarApiController : ControllerBase
    {
        private readonly HayvanServisi _hayvanServisi;
        private readonly AsiServisi _asiServisi;

        public HayvanlarApiController(HayvanServisi hayvanServisi, AsiServisi asiServisi)
        {
            _hayvanServisi = hayvanServisi;
            _asiServisi = asiServisi;
        }

        private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Kullanicinin kendi hayvanlari
        [HttpGet]
        public async Task<ActionResult<List<HayvanDto>>> Listele()
        {
            var hayvanlar = await _hayvanServisi.SahibinHayvanlari(KullaniciId);
            return hayvanlar.Select(h => new HayvanDto
            {
                Id = h.Id,
                Ad = h.Ad,
                Tur = h.Tur,
                Irk = h.Irk,
                DogumTarihi = h.DogumTarihi,
                Kilo = h.Kilo
            }).ToList();
        }

        // Asi gecmisi
        [HttpGet("{id:int}/asilar")]
        public async Task<ActionResult<List<AsiDto>>> Asilar(int id)
        {
            var hayvan = await HayvanBul(id);
            if (hayvan == null)
                return NotFound();

            var asilar = await _asiServisi.HayvaninAsilari(id);
            return asilar.Select(a => DtoYap(a, hayvan.Ad)).ToList();
        }

        // GET api/hayvanlar/yaklasan-asilar?gun=60
        [HttpGet("yaklasan-asilar")]
        public async Task<ActionResult<List<AsiDto>>> Yaklasan(int gun = 60)
        {
            if (gun < 1 || gun > 730)
                return BadRequest("Gün sayısı 1 ile 730 arasında olmalı.");

            var asilar = await _asiServisi.YaklasanAsilar(KullaniciId, gun);
            return asilar.Select(a => DtoYap(a, a.EvcilHayvan.Ad)).ToList();
        }

        // Asi kaydi ekleme (sadece Admin ve Veteriner)
        [HttpPost("{id:int}/asilar")]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<ActionResult<AsiDto>> AsiEkle(int id, AsiEkleDto gelen)
        {
            var hayvan = await HayvanBul(id);
            if (hayvan == null)
                return NotFound();

            var asi = new AsiKaydi
            {
                AsiAdi = gelen.AsiAdi,
                YapildigiTarih = gelen.YapildigiTarih.Value,
                SonrakiDozTarihi = gelen.SonrakiDozTarihi
            };
            var hata = _asiServisi.Kontrol(asi, hayvan);
            if (hata != null)
                return BadRequest(hata);

            await _asiServisi.Ekle(id, asi);
            return Created($"/api/hayvanlar/{id}/asilar", DtoYap(asi, hayvan.Ad));
        }

        // Admin ve veteriner her hayvani, uye sadece kendisininkini gorur
        private async Task<EvcilHayvan> HayvanBul(int id)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
                return await _hayvanServisi.Getir(id);

            return await _hayvanServisi.SahibinHayvani(id, KullaniciId);
        }

        private static AsiDto DtoYap(AsiKaydi a, string hayvanAdi)
        {
            return new AsiDto
            {
                HayvanAdi = hayvanAdi,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            };
        }
    }
}
