using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner")]
public class AsiKayitlariController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsiKayitlariController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AsiKayitlari?hayvanId=5
    public async Task<IActionResult> Index(int? hayvanId)
    {
        var sorgu = _context.AsiKayitlari
            .Include(a => a.Hayvan).ThenInclude(h => h!.HastaSahibi)
            .AsQueryable();

        if (hayvanId != null)
            sorgu = sorgu.Where(a => a.HayvanId == hayvanId);

        ViewBag.HayvanId = hayvanId;
        return View(await sorgu.OrderByDescending(a => a.YapildigiTarih).ToListAsync());
    }

    // GET: AsiKayitlari/Create?hayvanId=5
    public async Task<IActionResult> Create(int? hayvanId)
    {
        await HayvanListesiHazirlaAsync(hayvanId);
        return View(new AsiKaydi { HayvanId = hayvanId ?? 0, YapildigiTarih = DateTime.Today });
    }

    // POST: AsiKayitlari/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AsiAdi,YapildigiTarih,SonrakiDozTarihi,HayvanId")] AsiKaydi asiKaydi)
    {
        await KurallariKontrolEtAsync(asiKaydi);

        if (ModelState.IsValid)
        {
            _context.AsiKayitlari.Add(asiKaydi);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Aşı kaydı eklendi.";
            return RedirectToAction(nameof(Index), new { hayvanId = asiKaydi.HayvanId });
        }
        await HayvanListesiHazirlaAsync(asiKaydi.HayvanId);
        return View(asiKaydi);
    }

    // GET: AsiKayitlari/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var asiKaydi = await _context.AsiKayitlari.FindAsync(id);
        if (asiKaydi == null) return NotFound();

        await HayvanListesiHazirlaAsync(asiKaydi.HayvanId);
        return View(asiKaydi);
    }

    // POST: AsiKayitlari/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AsiAdi,YapildigiTarih,SonrakiDozTarihi,HayvanId")] AsiKaydi asiKaydi)
    {
        if (id != asiKaydi.Id) return NotFound();

        var mevcut = await _context.AsiKayitlari.FindAsync(id);
        if (mevcut == null) return NotFound();

        await KurallariKontrolEtAsync(asiKaydi);

        if (ModelState.IsValid)
        {
            mevcut.AsiAdi = asiKaydi.AsiAdi;
            mevcut.YapildigiTarih = asiKaydi.YapildigiTarih;
            mevcut.SonrakiDozTarihi = asiKaydi.SonrakiDozTarihi;
            mevcut.HayvanId = asiKaydi.HayvanId;
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index), new { hayvanId = mevcut.HayvanId });
        }
        await HayvanListesiHazirlaAsync(asiKaydi.HayvanId);
        return View(asiKaydi);
    }

    // GET: AsiKayitlari/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var asiKaydi = await _context.AsiKayitlari
            .Include(a => a.Hayvan)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (asiKaydi == null) return NotFound();

        return View(asiKaydi);
    }

    // POST: AsiKayitlari/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var asiKaydi = await _context.AsiKayitlari.FindAsync(id);
        if (asiKaydi != null)
        {
            _context.AsiKayitlari.Remove(asiKaydi);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Aşı kaydı silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task KurallariKontrolEtAsync(AsiKaydi asiKaydi)
    {
        if (!await _context.Hayvanlar.AnyAsync(h => h.Id == asiKaydi.HayvanId))
            ModelState.AddModelError(nameof(asiKaydi.HayvanId), "Geçerli bir evcil hayvan seçiniz.");

        if (asiKaydi.YapildigiTarih.Date > DateTime.Today)
            ModelState.AddModelError(nameof(asiKaydi.YapildigiTarih), "Yapıldığı tarih ileri bir tarih olamaz.");

        if (asiKaydi.SonrakiDozTarihi != null && asiKaydi.SonrakiDozTarihi <= asiKaydi.YapildigiTarih)
            ModelState.AddModelError(nameof(asiKaydi.SonrakiDozTarihi), "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır.");
    }

    private async Task HayvanListesiHazirlaAsync(int? seciliId = null)
    {
        var hayvanlar = await _context.Hayvanlar
            .Include(h => h.HastaSahibi)
            .OrderBy(h => h.Ad)
            .Select(h => new { h.Id, Etiket = h.Ad + " (" + h.HastaSahibi!.AdSoyad + ")" })
            .ToListAsync();
        ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Etiket", seciliId);
    }
}
