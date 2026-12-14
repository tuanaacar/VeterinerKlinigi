using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Randevu tarihi ve saati zorunludur.")]
        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime RandevuTarihi { get; set; }

        [Display(Name = "Durum")]
        public string Durum { get; set; } = "Bekliyor";

        [Display(Name = "Muayene Notu")]
        public string? MuayeneNotu { get; set; }

        [Required]
        [Display(Name = "Evcil Hayvan")]
        public int HayvanId { get; set; }
        public Hayvan? Hayvan { get; set; }

        [Required]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required]
        [Display(Name = "Hizmet")]
        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }
    }
}
