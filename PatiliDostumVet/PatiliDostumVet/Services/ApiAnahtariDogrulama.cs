using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// "Authorization: Bearer ..." basligindaki anahtari kontrol eder
public class ApiAnahtariDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string Sema = "ApiAnahtari";

    private readonly ApiAnahtariServisi _anahtarServisi;
    private readonly UserManager<Kullanici> _kullaniciYonetici;

    public ApiAnahtariDogrulama(IOptionsMonitor<AuthenticationSchemeOptions> ayarlar, ILoggerFactory logger,
        UrlEncoder encoder, ApiAnahtariServisi anahtarServisi, UserManager<Kullanici> kullaniciYonetici)
        : base(ayarlar, logger, encoder)
    {
        _anahtarServisi = anahtarServisi;
        _kullaniciYonetici = kullaniciYonetici;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string baslik = Request.Headers.Authorization;
        if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.NoResult();

        var kayit = await _anahtarServisi.Bul(baslik.Substring(7).Trim());
        if (kayit == null)
            return AuthenticateResult.Fail("Geçersiz API anahtarı.");

        var bilgiler = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, kayit.KullaniciId),
            new Claim(ClaimTypes.Name, kayit.Kullanici.UserName)
        };
        foreach (var rol in await _kullaniciYonetici.GetRolesAsync(kayit.Kullanici))
            bilgiler.Add(new Claim(ClaimTypes.Role, rol));

        var kimlik = new ClaimsIdentity(bilgiler, Sema);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(kimlik), Sema));
    }
}
