using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Controllers.Api
{
    [ApiController]
    [Route("api/raporlar")]
    [Authorize(AuthenticationSchemes = "Identity.Application," + ApiAnahtariDogrulama.Sema, Roles = "Admin")]
    public class RaporlarApiController : ControllerBase
    {
        private readonly RaporServisi _raporServisi;

        public RaporlarApiController(RaporServisi raporServisi)
        {
            _raporServisi = raporServisi;
        }

        // GET api/raporlar/hizmetler?baslangic=2026-01-01&bitis=2026-12-31
        [HttpGet("hizmetler")]
        public async Task<ActionResult<List<HizmetRaporDto>>> Hizmetler(DateTime? baslangic, DateTime? bitis)
        {
            if (baslangic != null && bitis != null && bitis < baslangic)
                return BadRequest("Bitiş tarihi başlangıçtan önce olamaz.");

            return await _raporServisi.HizmetRaporu(baslangic, bitis);
        }
    }
}
