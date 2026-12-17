using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class KullaniciVeriServisi
{
    private readonly ApplicationDbContext _context;

    public KullaniciVeriServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Hizmet>> HizmetleriGetirAsync()
    {
        return await _context.Hizmetler
            .Include(h => h.Veterinerler)
            .OrderBy(h => h.Ad)
            .ToListAsync();
    }

    public async Task<List<Hayvan>> HayvanlariGetirAsync(string? kullaniciId, bool adminMi)
    {
        var sorgu = _context.Hayvanlar.Include(h => h.HastaSahibi).AsQueryable();
        if (!adminMi)
            sorgu = sorgu.Where(h => h.HastaSahibi!.IdentityUserId == kullaniciId);
        return await sorgu.OrderBy(h => h.Ad).ToListAsync();
    }

    public async Task<List<Randevu>> RandevulariGetirAsync(string? kullaniciId, bool adminMi, bool veterinerMi)
    {
        var sorgu = _context.Randevular
            .Include(r => r.Hayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (adminMi)
        {
            // Admin tüm randevuları görür
        }
        else if (veterinerMi)
        {
            sorgu = sorgu.Where(r => r.Veteriner!.IdentityUserId == kullaniciId);
        }
        else
        {
            sorgu = sorgu.Where(r => r.Hayvan!.HastaSahibi!.IdentityUserId == kullaniciId);
        }

        return await sorgu.OrderByDescending(r => r.RandevuTarihi).ToListAsync();
    }

    public async Task<List<Hayvan>> AsiTakvimiGetirAsync(string? kullaniciId, bool adminMi, string hayvanAdi)
    {
        var sorgu = _context.Hayvanlar
            .Include(h => h.AsiKayitlari)
            .AsQueryable();
        if (!adminMi)
            sorgu = sorgu.Where(h => h.HastaSahibi!.IdentityUserId == kullaniciId);

        var hayvanlar = await sorgu.ToListAsync();
        return hayvanlar
            .Where(h => string.Equals(h.Ad, hayvanAdi.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .ToList();
    }
}
