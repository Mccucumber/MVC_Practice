using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers.Api
{
    [ApiController]
    [Route("api/veterinerler")]
    [Authorize(AuthenticationSchemes = ApiAnahtariDogrulama.Sema)]
    public class VeterinerlerApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly RandevuServisi _randevuServisi;

        public VeterinerlerApiController(AppDbContext db, RandevuServisi randevuServisi)
        {
            _db = db;
            _randevuServisi = randevuServisi;
        }

        // GET api/veterinerler/uygun?hizmetId=1&tarih=2026-12-24
        [HttpGet("uygun")]
        public async Task<ActionResult<List<UygunHekimDto>>> Uygun(int? hizmetId, DateTime? tarih)
        {
            if (hizmetId == null || tarih == null)
                return BadRequest("hizmetId ve tarih zorunlu.");
            if (tarih.Value.Date < DateTime.Today)
                return BadRequest("Geçmiş bir tarih olamaz.");
            if (!(await _randevuServisi.Hizmetler()).Any(h => h.Id == hizmetId))
                return NotFound();

            return await _randevuServisi.UygunHekimler(hizmetId.Value, tarih.Value.Date);
        }

        // GET api/veterinerler?klinikId=1&uzmanlikId=2&hizmetId=3
        [HttpGet]
        public async Task<ActionResult<List<VeterinerDto>>> Listele(int? klinikId, int? uzmanlikId, int? hizmetId)
        {
            var sorgu = _db.Veterinerler.AsQueryable();
            if (klinikId != null)
                sorgu = sorgu.Where(v => v.KlinikId == klinikId);
            if (uzmanlikId != null)
                sorgu = sorgu.Where(v => v.Uzmanliklar.Any(u => u.Id == uzmanlikId));
            if (hizmetId != null)
                sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));

            return await DtoYap(sorgu.OrderBy(v => v.AdSoyad)).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VeterinerDto>> Getir(int id)
        {
            var veteriner = await DtoYap(_db.Veterinerler.Where(v => v.Id == id)).FirstOrDefaultAsync();
            if (veteriner == null)
                return NotFound();

            return veteriner;
        }

        private IQueryable<VeterinerDto> DtoYap(IQueryable<Veteriner> sorgu)
        {
            return sorgu.Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                Klinik = v.Klinik.Ad,
                Uzmanliklar = v.Uzmanliklar.Select(u => u.Ad).ToList(),
                Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList()
            });
        }
    }
}
