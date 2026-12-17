using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Dtos;
using VeterinerKlinigi.Mcp;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/hayvanlar")]
[Authorize(AuthenticationSchemes = McpAnahtariHandler.SemaAdi)]
public class HayvanlarApiController : ControllerBase
{
    private readonly KullaniciVeriServisi _veriServisi;

    public HayvanlarApiController(KullaniciVeriServisi veriServisi)
    {
        _veriServisi = veriServisi;
    }

    // GET: api/hayvanlar  (sadece giriş yapanın hayvanları)
    [HttpGet]
    public async Task<ActionResult<List<HayvanDto>>> Listele()
    {
        var hayvanlar = await _veriServisi.HayvanlariGetirAsync(KullaniciId(), User.IsInRole("Admin"));
        return Ok(hayvanlar.Select(h => new HayvanDto
        {
            Id = h.Id,
            Ad = h.Ad,
            Tur = h.Tur,
            Irk = h.Irk,
            DogumTarihi = h.DogumTarihi,
            Kilo = h.Kilo
        }).ToList());
    }

    // GET: api/hayvanlar/5
    [HttpGet("{id}")]
    public async Task<ActionResult<HayvanDto>> Getir(int id)
    {
        var hayvanlar = await _veriServisi.HayvanlariGetirAsync(KullaniciId(), User.IsInRole("Admin"));
        var h = hayvanlar.FirstOrDefault(x => x.Id == id);
        if (h == null) return NotFound(new { mesaj = "Evcil hayvan bulunamadı." });

        return Ok(new HayvanDto
        {
            Id = h.Id,
            Ad = h.Ad,
            Tur = h.Tur,
            Irk = h.Irk,
            DogumTarihi = h.DogumTarihi,
            Kilo = h.Kilo
        });
    }

    private string? KullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}