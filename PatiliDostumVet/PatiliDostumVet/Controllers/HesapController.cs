using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<Kullanici> _kullaniciYonetici;
        private readonly SignInManager<Kullanici> _girisYonetici;

        public HesapController(UserManager<Kullanici> kullaniciYonetici, SignInManager<Kullanici> girisYonetici)
        {
            _kullaniciYonetici = kullaniciYonetici;
            _girisYonetici = girisYonetici;
        }

        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var varOlan = await _kullaniciYonetici.FindByEmailAsync(model.Eposta);
            if (varOlan != null)
            {
                ModelState.AddModelError("Eposta", "Bu e-posta ile zaten üye olunmuş.");
                return View(model);
            }

            var kullanici = new Kullanici
            {
                UserName = model.Eposta,
                Email = model.Eposta,
                AdSoyad = model.AdSoyad,
                PhoneNumber = model.Telefon
            };

            var sonuc = await _kullaniciYonetici.CreateAsync(kullanici, model.Sifre);
            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                    ModelState.AddModelError("", hata.Description);
                return View(model);
            }

            // Siteden kayıt olan herkes üye rolünde
            await _kullaniciYonetici.AddToRoleAsync(kullanici, "Uye");
            await _girisYonetici.SignInAsync(kullanici, false);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Giris(string returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisViewModel model, string returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var sonuc = await _girisYonetici.PasswordSignInAsync(model.Eposta, model.Sifre, model.BeniHatirla, false);
            if (!sonuc.Succeeded)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(model);
            }

            // Sadece kendi sitemizdeki adrese yönlendir
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _girisYonetici.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Yetkisiz()
        {
            return View();
        }
    }
}