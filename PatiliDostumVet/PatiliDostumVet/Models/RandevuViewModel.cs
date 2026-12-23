using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class RandevuViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Hayvan seç.")]
    [Display(Name = "Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Hizmet seç.")]
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veteriner seç.")]
    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih seç.")]
    [DataType(DataType.Date)]
    public DateTime Tarih { get; set; }

    [Required(ErrorMessage = "Saat seç.")]
    public TimeSpan? Saat { get; set; }
}
