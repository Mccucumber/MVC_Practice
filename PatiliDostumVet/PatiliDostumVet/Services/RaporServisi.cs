using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// Randevu raporlari (API ve MCP ayni sinifi kullanir)
public class RaporServisi
{
    private readonly AppDbContext _db;

    public RaporServisi(AppDbContext db)
    {
        _db = db;
    }

    // Hizmete gore randevu sayisi ve ciro. Reddedilen ve iptal edilenler sayilmaz
    // Ciroya sadece onaylanan ve tamamlanan randevular girer
    public async Task<List<HizmetRaporDto>> HizmetRaporu(DateTime? baslangic, DateTime? bitis)
    {
        var sorgu = _db.Randevular.Where(r => r.Durum != RandevuDurumu.Reddedildi
            && r.Durum != RandevuDurumu.IptalEdildi);

        if (baslangic != null)
        {
            var ilk = baslangic.Value.Date;
            sorgu = sorgu.Where(r => r.Baslangic >= ilk);
        }
        if (bitis != null)
        {
            var son = bitis.Value.Date.AddDays(1);
            sorgu = sorgu.Where(r => r.Baslangic < son);
        }

        var liste = await sorgu.GroupBy(r => new { r.HizmetId, r.Hizmet.Ad })
            .Select(g => new HizmetRaporDto
            {
                Hizmet = g.Key.Ad,
                RandevuSayisi = g.Count(),
                Ciro = g.Sum(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi ? r.Ucret : 0m)
            })
            .ToListAsync();

        return liste.OrderByDescending(x => x.Ciro).ToList();
    }

    // Uyenin kendi hayvanlarinin randevulari
    public async Task<List<RandevuBilgiDto>> UyeninRandevulari(string sahipId)
    {
        var randevular = await _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Where(r => r.EvcilHayvan.SahipId == sahipId)
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();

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
}
