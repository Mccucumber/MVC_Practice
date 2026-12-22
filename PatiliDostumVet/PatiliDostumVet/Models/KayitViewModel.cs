using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models
{
    public class KayitViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunlu.")]
        [Display(Name = "Ad Soyad")]
        [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "E-posta zorunlu.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon gir.")]
        [Display(Name = "Telefon")]
        [RegularExpression(@"^(0[0-9]{10}|[1-9][0-9]{9})$", ErrorMessage = "Telefon sadece rakam olmalı (0 ile 11, 0 olmadan 10 hane).")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Şifre zorunlu.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalı.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı zorunlu.")]
        [DataType(DataType.Password)]
        [Compare("Sifre", ErrorMessage = "Şifreler aynı değil.")]
        [Display(Name = "Şifre (Tekrar)")]
        public string SifreTekrar { get; set; }
    }
}