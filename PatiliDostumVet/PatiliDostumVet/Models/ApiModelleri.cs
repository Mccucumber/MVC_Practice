using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// API ve MCP entity yerine bu siniflari dondurur
public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Klinik { get; set; }
    public List<string> Uzmanliklar { get; set; }
    public List<string> Hizmetler { get; set; }
}

public class HayvanDto
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Tur { get; set; }
    public string Irk { get; set; }
    public DateTime DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
}

public class AsiDto
{
    public string HayvanAdi { get; set; }
    public string AsiAdi { get; set; }
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
}

// POST ile gelen asi bilgisi
public class AsiEkleDto
{
    [Required(ErrorMessage = "Aşı adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir")]
    public string AsiAdi { get; set; }

    [Required(ErrorMessage = "Yapıldığı tarih boş olamaz")]
    public DateTime? YapildigiTarih { get; set; }

    public DateTime? SonrakiDozTarihi { get; set; }
}
