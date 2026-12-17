using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerlerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerlerController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Veterinerler
    public async Task<IActionResult> Index()
    {
        var veterinerler = await _context.Veterinerler.Include(v => v.Hizmetler).ToListAsync();

        var hesapIdleri = veterinerler.Where(v => v.IdentityUserId != null).Select(v => v.IdentityUserId).ToList();
        ViewBag.Hesaplar = await _context.Users
            .Where(u => hesapIdleri.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Email);

        return View(veterinerler);
    }

    // GET: Veterinerler/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veteriner == null) return NotFound();

        return View(veteriner);
    }

    // GET: Veterinerler/Create
    public IActionResult Create()
    {
        ViewBag.Hizmetler = new MultiSelectList(_context.Hizmetler, "Id", "Ad");
        return View();
    }

    // POST: Veterinerler/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,AdSoyad,UzmanlikAlani,Telefon")] Veteriner veteriner, int[] secilenHizmetler)
    {
        if (ModelState.IsValid)
        {
            veteriner.Hizmetler = await _context.Hizmetler
                .Where(h => secilenHizmetler.Contains(h.Id))
                .ToListAsync();

            _context.Add(veteriner);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Hizmetler = new MultiSelectList(_context.Hizmetler, "Id", "Ad", secilenHizmetler);
        return View(veteriner);
    }

    // GET: Veterinerler/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner == null) return NotFound();

        ViewBag.Hizmetler = new MultiSelectList(_context.Hizmetler, "Id", "Ad",
            veteriner.Hizmetler!.Select(h => h.Id));

        if (veteriner.IdentityUserId != null)
        {
            var hesap = await _userManager.FindByIdAsync(veteriner.IdentityUserId);
            ViewBag.HesapEmail = hesap?.Email;
        }
        return View(veteriner);
    }

    // POST: Veterinerler/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AdSoyad,UzmanlikAlani,Telefon")] Veteriner veteriner, int[] secilenHizmetler, string? hesapEmail)
    {
        if (id != veteriner.Id) return NotFound();

        var yeniHesap = await HesapKontrolEtAsync(id, hesapEmail);

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Veterinerler
                .Include(v => v.Hizmetler)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (mevcut == null) return NotFound();

            mevcut.AdSoyad = veteriner.AdSoyad;
            mevcut.UzmanlikAlani = veteriner.UzmanlikAlani;
            mevcut.Telefon = veteriner.Telefon;

            mevcut.Hizmetler!.Clear();
            var secilenler = await _context.Hizmetler
                .Where(h => secilenHizmetler.Contains(h.Id))
                .ToListAsync();
            foreach (var hizmet in secilenler)
            {
                mevcut.Hizmetler.Add(hizmet);
            }

            await HesabiBaglaAsync(mevcut, yeniHesap);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Hizmetler = new MultiSelectList(_context.Hizmetler, "Id", "Ad", secilenHizmetler);
        ViewBag.HesapEmail = hesapEmail;
        return View(veteriner);
    }

    // GET: Veterinerler/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veteriner == null) return NotFound();

        return View(veteriner);
    }

    // POST: Veterinerler/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);
        if (veteriner != null)
        {
            await HesabiBaglaAsync(veteriner, null);
            _context.Veterinerler.Remove(veteriner);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Formdaki e-postayý kontrol eder; uygunsa kullanýcýyý döner, deðilse hata ekler.
    private async Task<IdentityUser?> HesapKontrolEtAsync(int veterinerId, string? hesapEmail)
    {
        if (string.IsNullOrWhiteSpace(hesapEmail)) return null;

        var kullanici = await _userManager.FindByEmailAsync(hesapEmail.Trim());
        if (kullanici == null)
        {
            ModelState.AddModelError(string.Empty, "Bu e-posta ile kayýtlý bir kullanýcý bulunamadý. Kullanýcý önce Register sayfasýndan kayýt olmalýdýr.");
            return null;
        }
        if (await _userManager.IsInRoleAsync(kullanici, "Admin"))
        {
            ModelState.AddModelError(string.Empty, "Admin hesabý veterinere baðlanamaz.");
            return null;
        }
        if (await _context.Veterinerler.AnyAsync(v => v.IdentityUserId == kullanici.Id && v.Id != veterinerId))
        {
            ModelState.AddModelError(string.Empty, "Bu hesap zaten baþka bir veterinere baðlý.");
            return null;
        }
        if (await _context.HastaSahipleri.AnyAsync(h => h.IdentityUserId == kullanici.Id))
        {
            ModelState.AddModelError(string.Empty, "Bu hesap bir hasta sahibine ait, veterinere baðlanamaz.");
            return null;
        }
        return kullanici;
    }

    // Veterinerin baðlý hesabýný deðiþtirir ve Veteriner rolünü buna göre verir/alýr.
    private async Task HesabiBaglaAsync(Veteriner veteriner, IdentityUser? yeniHesap)
    {
        var eskiId = veteriner.IdentityUserId;
        var yeniId = yeniHesap?.Id;
        if (eskiId == yeniId) return;

        if (eskiId != null)
        {
            var eskiHesap = await _userManager.FindByIdAsync(eskiId);
            if (eskiHesap != null && await _userManager.IsInRoleAsync(eskiHesap, "Veteriner"))
                await _userManager.RemoveFromRoleAsync(eskiHesap, "Veteriner");
        }

        if (yeniHesap != null && !await _userManager.IsInRoleAsync(yeniHesap, "Veteriner"))
            await _userManager.AddToRoleAsync(yeniHesap, "Veteriner");

        veteriner.IdentityUserId = yeniId;
    }
}