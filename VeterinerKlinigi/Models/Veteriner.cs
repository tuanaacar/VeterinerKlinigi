using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Veteriner adı soyadı zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [RegularExpression(@"^0[0-9]{10}$", ErrorMessage = "Telefon numarası 0 ile başlamalı ve 11 haneli olmalıdır (örn. 05321234567).")]
        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        public string? IdentityUserId { get; set; }

        public ICollection<VeterinerMusaitlik>? MusaitlikSaatleri { get; set; }
        public ICollection<Randevu>? Randevular { get; set; }
        public ICollection<Hizmet>? Hizmetler {get; set;}
    }
}