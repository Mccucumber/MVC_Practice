using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// Veterinerin her hafta hangi gun hangi saatler arasi musait oldugu
public class VeterinerMusaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner Veteriner { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Başlangıç")]
    public TimeSpan Baslangic { get; set; }

    [Display(Name = "Bitiş")]
    public TimeSpan Bitis { get; set; }
}