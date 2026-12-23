using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

// API anahtari uretme, listeleme, iptal ve dogrulama
public class ApiAnahtariServisi
{
    private readonly AppDbContext _db;

    public ApiAnahtariServisi(AppDbContext db)
    {
        _db = db;
    }

    // Anahtarin duz hali sadece burada doner, veritabanina hash yazilir
    public async Task<string> Uret(string kullaniciId, string ad)
    {
        var anahtar = "pd_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        _db.ApiAnahtarlari.Add(new ApiAnahtari
        {
            KullaniciId = kullaniciId,
            Ad = ad,
            AnahtarHash = Hashle(anahtar)
        });
        await _db.SaveChangesAsync();
        return anahtar;
    }

    public async Task<List<ApiAnahtari>> Listele(string kullaniciId)
    {
        return await _db.ApiAnahtarlari.Where(a => a.KullaniciId == kullaniciId)
            .OrderByDescending(a => a.OlusturmaZamani).ToListAsync();
    }

    // Sadece kendi anahtarini iptal edebilir
    public async Task<bool> IptalEt(int id, string kullaniciId)
    {
        var kayit = await _db.ApiAnahtarlari.FirstOrDefaultAsync(a => a.Id == id && a.KullaniciId == kullaniciId);
        if (kayit == null)
            return false;

        kayit.Iptal = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<ApiAnahtari> Bul(string anahtar)
    {
        var hash = Hashle(anahtar);
        return await _db.ApiAnahtarlari.Include(a => a.Kullanici)
            .FirstOrDefaultAsync(a => a.AnahtarHash == hash && !a.Iptal);
    }

    private static string Hashle(string metin)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(metin)));
    }
}
