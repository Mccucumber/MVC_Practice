using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// Evcil hayvan islemleri (MVC, API ve MCP ayni sinifi kullanacak)
public class HayvanServisi
{
    private readonly AppDbContext _db;

    public HayvanServisi(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<EvcilHayvan>> SahibinHayvanlari(string sahipId)
    {
        return await _db.EvcilHayvanlar.Where(h => h.SahipId == sahipId).OrderBy(h => h.Ad).ToListAsync();
    }

    // Hayvan baskasina aitse null doner
    public async Task<EvcilHayvan> SahibinHayvani(int id, string sahipId)
    {
        return await _db.EvcilHayvanlar.FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);
    }

    // Admin ve veteriner icin: tum hayvanlar, ada veya sahibe gore arama
    public async Task<List<EvcilHayvan>> TumHayvanlar(string arama)
    {
        var sorgu = _db.EvcilHayvanlar.Include(h => h.Sahip).AsQueryable();
        if (!string.IsNullOrWhiteSpace(arama))
            sorgu = sorgu.Where(h => h.Ad.Contains(arama) || h.Sahip.AdSoyad.Contains(arama));

        return await sorgu.OrderBy(h => h.Ad).ToListAsync();
    }

    public async Task<EvcilHayvan> Getir(int id)
    {
        return await _db.EvcilHayvanlar.Include(h => h.Sahip).FirstOrDefaultAsync(h => h.Id == id);
    }

    // Uygunsa null, değilse hata mesajı döner (MVC ve MCP kullanır)
    public string Kontrol(EvcilHayvan h)
    {
        if (string.IsNullOrWhiteSpace(h.Ad) || h.Ad.Length > 50 || string.IsNullOrWhiteSpace(h.Tur) || h.Tur.Length > 50 || h.Irk?.Length > 50)
            return "Ad ve tür zorunlu; ad, tür ve ırk en fazla 50 karakter.";
        if (h.DogumTarihi.Date > DateTime.Today)
            return "Doğum tarihi ileri bir tarih olamaz.";
        if (h.Kilo < 0.1m || h.Kilo > 500)
            return "Kilo 0,1 ile 500 arasında olmalı.";
        return null;
    }
    public async Task Ekle(EvcilHayvan form, string sahipId)
    {
        var hayvan = new EvcilHayvan { SahipId = sahipId };
        Aktar(form, hayvan);
        _db.EvcilHayvanlar.Add(hayvan);
        await _db.SaveChangesAsync();
    }

    public async Task Guncelle(EvcilHayvan kayit, EvcilHayvan form)
    {
        Aktar(form, kayit);
        await _db.SaveChangesAsync();
    }

    // Randevusu olan hayvan silinmez, false doner. Asi kayitlari birlikte silinir
    public async Task<bool> Sil(EvcilHayvan hayvan)
    {
        if (await _db.Randevular.AnyAsync(r => r.EvcilHayvanId == hayvan.Id))
            return false;

        _db.EvcilHayvanlar.Remove(hayvan);
        await _db.SaveChangesAsync();
        return true;
    }

    // Sadece formdan degismesine izin verilen alanlar
    private void Aktar(EvcilHayvan form, EvcilHayvan hayvan)
    {
        hayvan.Ad = form.Ad;
        hayvan.Tur = form.Tur;
        hayvan.Irk = form.Irk;
        hayvan.DogumTarihi = form.DogumTarihi;
        hayvan.Kilo = form.Kilo;
        // Yeni fotograf secilmediyse eskisi kalir
        if (form.FotografYolu != null)
            hayvan.FotografYolu = form.FotografYolu;
    }
}
