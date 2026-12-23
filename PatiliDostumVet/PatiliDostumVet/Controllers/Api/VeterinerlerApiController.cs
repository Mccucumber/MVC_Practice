using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers.Api
{
    [ApiController]
    [Route("api/veterinerler")]
    [Authorize(AuthenticationSchemes = ApiAnahtariDogrulama.Sema)]
    public class VeterinerlerApiController : ControllerBase
    {
        private readonly VeterinerServisi _veterinerServisi;
        private readonly RandevuServisi _randevuServisi;

        public VeterinerlerApiController(VeterinerServisi veterinerServisi, RandevuServisi randevuServisi)
        {
            _veterinerServisi = veterinerServisi;
            _randevuServisi = randevuServisi;
        }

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

        [HttpGet]
        public async Task<ActionResult<List<VeterinerDto>>> Listele(int? klinikId, int? uzmanlikId, int? hizmetId)
        {
            return await _veterinerServisi.Listele(klinikId, uzmanlikId, hizmetId);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VeterinerDto>> Getir(int id)
        {
            var veteriner = await _veterinerServisi.Getir(id);
            if (veteriner == null)
                return NotFound();

            return veteriner;
        }
    }
}