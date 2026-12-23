using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol.Server;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Mcp;

// MCP araclari MVC ve API ile ayni servisleri kullanir
[McpServerToolType]
public class HayvanAraclari
{
    private readonly HayvanServisi _hayvanServisi;
    private readonly AsiServisi _asiServisi;

    public HayvanAraclari(HayvanServisi hayvanServisi, AsiServisi asiServisi)
    {
        _hayvanServisi = hayvanServisi;
        _asiServisi = asiServisi;
    }

    [McpServerTool(Name = "hayvanlarim"), Description("Kullanıcının kayıtlı evcil hayvanlarını listeler")]
    public async Task<List<HayvanDto>> Hayvanlarim(ClaimsPrincipal kullanici)
    {
        var hayvanlar = await _hayvanServisi.SahibinHayvanlari(Id(kullanici));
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

    [McpServerTool(Name = "asi_takvimi"), Description("Kullanıcının hayvanının aşı geçmişini ve sonraki doz tarihlerini verir")]
    public async Task<List<AsiDto>> AsiTakvimi(ClaimsPrincipal kullanici,
        [Description("Hayvanın adı")] string hayvanAdi)
    {
        var hayvanlar = await _hayvanServisi.SahibinHayvanlari(Id(kullanici));
        var sonuc = new List<AsiDto>();

        // Ayni adda birden fazla hayvan olabilir
        foreach (var h in hayvanlar.Where(h => string.Equals(h.Ad, hayvanAdi, StringComparison.CurrentCultureIgnoreCase)))
        {
            var asilar = await _asiServisi.HayvaninAsilari(h.Id);
            sonuc.AddRange(asilar.Select(a => new AsiDto
            {
                HayvanAdi = h.Ad,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            }));
        }
        return sonuc;
    }

    [McpServerTool(Name = "hayvan_ekle"), Description("Kullanıcının hesabına yeni evcil hayvan kaydeder")]
    public async Task<string> HayvanEkle(ClaimsPrincipal kullanici,
        [Description("Hayvanın adı")] string ad,
        [Description("Tür (Kedi, Köpek...)")] string tur,
        [Description("Doğum tarihi (yyyy-MM-dd)")] DateTime dogumTarihi,
        [Description("Kilo (kg)")] decimal kilo,
        [Description("Irk")] string irk = null)
    {
        if (!kullanici.IsInRole("Uye"))
            return "Sadece üyeler hayvan ekleyebilir.";
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 50 || string.IsNullOrWhiteSpace(tur) || tur.Length > 50 || irk?.Length > 50)
            return "Ad ve tür zorunlu; ad, tür ve ırk en fazla 50 karakter.";
        if (dogumTarihi.Date > DateTime.Today)
            return "Doğum tarihi ileri bir tarih olamaz.";
        if (kilo < 0.1m || kilo > 500)
            return "Kilo 0,1 ile 500 arasında olmalı.";

        var form = new EvcilHayvan { Ad = ad, Tur = tur, Irk = irk, DogumTarihi = dogumTarihi, Kilo = kilo };
        var hata = _hayvanServisi.Kontrol(form);
        if (hata != null)
            return hata;

        await _hayvanServisi.Ekle(form, Id(kullanici));
        return $"{ad} kaydedildi.";
    }

    private static string Id(ClaimsPrincipal kullanici)
    {
        return kullanici.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
