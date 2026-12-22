using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class Klinik
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Klinik adı en fazla 100 karakter olabilir")]
    [Display(Name = "Klinik Adı")]
    public string Ad { get; set; }

    [Required(ErrorMessage = "Adres boş olamaz")]
    [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir")]
    public string Adres { get; set; }

    [Required(ErrorMessage = "Telefon boş olamaz")]
    [RegularExpression(@"^(0[0-9]{10}|[1-9][0-9]{9})$", ErrorMessage = "Telefon sadece rakam olmalı (0 ile 11, 0 olmadan 10 hane).")]
    public string Telefon { get; set; }

    public ICollection<KlinikCalismaSaati> CalismaSaatleri { get; set; } = new List<KlinikCalismaSaati>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}