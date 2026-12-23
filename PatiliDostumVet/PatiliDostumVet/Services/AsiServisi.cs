using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// Asi kaydi islemleri (MVC, API ve MCP ayni sinifi kullanacak)
public class AsiServisi
{
    private readonly AppDbContext _db;

    public AsiServisi(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<AsiKaydi>> HayvaninAsilari(int hayvanId)
    {
        return await _db.AsiKayitlari.Where(a => a.EvcilHayvanId == hayvanId)
            .OrderByDescending(a => a.YapildigiTarih).ToListAsync();
    }

    // Uyenin onumuzdeki gunlerde yapilacak asilari
    public async Task<List<AsiKaydi>> YaklasanAsilar(string sahipId, int gun = 60)
    {
        var bugun = DateTime.Today;
        var sonGun = bugun.AddDays(gun);

        return await _db.AsiKayitlari.Include(a => a.EvcilHayvan)
            .Where(a => a.EvcilHayvan.SahipId == sahipId
                && a.SonrakiDozTarihi >= bugun && a.SonrakiDozTarihi <= sonGun)
            .OrderBy(a => a.SonrakiDozTarihi).ToListAsync();
    }

    public async Task<AsiKaydi> Getir(int id)
    {
        return await _db.AsiKayitlari.FirstOrDefaultAsync(a => a.Id == id);
    }

    // Tarihler uygunsa null, degilse hata mesaji doner
    public string Kontrol(AsiKaydi asi, EvcilHayvan hayvan)
    {
        if (asi.YapildigiTarih.Date > DateTime.Today)
            return "Yapıldığı tarih ileri bir tarih olamaz.";
        if (asi.YapildigiTarih.Date < hayvan.DogumTarihi.Date)
            return "Yapıldığı tarih hayvanın doğum tarihinden önce olamaz.";
        if (asi.SonrakiDozTarihi != null && asi.SonrakiDozTarihi <= asi.YapildigiTarih)
            return "Sonraki doz, yapıldığı tarihten sonra olmalı.";
        return null;
    }

    public async Task<AsiKaydi> Ekle(int hayvanId, AsiKaydi form)
    {
        var asi = new AsiKaydi { EvcilHayvanId = hayvanId };
        Aktar(form, asi);
        _db.AsiKayitlari.Add(asi);
        await _db.SaveChangesAsync();
        return asi;
    }

    public async Task Guncelle(AsiKaydi kayit, AsiKaydi form)
    {
        Aktar(form, kayit);
        await _db.SaveChangesAsync();
    }

    public async Task Sil(AsiKaydi asi)
    {
        _db.AsiKayitlari.Remove(asi);
        await _db.SaveChangesAsync();
    }

    private void Aktar(AsiKaydi form, AsiKaydi asi)
    {
        asi.AsiAdi = form.AsiAdi;
        asi.YapildigiTarih = form.YapildigiTarih;
        asi.SonrakiDozTarihi = form.SonrakiDozTarihi;
    }
}
