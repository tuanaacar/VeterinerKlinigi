using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class HastaSahibi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^0[0-9]{10}$", ErrorMessage = "Telefon numarası 0 ile başlamalı ve 11 haneli olmalıdır (örn. 05321234567).")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-Posta")]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        public string? Adres { get; set; }

        public string? IdentityUserId { get; set; }
        public ICollection<Hayvan>? Hayvanlar { get; set; }

    }
}