using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class RandevularController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RandevuServisi _randevuServisi;

    public RandevularController(ApplicationDbContext context, RandevuServisi randevuServisi)
    {
        _context = context;
        _randevuServisi = randevuServisi;
    }

    // GET: Randevular
    public async Task<IActionResult> Index()
    {
        var sorgu = _context.Randevular
            .Include(r => r.Hayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            var kullaniciId = KullaniciId();
            sorgu = sorgu.Where(r => r.Hayvan!.HastaSahibi!.IdentityUserId == kullaniciId);
        }

        return View(await sorgu.OrderByDescending(r => r.RandevuTarihi).ToListAsync());
    }

    // GET: Randevular/Create
    public async Task<IActionResult> Create(int? hayvanId, int? hizmetId, int? veterinerId, DateTime? tarih)
    {
        await ListeleriHazirlaAsync(hayvanId, hizmetId, veterinerId);
        ViewBag.Tarih = (tarih ?? DateTime.Today.AddDays(1)).ToString("yyyy-MM-dd");

        if (hizmetId.HasValue && veterinerId.HasValue && tarih.HasValue)
        {
            var saatler = await _randevuServisi.UygunSaatleriGetirAsync(veterinerId.Value, hizmetId.Value, tarih.Value);
            ViewBag.Saatler = saatler
                .Select(s => new SelectListItem(s.ToString("HH:mm"), s.ToString("yyyy-MM-ddTHH:mm")))
                .ToList();
        }
        return View();
    }

    // POST: Randevular/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HayvanId,HizmetId,VeterinerId,RandevuTarihi")] Randevu randevu)
    {
        var hata = await _randevuServisi.RandevuOlusturAsync(randevu, KullaniciId(), User.IsInRole("Admin"));

        if (hata == null)
        {
            TempData["Mesaj"] = "Randevu talebiniz alındı. Onay bekleniyor.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Hata"] = hata;
        return RedirectToAction(nameof(Create), new
        {
            hayvanId = randevu.HayvanId,
            hizmetId = randevu.HizmetId,
            veterinerId = randevu.VeterinerId,
            tarih = randevu.RandevuTarihi.ToString("yyyy-MM-dd")
        });
    }

    private string? KullaniciId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private async Task ListeleriHazirlaAsync(int? hayvanId, int? hizmetId, int? veterinerId)
    {
        var hayvanSorgu = _context.Hayvanlar.AsQueryable();
        if (!User.IsInRole("Admin"))
        {
            var kullaniciId = KullaniciId();
            hayvanSorgu = hayvanSorgu.Where(h => h.HastaSahibi!.IdentityUserId == kullaniciId);
        }

        ViewBag.Hayvanlar = new SelectList(await hayvanSorgu.ToListAsync(), "Id", "Ad", hayvanId);
        ViewBag.Hizmetler = new SelectList(await _context.Hizmetler.ToListAsync(), "Id", "Ad", hizmetId);
        ViewBag.Veterinerler = new SelectList(await _context.Veterinerler.ToListAsync(), "Id", "AdSoyad", veterinerId);
    }
}