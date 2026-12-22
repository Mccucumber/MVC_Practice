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
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir")]
    public string Telefon { get; set; }

    public ICollection<KlinikCalismaSaati> CalismaSaatleri { get; set; } = new List<KlinikCalismaSaati>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}