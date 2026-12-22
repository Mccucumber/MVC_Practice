using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models
{
    public class GirisViewModel
    {
        [Required(ErrorMessage = "E-posta zorunlu.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; }

        [Required(ErrorMessage = "Şifre zorunlu.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; }

        [Display(Name = "Beni hatırla")]
        public bool BeniHatirla { get; set; }
    }
}