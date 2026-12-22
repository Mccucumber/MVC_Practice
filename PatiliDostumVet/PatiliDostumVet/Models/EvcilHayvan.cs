using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatiliDostumVet.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    // Hayvanin sahibi (uye)
    public string SahipId { get; set; }
    public Kullanici Sahip { get; set; }

    [Required(ErrorMessage = "Hayvanın adı boş olamaz")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
    [Display(Name = "Adı")]
    public string Ad { get; set; }

    [Required(ErrorMessage = "Tür boş olamaz")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir")]
    [Display(Name = "Tür")]
    public string Tur { get; set; }

    [StringLength(50, ErrorMessage = "Irk en fazla 50 karakter olabilir")]
    [Display(Name = "Irk")]
    public string Irk { get; set; }

    [Required(ErrorMessage = "Doğum tarihi boş olamaz")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Range(0.1, 500, ErrorMessage = "Kilo 0,1 ile 500 arasında olmalı")]
    [Column(TypeName = "decimal(6,2)")]
    [Display(Name = "Kilo (kg)")]
    public decimal Kilo { get; set; }

    // Fotograf zorunlu degil
    [Display(Name = "Fotoğraf")]
    public string FotografYolu { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}