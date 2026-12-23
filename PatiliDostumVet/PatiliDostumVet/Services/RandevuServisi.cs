using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// Randevu islemleri (MVC, API ve MCP ayni sinifi kullanacak)
public class RandevuServisi
{
    // Ayni anda iki kisi ayni saati alamasin diye kayit sirasi
    private static readonly SemaphoreSlim _kilit = new SemaphoreSlim(1, 1);

    private readonly AppDbContext _db;

    public RandevuServisi(AppDbContext db)
    {
        _db = db;
    }

    // Saat hesabi icin gereken bilgiler
    private class GunBilgisi
    {
        public Hizmet Hizmet { get; set; }
        public Veteriner Veteriner { get; set; }
        public KlinikCalismaSaati KlinikSaati { get; set; }
        public List<Randevu> DoluRandevular { get; set; }
    }

    // ----- Secim listeleri -----

    public async Task<List<Hizmet>> Hizmetler()
    {
        return await _db.Hizmetler.Include(h => h.Klinik).Where(h => h.Aktif).OrderBy(h => h.Ad).ToListAsync();
    }

    public async Task<List<Veteriner>> HizmetiVerenler(int hizmetId)
    {
        return await _db.Veterinerler.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .OrderBy(v => v.AdSoyad).ToListAsync();
    }

    // Verilen gunde bos olan baslangic saatleri (30 dk adimla)
    public async Task<List<TimeSpan>> UygunSaatler(int veterinerId, int hizmetId, DateTime tarih, int hayvanId = 0, int randevuId = 0)
    {
        var saatler = new List<TimeSpan>();
        var bilgi = await BilgiGetir(veterinerId, hizmetId, tarih, hayvanId, randevuId);
        if (bilgi.Hizmet == null || bilgi.Veteriner == null)
            return saatler;

        foreach (var m in bilgi.Veteriner.Musaitlikler.Where(m => m.Gun == tarih.DayOfWeek).OrderBy(m => m.Baslangic))
        {
            for (var saat = m.Baslangic; saat < m.Bitis; saat = saat.Add(TimeSpan.FromMinutes(30)))
            {
                if (Kontrol(bilgi, veterinerId, tarih.Date + saat) == null)
                    saatler.Add(saat);
            }
        }

        return saatler;
    }

    // Bir hizmet ve gun icin bos saati olan veterinerler (API ve MCP kullanir)
    public async Task<List<UygunHekimDto>> UygunHekimler(int hizmetId, DateTime tarih)
    {
        var sonuc = new List<UygunHekimDto>();
        foreach (var v in await HizmetiVerenler(hizmetId))
        {
            var saatler = await UygunSaatler(v.Id, hizmetId, tarih);
            if (saatler.Count > 0)
                sonuc.Add(new UygunHekimDto
                {
                    Id = v.Id,
                    AdSoyad = v.AdSoyad,
                    Saatler = saatler.Select(s => s.ToString(@"hh\:mm")).ToList()
                });
        }
        return sonuc;
    }

    // ----- Randevu alma ve degistirme (hata yoksa null doner) -----

    public async Task<string> Olustur(string sahipId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        var randevu = new Randevu();
        return await Yerlestir(randevu, sahipId, hayvanId, veterinerId, hizmetId, baslangic);
    }

    public async Task<string> Guncelle(Randevu randevu, string sahipId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return "Sadece bekleyen randevu değiştirilebilir.";

        return await Yerlestir(randevu, sahipId, hayvanId, veterinerId, hizmetId, baslangic);
    }

    private async Task<string> Yerlestir(Randevu randevu, string sahipId, int hayvanId, int veterinerId, int hizmetId, DateTime baslangic)
    {
        // Baskasinin hayvanina randevu alinamaz
        if (!await _db.EvcilHayvanlar.AnyAsync(h => h.Id == hayvanId && h.SahipId == sahipId))
            return "Hayvan bulunamadı.";

        await _kilit.WaitAsync();
        try
        {
            var bilgi = await BilgiGetir(veterinerId, hizmetId, baslangic.Date, hayvanId, randevu.Id);
            var hata = Kontrol(bilgi, veterinerId, baslangic);
            if (hata != null)
                return hata;
            // Saat, tam/yarım saat veya müsaitlik başlangıcından 30 dk adımlarla olmalı
            if (baslangic.Minute % 30 != 0 && !bilgi.Veteriner.Musaitlikler.Any(m => m.Gun == baslangic.DayOfWeek
                    && (baslangic.TimeOfDay - m.Baslangic).TotalMinutes % 30 == 0))
                return "Randevu saati 30 dakikalık adımlarda olmalı.";
            randevu.EvcilHayvanId = hayvanId;
            randevu.VeterinerId = veterinerId;
            randevu.HizmetId = hizmetId;
            randevu.Baslangic = baslangic;
            randevu.Bitis = baslangic.AddMinutes(bilgi.Hizmet.SureDakika);
            randevu.SureDakika = bilgi.Hizmet.SureDakika;
            randevu.Ucret = bilgi.Hizmet.Ucret;

            if (randevu.Id == 0)
                _db.Randevular.Add(randevu);

            await _db.SaveChangesAsync();
            return null;
        }
        finally
        {
            _kilit.Release();
        }
    }

    private async Task<GunBilgisi> BilgiGetir(int veterinerId, int hizmetId, DateTime tarih, int hayvanId, int randevuId)
    {
        var bilgi = new GunBilgisi();
        bilgi.Hizmet = await _db.Hizmetler.FirstOrDefaultAsync(h => h.Id == hizmetId && h.Aktif);
        bilgi.Veteriner = await _db.Veterinerler.Include(v => v.Hizmetler).Include(v => v.Musaitlikler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);

        if (bilgi.Hizmet != null)
        {
            var klinikId = bilgi.Hizmet.KlinikId;
            var gun = tarih.DayOfWeek;
            bilgi.KlinikSaati = await _db.KlinikCalismaSaatleri.FirstOrDefaultAsync(s => s.KlinikId == klinikId && s.Gun == gun);
        }

        // O gun veterinerin veya hayvanin saati dolduran randevulari
        var ilk = tarih.Date;
        var son = ilk.AddDays(1);
        bilgi.DoluRandevular = await _db.Randevular
            .Where(r => r.Id != randevuId
                && (r.VeterinerId == veterinerId || r.EvcilHayvanId == hayvanId)
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi)
                && r.Baslangic >= ilk && r.Baslangic < son)
            .ToListAsync();

        return bilgi;
    }

    // Cakisma ve calisma saati kurallari
    private string Kontrol(GunBilgisi bilgi, int veterinerId, DateTime baslangic)
    {
        if (bilgi.Hizmet == null)
            return "Hizmet bulunamadı.";
        if (bilgi.Veteriner == null || !bilgi.Veteriner.Hizmetler.Any(h => h.Id == bilgi.Hizmet.Id))
            return "Seçilen veteriner bu hizmeti vermiyor.";
        if (baslangic <= DateTime.Now)
            return "Geçmiş bir saate randevu alınamaz.";

        var bitis = baslangic.AddMinutes(bilgi.Hizmet.SureDakika);
        var basSaat = baslangic.TimeOfDay;
        var bitSaat = basSaat.Add(TimeSpan.FromMinutes(bilgi.Hizmet.SureDakika));

        var klinik = bilgi.KlinikSaati;
        if (klinik == null || klinik.Kapali || basSaat < klinik.Acilis || bitSaat > klinik.Kapanis)
            return "Klinik bu saatte açık değil.";

        if (!bilgi.Veteriner.Musaitlikler.Any(m => m.Gun == baslangic.DayOfWeek && basSaat >= m.Baslangic && bitSaat <= m.Bitis))
            return "Veteriner bu saatte müsait değil.";

        var cakisan = bilgi.DoluRandevular.FirstOrDefault(r => baslangic < r.Bitis && bitis > r.Baslangic);
        if (cakisan != null)
        {
            if (cakisan.VeterinerId == veterinerId)
                return "Veterinerin bu saatte başka randevusu var.";
            return "Hayvanın bu saatte başka randevusu var.";
        }

        return null;
    }

    // ----- Listeler -----

    private IQueryable<Randevu> Detayli()
    {
        return _db.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h.Sahip)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Include(r => r.MuayeneNotu);
    }

    public async Task<List<Randevu>> SahibinRandevulari(string sahipId)
    {
        return await Detayli().Where(r => r.EvcilHayvan.SahipId == sahipId)
            .OrderByDescending(r => r.Baslangic).ToListAsync();
    }

    // Admin hepsini, veteriner sadece kendi randevularini gorur
    public async Task<List<Randevu>> YetkiliRandevular(string kullaniciId, bool admin, RandevuDurumu? durum)
    {
        var sorgu = Detayli();
        if (!admin)
            sorgu = sorgu.Where(r => r.Veteriner.KullaniciId == kullaniciId);
        if (durum != null)
            sorgu = sorgu.Where(r => r.Durum == durum);

        return await sorgu.OrderByDescending(r => r.Baslangic).ToListAsync();
    }

    // Uyenin degilse null doner
    public async Task<Randevu> SahibinRandevusu(int id, string sahipId)
    {
        return await Detayli().FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan.SahipId == sahipId);
    }

    // Admin veya ilgili veteriner degilse null doner
    public async Task<Randevu> YetkiliRandevu(int id, string kullaniciId, bool admin)
    {
        return await Detayli().FirstOrDefaultAsync(r => r.Id == id && (admin || r.Veteriner.KullaniciId == kullaniciId));
    }

    // ----- Durum degisiklikleri (hata yoksa null doner) -----

    public async Task<string> Onayla(Randevu randevu)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return "Sadece bekleyen randevu onaylanabilir.";
        if (randevu.Baslangic <= DateTime.Now)
            return "Saati geçmiş randevu onaylanamaz.";

        randevu.Durum = RandevuDurumu.Onaylandi;
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string> Reddet(Randevu randevu, string neden)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor)
            return "Sadece bekleyen randevu reddedilebilir.";
        if (neden != null && neden.Length > 300)
            return "Red nedeni en fazla 300 karakter olabilir.";

        randevu.Durum = RandevuDurumu.Reddedildi;
        randevu.RedNedeni = neden;
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string> IptalEt(Randevu randevu)
    {
        if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
            return "Bu randevu iptal edilemez.";
        if (randevu.Baslangic <= DateTime.Now)
            return "Saati geçmiş randevu iptal edilemez.";

        randevu.Durum = RandevuDurumu.IptalEdildi;
        await _db.SaveChangesAsync();
        return null;
    }

    // Not yazilinca onayli randevu tamamlanir
    public async Task<string> NotYaz(Randevu randevu, string metin)
    {
        if (randevu.Durum != RandevuDurumu.Onaylandi && randevu.Durum != RandevuDurumu.Tamamlandi)
            return "Not yazmak için randevu onaylanmış olmalı.";
        if (randevu.Baslangic.Date > DateTime.Today)
            return "Randevu günü gelmeden tamamlanamaz.";
        if (string.IsNullOrWhiteSpace(metin) || metin.Length > 2000)
            return "Muayene notu boş olamaz, en fazla 2000 karakter olabilir.";

        if (randevu.MuayeneNotu == null)
            randevu.MuayeneNotu = new MuayeneNotu { Metin = metin };
        else
            randevu.MuayeneNotu.Metin = metin;

        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _db.SaveChangesAsync();
        return null;
    }

    // Muayene notu da birlikte silinir
    public async Task Sil(Randevu randevu)
    {
        _db.Randevular.Remove(randevu);
        await _db.SaveChangesAsync();
    }
}
