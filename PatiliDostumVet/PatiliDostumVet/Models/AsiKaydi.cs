using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; }

    [Required(ErrorMessage = "Aşı adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir")]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; }

    [Required(ErrorMessage = "Yapıldığı tarih boş olamaz")]
    [DataType(DataType.Date)]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime YapildigiTarih { get; set; }

    // Bir sonraki doz yoksa bos birakilabilir
    [DataType(DataType.Date)]
    [Display(Name = "Sonraki Doz Tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; }
}