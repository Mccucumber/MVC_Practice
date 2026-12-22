using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// Kliniğin hangi gün kaçta açılıp kaçta kapandığı
public class KlinikCalismaSaati
{
    public int Id { get; set; }

    public int KlinikId { get; set; }
    public Klinik Klinik { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Açılış")]
    public TimeSpan Acilis { get; set; }

    [Display(Name = "Kapanış")]
    public TimeSpan Kapanis { get; set; }

    [Display(Name = "Kapalı")]
    public bool Kapali { get; set; }
}