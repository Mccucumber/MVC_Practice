using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// Tamamlanan randevu icin veterinerin yazdigi not (bire bir)
public class MuayeneNotu
{
    public int Id { get; set; }

    public int RandevuId { get; set; }
    public Randevu Randevu { get; set; }

    [Required(ErrorMessage = "Muayene notu boş olamaz")]
    [StringLength(2000, ErrorMessage = "Not en fazla 2000 karakter olabilir")]
    [Display(Name = "Muayene Notu")]
    public string Metin { get; set; }

    public DateTime OlusturmaZamani { get; set; } = DateTime.Now;
}