using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class HayvanlarController : Controller
{
    private readonly ApplicationDbContext _context;

    public HayvanlarController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Hayvanlar
    public async Task<IActionResult> Index()
    {
        var liste = await ErisilebilirHayvanlar()
            .Include(h => h.HastaSahibi)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(liste);
    }

    // GET: Hayvanlar/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await ErisilebilirHayvanlar()
            .Include(h => h.HastaSahibi)
            .Include(h => h.AsiKayitlari)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        return View(hayvan);
    }

    // GET: Hayvanlar/Create
    public async Task<IActionResult> Create()
    {
        if (!AdminMi() && await KendiProfilIdAsync() == null)
            return RedirectToAction("ProfilOlustur", "HastaSahipleri");

        await SahipListesiHazirlaAsync();
        return View();
    }

    // POST: Hayvanlar/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo,HastaSahibiId")] Hayvan hayvan)
    {
        await SahibiBelirleAsync(hayvan);

        if (ModelState.IsValid)
        {
            _context.Hayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await SahipListesiHazirlaAsync(hayvan.HastaSahibiId);
        return View(hayvan);
    }

    // GET: Hayvanlar/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await ErisilebilirHayvanlar().FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        await SahipListesiHazirlaAsync(hayvan.HastaSahibiId);
        return View(hayvan);
    }

    // POST: Hayvanlar/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo,HastaSahibiId")] Hayvan hayvan)
    {
        if (id != hayvan.Id) return NotFound();

        var mevcut = await ErisilebilirHayvanlar().FirstOrDefaultAsync(h => h.Id == id);
        if (mevcut == null) return NotFound();

        await SahibiBelirleAsync(hayvan);

        if (ModelState.IsValid)
        {
            mevcut.Ad = hayvan.Ad;
            mevcut.Tur = hayvan.Tur;
            mevcut.Irk = hayvan.Irk;
            mevcut.DogumTarihi = hayvan.DogumTarihi;
            mevcut.Kilo = hayvan.Kilo;
            mevcut.HastaSahibiId = hayvan.HastaSahibiId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await SahipListesiHazirlaAsync(hayvan.HastaSahibiId);
        return View(hayvan);
    }

    // GET: Hayvanlar/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var hayvan = await ErisilebilirHayvanlar()
            .Include(h => h.HastaSahibi)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan == null) return NotFound();

        return View(hayvan);
    }

    // POST: Hayvanlar/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hayvan = await ErisilebilirHayvanlar().FirstOrDefaultAsync(h => h.Id == id);
        if (hayvan != null)
        {
            _context.Hayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool AdminMi()
    {
        return User.IsInRole("Admin");
    }

    private string? KullaniciId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private IQueryable<Hayvan> ErisilebilirHayvanlar()
    {
        if (AdminMi()) return _context.Hayvanlar;

        var kullaniciId = KullaniciId();
        return _context.Hayvanlar.Where(h => h.HastaSahibi!.IdentityUserId == kullaniciId);
    }

    private async Task<int?> KendiProfilIdAsync()
    {
        var kullaniciId = KullaniciId();
        return await _context.HastaSahipleri
            .Where(h => h.IdentityUserId == kullaniciId)
            .Select(h => (int?)h.Id)
            .FirstOrDefaultAsync();
    }

    private async Task SahibiBelirleAsync(Hayvan hayvan)
    {
        if (AdminMi())
        {
            if (!await _context.HastaSahipleri.AnyAsync(h => h.Id == hayvan.HastaSahibiId))
                ModelState.AddModelError(nameof(hayvan.HastaSahibiId), "Geçerli bir hasta sahibi seçiniz.");
        }
        else
        {
            var profilId = await KendiProfilIdAsync();
            if (profilId == null)
                ModelState.AddModelError(string.Empty, "Önce profilinizi oluşturmalısınız.");
            else
                hayvan.HastaSahibiId = profilId.Value;
        }
    }

    private async Task SahipListesiHazirlaAsync(int? seciliId = null)
    {
        if (AdminMi())
        {
            var sahipler = await _context.HastaSahipleri.OrderBy(h => h.AdSoyad).ToListAsync();
            ViewBag.HastaSahipleri = new SelectList(sahipler, "Id", "AdSoyad", seciliId);
        }
    }
}
