using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/hizmetler")]
public class HizmetlerApiController : ControllerBase
{
    private readonly KullaniciVeriServisi _veriServisi;

    public HizmetlerApiController(KullaniciVeriServisi veriServisi)
    {
        _veriServisi = veriServisi;
    }

    // GET: api/hizmetler  (herkese açık)
    [HttpGet]
    public async Task<ActionResult<List<HizmetDto>>> Listele()
    {
        var hizmetler = await _veriServisi.HizmetleriGetirAsync();
        return Ok(hizmetler.Select(HizmetDtoYap).ToList());
    }

    // GET: api/hizmetler/5
    [HttpGet("{id}")]
    public async Task<ActionResult<HizmetDto>> Getir(int id)
    {
        var hizmetler = await _veriServisi.HizmetleriGetirAsync();
        var hizmet = hizmetler.FirstOrDefault(h => h.Id == id);
        if (hizmet == null) return NotFound(new { mesaj = "Hizmet bulunamadı." });
        return Ok(HizmetDtoYap(hizmet));
    }

    private static HizmetDto HizmetDtoYap(Models.Hizmet h) => new HizmetDto
    {
        Id = h.Id,
        Ad = h.Ad,
        SureDakika = h.SureDakika,
        Ucret = h.Ucret,
        Veterinerler = h.Veterinerler!
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerOzetDto { Id = v.Id, AdSoyad = v.AdSoyad })
            .ToList()
    };
}