using Microsoft.EntityFrameworkCore;
using PatiliDostumVet.Data;
using PatiliDostumVet.Models;

namespace PatiliDostumVet.Services;

public class VeterinerServisi
{
    private readonly AppDbContext _db;

    public VeterinerServisi(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<VeterinerDto>> Listele(int? klinikId, int? uzmanlikId, int? hizmetId)
    {
        var sorgu = _db.Veterinerler.AsQueryable();
        if (klinikId != null)
            sorgu = sorgu.Where(v => v.KlinikId == klinikId);
        if (uzmanlikId != null)
            sorgu = sorgu.Where(v => v.Uzmanliklar.Any(u => u.Id == uzmanlikId));
        if (hizmetId != null)
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));

        return await DtoYap(sorgu.OrderBy(v => v.AdSoyad)).ToListAsync();
    }

    public async Task<VeterinerDto> Getir(int id)
    {
        return await DtoYap(_db.Veterinerler.Where(v => v.Id == id)).FirstOrDefaultAsync();
    }

    private IQueryable<VeterinerDto> DtoYap(IQueryable<Veteriner> sorgu)
    {
        return sorgu.Select(v => new VeterinerDto
        {
            Id = v.Id,
            AdSoyad = v.AdSoyad,
            Klinik = v.Klinik.Ad,
            Uzmanliklar = v.Uzmanliklar.Select(u => u.Ad).ToList(),
            Hizmetler = v.Hizmetler.Select(h => h.Ad).ToList()
        });
    }
}