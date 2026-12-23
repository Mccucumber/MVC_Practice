using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol.Server;
using PatiliDostumVet.Models;
using PatiliDostumVet.Services;

namespace PatiliDostumVet.Mcp;

// Randevu araclari MVC ile ayni RandevuServisi'ni kullanir
[McpServerToolType]
public class RandevuAraclari
{
    private readonly RandevuServisi _randevuServisi;
    private readonly HayvanServisi _hayvanServisi;

    public RandevuAraclari(RandevuServisi randevuServisi, HayvanServisi hayvanServisi)
    {
        _randevuServisi = randevuServisi;
        _hayvanServisi = hayvanServisi;
    }

    [McpServerTool(Name = "hizmetleri_listele"), Description("Aktif hizmetleri id, süre ve ücret bilgisiyle listeler")]
    public async Task<List<HizmetDto>> HizmetleriListele()
    {
        var hizmetler = await _randevuServisi.Hizmetler();
        return hizmetler.Select(h => new HizmetDto
        {
            Id = h.Id,
            Ad = h.Ad,
            Klinik = h.Klinik.Ad,
            SureDakika = h.SureDakika,
            Ucret = h.Ucret
        }).ToList();
    }

    [McpServerTool(Name = "uygun_saatler"), Description("Verilen hizmet ve gün için boş saati olan veterinerleri listeler")]
    public async Task<List<UygunHekimDto>> UygunSaatler(
        [Description("Hizmet id (hizmetleri_listele ile bulunur)")] int hizmetId,
        [Description("Tarih (yyyy-MM-dd)")] DateTime tarih)
    {
        return await _randevuServisi.UygunHekimler(hizmetId, tarih.Date);
    }

    [McpServerTool(Name = "randevu_olustur"), Description("Kullanıcının hayvanı için randevu alır")]
    public async Task<string> RandevuOlustur(ClaimsPrincipal kullanici,
        [Description("Hayvanın adı")] string hayvanAdi,
        [Description("Veteriner id (uygun_saatler ile bulunur)")] int veterinerId,
        [Description("Hizmet id")] int hizmetId,
        [Description("Başlangıç, yerel saat (yyyy-MM-ddTHH:mm)")] DateTime baslangic)
    {
        if (!kullanici.IsInRole("Uye"))
            return "Sadece üyeler randevu alabilir.";

        var sahipId = Id(kullanici);
        var hayvanlar = (await _hayvanServisi.SahibinHayvanlari(sahipId))
            .Where(h => string.Equals(h.Ad, hayvanAdi, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
        if (hayvanlar.Count == 0)
            return "Bu adda hayvanın yok.";
        if (hayvanlar.Count > 1)
            return "Bu adda birden fazla hayvan var, randevuyu web sayfasından al.";

        // Saat 30 dakikalik adimda olmali (veya listedeki saatlerden biri)
        var saatler = await _randevuServisi.UygunSaatler(veterinerId, hizmetId, baslangic.Date, hayvanlar[0].Id);
        if (baslangic.Minute % 30 != 0 && !saatler.Contains(baslangic.TimeOfDay))
            return "Randevu saati 30 dakikalık adımlarda olmalı. uygun_saatler ile boş saatlere bak.";

        var hata = await _randevuServisi.Olustur(sahipId, hayvanlar[0].Id, veterinerId, hizmetId, baslangic);
        return hata ?? "Randevu oluşturuldu, onay bekliyor.";
    }

    [McpServerTool(Name = "randevularim"), Description("Kullanıcının hayvanlarına ait randevuları listeler")]
    public async Task<List<RandevuBilgiDto>> Randevularim(ClaimsPrincipal kullanici)
    {
        var randevular = await _randevuServisi.SahibinRandevulari(Id(kullanici));
        return randevular.Select(r => new RandevuBilgiDto
        {
            Id = r.Id,
            HayvanAdi = r.EvcilHayvan.Ad,
            Hizmet = r.Hizmet.Ad,
            Veteriner = r.Veteriner.AdSoyad,
            Baslangic = r.Baslangic,
            Bitis = r.Bitis,
            Durum = r.Durum.ToString(),
            Ucret = r.Ucret
        }).ToList();
    }

    private static string Id(ClaimsPrincipal kullanici)
    {
        return kullanici.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
