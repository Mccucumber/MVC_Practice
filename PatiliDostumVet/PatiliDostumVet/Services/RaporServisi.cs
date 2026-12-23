using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// Randevu raporlari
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
}
