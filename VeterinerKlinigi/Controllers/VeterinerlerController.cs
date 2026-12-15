using Microsoft.AspNetCore.Authorization; 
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

    public VeterinerlerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Veterinerler
    public async Task<IActionResult> Index()
    {
        return View(await _context.Veterinerler.Include(v => v.Hizmetler).ToListAsync());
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
        return View(veteriner);
    }

    // POST: Veterinerler/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AdSoyad,UzmanlikAlani,Telefon")] Veteriner veteriner, int[] secilenHizmetler)
    {
        if (id != veteriner.Id) return NotFound();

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

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Hizmetler = new MultiSelectList(_context.Hizmetler, "Id", "Ad", secilenHizmetler);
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
            _context.Veterinerler.Remove(veteriner);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}