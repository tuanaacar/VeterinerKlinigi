using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Dtos;

// API'nin dışarıya verdiği veriler. Veritabanı modelleri doğrudan dönülmez.

public class VeterinerOzetDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
}

public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public List<VeterinerOzetDto> Veterinerler { get; set; } = new();
}

public class HayvanDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public DateTime? DogumTarihi { get; set; }
    public double? Kilo { get; set; }
}

public class RandevuDto
{
    public int Id { get; set; }
    public DateTime RandevuTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? MuayeneNotu { get; set; }
    public int HayvanId { get; set; }
    public string? HayvanAdi { get; set; }
    public int HizmetId { get; set; }
    public string? HizmetAdi { get; set; }
    public int VeterinerId { get; set; }
    public string? VeterinerAdi { get; set; }
}

// API'ye gelen veri: yeni randevu isteği
public class RandevuOlusturDto
{
    [Required(ErrorMessage = "HayvanId zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir HayvanId giriniz.")]
    public int? HayvanId { get; set; }

    [Required(ErrorMessage = "VeterinerId zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir VeterinerId giriniz.")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "HizmetId zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir HizmetId giriniz.")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "RandevuTarihi zorunludur (örn. 2026-12-21T10:00:00).")]
    public DateTime? RandevuTarihi { get; set; }
}