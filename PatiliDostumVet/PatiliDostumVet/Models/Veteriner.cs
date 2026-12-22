using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class Veteriner
{
    public int Id { get; set; }

    // Veterinerin giris yapabilmesi icin bir kullanici hesabi var
    public string KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; }

    public int KlinikId { get; set; }
    public Klinik Klinik { get; set; }

    [Required(ErrorMessage = "Ad soyad boş olamaz")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; }

    [StringLength(500, ErrorMessage = "Biyografi en fazla 500 karakter olabilir")]
    [Display(Name = "Hakkında")]
    public string Biyografi { get; set; }

    public ICollection<Uzmanlik> Uzmanliklar { get; set; } = new List<Uzmanlik>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<VeterinerMusaitlik> Musaitlikler { get; set; } = new List<VeterinerMusaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}