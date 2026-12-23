using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Areas.Admin.Controllers
{
    // Admin tum hayvanlari listeler
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HayvanController : Controller
    {
        private readonly HayvanServisi _hayvanServisi;

        public HayvanController(HayvanServisi hayvanServisi)
        {
            _hayvanServisi = hayvanServisi;
        }

        public async Task<IActionResult> Index(string arama)
        {
            ViewData["Arama"] = arama;
            return View(await _hayvanServisi.TumHayvanlar(arama));
        }
    }
}
