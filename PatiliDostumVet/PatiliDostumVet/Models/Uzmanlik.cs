using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// Ornek: Kucuk hayvan, Egzotik hayvan, Cerrahi, Dermatoloji
public class Uzmanlik
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Uzmanlık adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Uzmanlık adı en fazla 100 karakter olabilir")]
    [Display(Name = "Uzmanlık Alanı")]
    public string Ad { get; set; }

    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}