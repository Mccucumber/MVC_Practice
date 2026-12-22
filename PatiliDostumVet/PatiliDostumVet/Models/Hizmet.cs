using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatiliDostumVet.Models;

public class Hizmet
{
    public int Id { get; set; }

    public int KlinikId { get; set; }
    public Klinik Klinik { get; set; }

    [Required(ErrorMessage = "Hizmet adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
    [Display(Name = "Açıklama")]
    public string Aciklama { get; set; }

    [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalı")]
    [Display(Name = "Süre (dk)")]
    public int SureDakika { get; set; }

    [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100000 arasında olmalı")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Ücret (TL)")]
    public decimal Ucret { get; set; }

    public bool Aktif { get; set; } = true;

    // Bu hizmeti verebilen veterinerler (coka cok)
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}