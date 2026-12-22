using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

// API ve MCP icin kullaniciya ozel anahtar
// Anahtarin kendisi degil, sifrelenmis (hash) hali saklanir
public class ApiAnahtari
{
    public int Id { get; set; }

    public string KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; }

    [Required(ErrorMessage = "Anahtar adı boş olamaz")]
    [StringLength(100, ErrorMessage = "Anahtar adı en fazla 100 karakter olabilir")]
    [Display(Name = "Anahtar Adı")]
    public string Ad { get; set; }

    [Required]
    public string AnahtarHash { get; set; }

    public DateTime OlusturmaZamani { get; set; } = DateTime.Now;

    public bool Iptal { get; set; }
}