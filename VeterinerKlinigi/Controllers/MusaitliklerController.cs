using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class MusaitliklerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public MusaitliklerController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // GET: Musaitlikler
    public async Task<IActionResult> Index()
    {
        var liste = await _context.VeterinerMusaitlikleri
            .Include(m => m.Veteriner)
            .ToListAsync();

        var sirali = liste
            .OrderBy(m => m.Veteriner!.AdSoyad)
            .ThenBy(m => ((int)m.Gun + 6) % 7)
            .ThenBy(m => m.BaslangicSaati);

        return View(sirali);
    }

    // GET: Musaitlikler/Create
    public IActionResult Create()
    {
        ListeleriHazirla();
        return View();
    }

    // POST: Musaitlikler/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,VeterinerId,Gun,BaslangicSaati,BitisSaati")] VeterinerMusaitlik musaitlik)
    {
        await KurallariKontrolEt(musaitlik);
        if (ModelState.IsValid)
        {
            _context.Add(musaitlik);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ListeleriHazirla(musaitlik);
        return View(musaitlik);
    }

    // GET: Musaitlikler/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var musaitlik = await _context.VeterinerMusaitlikleri.FindAsync(id);
        if (musaitlik == null) return NotFound();

        ListeleriHazirla(musaitlik);
        return View(musaitlik);
    }

    // POST: Musaitlikler/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,VeterinerId,Gun,BaslangicSaati,BitisSaati")] VeterinerMusaitlik musaitlik)
    {
        if (id != musaitlik.Id) return NotFound();

        await KurallariKontrolEt(musaitlik);

        if (ModelState.IsValid)
        {
            _context.Update(musaitlik);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ListeleriHazirla(musaitlik);
        return View(musaitlik);
    }

    // GET: Musaitlikler/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var musaitlik = await _context.VeterinerMusaitlikleri
            .Include(m => m.Veteriner)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (musaitlik == null) return NotFound();

        return View(musaitlik);
    }

    // POST: Musaitlikler/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var musaitlik = await _context.VeterinerMusaitlikleri.FindAsync(id);
        if (musaitlik != null)
        {
            _context.VeterinerMusaitlikleri.Remove(musaitlik);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task KurallariKontrolEt(VeterinerMusaitlik musaitlik)
    {
        var klinik = _configuration.GetSection("Klinik").Get<KlinikAyarlari>()!;

        if (klinik.KapaliGunler.Contains(musaitlik.Gun))
        {
            ModelState.AddModelError(nameof(musaitlik.Gun), "Klinik bu gün kapalıdır.");
        }

        if (musaitlik.BaslangicSaati < klinik.AcilisSaati || musaitlik.BitisSaati > klinik.KapanisSaati)
        {
            ModelState.AddModelError(string.Empty,
                "Müsaitlik saatleri kliniğin çalışma saatleri (" +
                klinik.AcilisSaati.ToString("hh\\:mm") + " - " + klinik.KapanisSaati.ToString("hh\\:mm") +
                ") içinde olmalıdır.");
        }

        if (!await _context.Veterinerler.AnyAsync(v => v.Id == musaitlik.VeterinerId))
        {
            ModelState.AddModelError(nameof(musaitlik.VeterinerId), "Geçerli bir veteriner seçiniz.");
        }

        if (musaitlik.BitisSaati <= musaitlik.BaslangicSaati)
        {
            ModelState.AddModelError(nameof(musaitlik.BitisSaati), "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            return;
        }

        var ayniGun = await _context.VeterinerMusaitlikleri
            .Where(m => m.VeterinerId == musaitlik.VeterinerId
                     && m.Gun == musaitlik.Gun
                     && m.Id != musaitlik.Id)
            .ToListAsync();

        bool cakisiyor = ayniGun.Any(m => musaitlik.BaslangicSaati < m.BitisSaati
                                       && m.BaslangicSaati < musaitlik.BitisSaati);
        if (cakisiyor)
        {
            ModelState.AddModelError(string.Empty, "Bu veterinerin o gün bu saatlerle çakışan bir müsaitlik kaydı zaten var.");
        }
    }

    private void ListeleriHazirla(VeterinerMusaitlik? musaitlik = null)
    {
        ViewBag.Veterinerler = new SelectList(_context.Veterinerler, "Id", "AdSoyad", musaitlik?.VeterinerId);

        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        var gunler = Enum.GetValues<DayOfWeek>()
            .OrderBy(g => ((int)g + 6) % 7)
            .Select(g => new { Deger = g, Ad = turkce.DateTimeFormat.GetDayName(g) });
        ViewBag.Gunler = new SelectList(gunler, "Deger", "Ad", musaitlik?.Gun);
    }
}