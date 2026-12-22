using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatiliDostumVet.Models;

public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; }

    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; }

    [Display(Name = "Başlangıç")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş")]
    public DateTime Bitis { get; set; }

    // Randevu alindigi andaki sure ve ucret saklanir
    // (hizmetin fiyati sonra degisse bile bu randevu bozulmasin)
    [Display(Name = "Süre (dk)")]
    public int SureDakika { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Ücret (TL)")]
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(300, ErrorMessage = "Red nedeni en fazla 300 karakter olabilir")]
    [Display(Name = "Red Nedeni")]
    public string RedNedeni { get; set; }

    public DateTime OlusturmaZamani { get; set; } = DateTime.Now;

    public MuayeneNotu MuayeneNotu { get; set; }
}