using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class KlinikMcpAraclari
{
    private readonly KullaniciVeriServisi _veriServisi;
    private readonly RandevuServisi _randevuServisi;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KlinikMcpAraclari(KullaniciVeriServisi veriServisi, RandevuServisi randevuServisi,
        IHttpContextAccessor httpContextAccessor)
    {
        _veriServisi = veriServisi;
        _randevuServisi = randevuServisi;
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal Kullanici => _httpContextAccessor.HttpContext!.User;
    private string? KullaniciId => Kullanici.FindFirstValue(ClaimTypes.NameIdentifier);
    private bool AdminMi => Kullanici.IsInRole("Admin");
    private bool VeterinerMi => Kullanici.IsInRole("Veteriner");

    [McpServerTool(Name = "hizmetleri_listele", ReadOnly = true)]
    [Description("Kliniğin hizmetlerini; süre, ücret ve bu hizmeti veren veterinerlerle birlikte listeler.")]
    public async Task<object> HizmetleriListele()
    {
        var hizmetler = await _veriServisi.HizmetleriGetirAsync();
        return hizmetler.Select(h => new
        {
            h.Id,
            h.Ad,
            h.SureDakika,
            h.Ucret,
            Veterinerler = h.Veterinerler!.Select(v => new { v.Id, v.AdSoyad })
        }).ToList();
    }

    [McpServerTool(Name = "hayvanlarimi_listele", ReadOnly = true)]
    [Description("Giriş yapan kullanıcının evcil hayvanlarını listeler.")]
    public async Task<object> HayvanlarimiListele()
    {
        var hayvanlar = await _veriServisi.HayvanlariGetirAsync(KullaniciId, AdminMi);
        return hayvanlar.Select(h => new { h.Id, h.Ad, h.Tur, h.Irk, Sahibi = h.HastaSahibi?.AdSoyad }).ToList();
    }

    [McpServerTool(Name = "randevularimi_listele", ReadOnly = true)]
    [Description("Giriş yapan kullanıcının randevularını durumlarıyla birlikte listeler.")]
    public async Task<object> RandevularimiListele()
    {
        var randevular = await _veriServisi.RandevulariGetirAsync(KullaniciId, AdminMi, VeterinerMi);
        return randevular.Select(r => new
        {
            r.Id,
            Tarih = r.RandevuTarihi.ToString("dd.MM.yyyy HH:mm"),
            Hayvan = r.Hayvan?.Ad,
            Hizmet = r.Hizmet?.Ad,
            Veteriner = r.Veteriner?.AdSoyad,
            r.Durum,
            r.MuayeneNotu
        }).ToList();
    }

    [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
    [Description("Kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını getirir. Örn: 'Pamuk'un bir sonraki aşısı ne zaman?'")]
    public async Task<object> AsiTakvimi([Description("Evcil hayvanın adı (örn. Pamuk)")] string hayvanAdi)
    {
        var hayvanlar = await _veriServisi.AsiTakvimiGetirAsync(KullaniciId, AdminMi, hayvanAdi);
        if (hayvanlar.Count == 0)
            return "Bu isimde bir evcil hayvanınız bulunamadı.";

        var bugun = DateTime.Today;
        return hayvanlar.Select(h => new
        {
            h.Id,
            h.Ad,
            YapilanAsilar = h.AsiKayitlari!
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new { a.AsiAdi, Tarih = a.YapildigiTarih.ToString("dd.MM.yyyy") }),
            YaklasanDozlar = h.AsiKayitlari!
                .Where(a => a.SonrakiDozTarihi != null && a.SonrakiDozTarihi >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .Select(a => new { a.AsiAdi, Tarih = a.SonrakiDozTarihi!.Value.ToString("dd.MM.yyyy") })
        }).ToList();
    }

    [McpServerTool(Name = "uygun_saatleri_getir", ReadOnly = true)]
    [Description("Seçilen veteriner, hizmet ve gün için boş randevu saatlerini getirir.")]
    public async Task<object> UygunSaatleriGetir(
        [Description("Veterinerin Id'si")] int veterinerId,
        [Description("Hizmetin Id'si")] int hizmetId,
        [Description("Gün, yyyy-MM-dd biçiminde (örn. 2026-12-21)")] string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
            return "Tarih yyyy-MM-dd biçiminde olmalıdır.";

        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(veterinerId, hizmetId, gun);
        return saatler.Select(s => s.ToString("HH:mm")).ToList();
    }

    [McpServerTool(Name = "randevu_al", Destructive = false)]
    [Description("Kullanıcının kendi evcil hayvanı için randevu oluşturur. Randevu 'Bekliyor' durumunda başlar.")]
    public async Task<string> RandevuAl(
        [Description("Kullanıcının kendi hayvanının Id'si")] int hayvanId,
        [Description("Veterinerin Id'si")] int veterinerId,
        [Description("Hizmetin Id'si")] int hizmetId,
        [Description("Randevu zamanı, yyyy-MM-dd HH:mm biçiminde (örn. 2026-12-21 10:30)")] string tarihSaat)
    {
        if (!DateTime.TryParseExact(tarihSaat, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
            return "Tarih ve saat yyyy-MM-dd HH:mm biçiminde olmalıdır.";

        var randevu = new Randevu
        {
            HayvanId = hayvanId,
            VeterinerId = veterinerId,
            HizmetId = hizmetId,
            RandevuTarihi = zaman
        };

        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, KullaniciId, AdminMi);
        return hata ?? "Randevu oluşturuldu (Id: " + randevu.Id + "). Durum: Bekliyor.";
    }

    [McpServerTool(Name = "randevu_iptal_et", Destructive = true)]
    [Description("Kullanıcının kendi ileri tarihli randevusunu iptal eder.")]
    public async Task<string> RandevuIptalEt([Description("İptal edilecek randevunun Id'si")] int randevuId)
    {
        var hata = await _randevuServisi.DurumDegistirAsync(randevuId, "İptal", KullaniciId, AdminMi);
        return hata ?? "Randevu iptal edildi.";
    }
}
