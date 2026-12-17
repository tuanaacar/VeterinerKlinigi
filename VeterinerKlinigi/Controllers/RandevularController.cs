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

        var kullaniciId = KullaniciId();
        if (User.IsInRole("Admin"))
        {
            // Admin tüm randevuları görür
        }
        else if (User.IsInRole("Veteriner"))
        {
            sorgu = sorgu.Where(r => r.Veteriner!.IdentityUserId == kullaniciId);
        }
        else
        {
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

    // POST: Randevular/Onayla/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Onayla(int id)
    {
        return await DurumDegistir(id, "Onaylandı");
    }

    // POST: Randevular/Reddet/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Reddet(int id)
    {
        return await DurumDegistir(id, "Reddedildi");
    }

    // POST: Randevular/IptalEt/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt(int id)
    {
        return await DurumDegistir(id, "İptal");
    }

    // GET: Randevular/MuayeneNotu/5
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> MuayeneNotu(int? id)
    {
        if (id == null) return NotFound();

        var randevu = await _context.Randevular
            .Include(r => r.Hayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null) return NotFound();
        if (!User.IsInRole("Admin") && randevu.Veteriner?.IdentityUserId != KullaniciId()) return NotFound();

        return View(randevu);
    }

    // POST: Randevular/MuayeneNotu/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> MuayeneNotu(int id, string? muayeneNotu)
    {
        var hata = await _randevuServisi.MuayeneNotuKaydetAsync(id, muayeneNotu, KullaniciId(), User.IsInRole("Admin"));
        if (hata == null)
        {
            TempData["Mesaj"] = "Muayene notu kaydedildi, randevu tamamlandı.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Hata"] = hata;
        return RedirectToAction(nameof(MuayeneNotu), new { id });
    }

    private async Task<IActionResult> DurumDegistir(int id, string yeniDurum)
    {
        var hata = await _randevuServisi.DurumDegistirAsync(id, yeniDurum, KullaniciId(), User.IsInRole("Admin"));
        if (hata == null)
            TempData["Mesaj"] = "Randevu durumu \"" + yeniDurum + "\" olarak güncellendi.";
        else
            TempData["Hata"] = hata;
        return RedirectToAction(nameof(Index));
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