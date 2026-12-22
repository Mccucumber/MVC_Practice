using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class VeterinerViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunlu.")]
    [StringLength(100)]
    public string AdSoyad { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
    public string Eposta { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalı.")]
    public string Sifre { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Klinik seç.")]
    public int KlinikId { get; set; }

    [StringLength(500)]
    public string Biyografi { get; set; }

    public List<int> UzmanlikIdler { get; set; } = new List<int>();
    public List<int> HizmetIdler { get; set; } = new List<int>();
}