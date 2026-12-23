namespace PatiliDostumVet.Services;

// Hayvan fotograflarini wwwroot/uploads altinda saklar
public class FotografServisi
{
    private static readonly string[] _uzantilar = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long EnBuyukBoyut = 2 * 1024 * 1024;

    private readonly IWebHostEnvironment _ortam;

    public FotografServisi(IWebHostEnvironment ortam)
    {
        _ortam = ortam;
    }

    // Dosya uygunsa (veya secilmediyse) null, degilse hata mesaji doner
    public string Kontrol(IFormFile foto)
    {
        if (foto == null)
            return null;
        if (!_uzantilar.Contains(Path.GetExtension(foto.FileName).ToLowerInvariant()))
            return "Fotoğraf jpg, png veya webp olmalı.";
        if (foto.Length == 0 || foto.Length > EnBuyukBoyut)
            return "Fotoğraf en fazla 2 MB olabilir.";
        return null;
    }

    // Kaydedilen fotografin adresini doner
    public async Task<string> Kaydet(IFormFile foto)
    {
        if (foto == null)
            return null;

        var klasor = Path.Combine(_ortam.WebRootPath, "uploads", "hayvanlar");
        Directory.CreateDirectory(klasor);

        // Dosya adini biz veriyoruz, kullanicinin verdigi ad kullanilmaz
        var ad = Guid.NewGuid().ToString("N") + Path.GetExtension(foto.FileName).ToLowerInvariant();
        using var dosya = File.Create(Path.Combine(klasor, ad));
        await foto.CopyToAsync(dosya);
        return "/uploads/hayvanlar/" + ad;
    }

    public void Sil(string yol)
    {
        if (string.IsNullOrEmpty(yol))
            return;

        var tamYol = Path.Combine(_ortam.WebRootPath, yol.TrimStart('/'));
        if (File.Exists(tamYol))
            File.Delete(tamYol);
    }
}
