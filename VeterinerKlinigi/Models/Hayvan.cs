using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class Hayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [Display(Name = "Hayvan Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [Display(Name = "Tür (Kedi, Köpek vb.)")]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [Display(Name = "Irk")]
        public string Irk { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? DogumTarihi { get; set; }

        [Range(0.1, 200, ErrorMessage = "Geçerli bir kilo değeri giriniz.")]
        [Display(Name = "Kilo (kg)")]
        public double? Kilo { get; set; }

        [Display(Name = "Fotoğraf Yolu")]
        public string? FotografYolu { get; set; }

        [Required]
        [Display(Name = "Hasta Sahibi")]
        public int HastaSahibiId { get; set; }
        public HastaSahibi? HastaSahibi { get; set; }

        public ICollection<Randevu>? Randevular { get; set; }
        public ICollection<AsiKaydi>? AsiKayitlari { get; set; }
    }
}
