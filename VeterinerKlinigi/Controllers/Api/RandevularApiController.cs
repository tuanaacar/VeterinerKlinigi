using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Dtos;
using VeterinerKlinigi.Mcp;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(AuthenticationSchemes = McpAnahtariHandler.SemaAdi)]
public class RandevularApiController : ControllerBase
{
    private readonly KullaniciVeriServisi _veriServisi;
    private readonly RandevuServisi _randevuServisi;

    public RandevularApiController(KullaniciVeriServisi veriServisi, RandevuServisi randevuServisi)
    {
        _veriServisi = veriServisi;
        _randevuServisi = randevuServisi;
    }

    
    [HttpGet]
    public async Task<ActionResult<List<RandevuDto>>> Listele(string? durum)
    {
        var randevular = await KendiRandevularimAsync();

        var sonuc = randevular
            .Where(r => durum == null || r.Durum == durum)
            .Select(RandevuDtoYap)
            .ToList();
        return Ok(sonuc);
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        var randevu = (await KendiRandevularimAsync()).FirstOrDefault(r => r.Id == id);
        if (randevu == null) return NotFound(new { mesaj = "Randevu bulunamadı." });
        return Ok(RandevuDtoYap(randevu));
    }

    
    [HttpGet("uygun-saatler")]
    public async Task<ActionResult<List<string>>> UygunSaatler(int veterinerId, int hizmetId, DateTime? tarih)
    {
        if (tarih == null)
            return BadRequest(new { mesaj = "tarih parametresi zorunludur (örn. 2026-12-21)." });

        var hata = await HizmetVeVeterinerKontrolAsync(hizmetId, veterinerId);
        if (hata != null) return hata;

        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(veterinerId, hizmetId, tarih.Value);
        return Ok(saatler.Select(s => s.ToString("yyyy-MM-ddTHH:mm:ss")).ToList());
    }

    
    [HttpPost]
    public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturDto istek)
    {
        // [ApiController] sayesinde DTO'daki kurallara uymayan istek buraya gelmeden 400 döner.
        var hayvanlar = await _veriServisi.HayvanlariGetirAsync(KullaniciId(), User.IsInRole("Admin"));
        if (!hayvanlar.Any(h => h.Id == istek.HayvanId))
            return NotFound(new { mesaj = "Evcil hayvan bulunamadı." });

        var hata = await HizmetVeVeterinerKontrolAsync(istek.HizmetId!.Value, istek.VeterinerId!.Value);
        if (hata != null) return hata;

        var randevu = new Randevu
        {
            HayvanId = istek.HayvanId!.Value,
            VeterinerId = istek.VeterinerId.Value,
            HizmetId = istek.HizmetId.Value,
            RandevuTarihi = istek.RandevuTarihi!.Value
        };

        var servisHatasi = await _randevuServisi.RandevuOlusturAsync(randevu, KullaniciId(), User.IsInRole("Admin"));
        if (servisHatasi != null) return BadRequest(new { mesaj = servisHatasi });

        var olusan = (await KendiRandevularimAsync()).First(r => r.Id == randevu.Id);
        return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, RandevuDtoYap(olusan));
    }

    
    [HttpPost("{id}/iptal")]
    public async Task<ActionResult<RandevuDto>> IptalEt(int id)
    {
        if (!(await KendiRandevularimAsync()).Any(r => r.Id == id))
            return NotFound(new { mesaj = "Randevu bulunamadı." });

        var servisHatasi = await _randevuServisi.DurumDegistirAsync(id, "İptal", KullaniciId(), User.IsInRole("Admin"));
        if (servisHatasi != null) return BadRequest(new { mesaj = servisHatasi });

        var guncel = (await KendiRandevularimAsync()).First(r => r.Id == id);
        return Ok(RandevuDtoYap(guncel));
    }

    private string? KullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private Task<List<Randevu>> KendiRandevularimAsync() =>
        _veriServisi.RandevulariGetirAsync(KullaniciId(), User.IsInRole("Admin"), User.IsInRole("Veteriner"));

    // Hizmet yoksa 404, veteriner bu hizmeti vermiyorsa 400 döner; sorun yoksa null.
    private async Task<ActionResult?> HizmetVeVeterinerKontrolAsync(int hizmetId, int veterinerId)
    {
        var hizmet = (await _veriServisi.HizmetleriGetirAsync()).FirstOrDefault(h => h.Id == hizmetId);
        if (hizmet == null)
            return NotFound(new { mesaj = "Hizmet bulunamadı." });
        if (!hizmet.Veterinerler!.Any(v => v.Id == veterinerId))
            return BadRequest(new { mesaj = "Bu veteriner seçilen hizmeti vermiyor." });
        return null;
    }

    private static RandevuDto RandevuDtoYap(Randevu r) => new RandevuDto
    {
        Id = r.Id,
        RandevuTarihi = r.RandevuTarihi,
        Durum = r.Durum,
        MuayeneNotu = r.MuayeneNotu,
        HayvanId = r.HayvanId,
        HayvanAdi = r.Hayvan?.Ad,
        HizmetId = r.HizmetId,
        HizmetAdi = r.Hizmet?.Ad,
        VeterinerId = r.VeterinerId,
        VeterinerAdi = r.Veteriner?.AdSoyad
    };
}