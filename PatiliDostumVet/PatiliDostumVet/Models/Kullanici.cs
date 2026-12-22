using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PatiliDostumVet.Models;

public class Kullanici : IdentityUser
{
    [Required(ErrorMessage = "Ad soyad boş olamaz")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; }

    public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();
}