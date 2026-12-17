using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class RandevuServisi
{
    private readonly ApplicationDbContext _context;
    private static readonly string[] PasifDurumlar = { "Reddedildi", "İptal" };
    private const int AdimDakika = 15;

    public RandevuServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DateTime>> UygunSaatleriGetirAsync(int veterinerId, int hizmetId, DateTime tarih)
    {
        var sonuc = new List<DateTime>();

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return sonuc;

        bool hizmetiVeriyor = await _context.Veterinerler
            .AnyAsync(v => v.Id == veterinerId && v.Hizmetler!.Any(h => h.Id == hizmetId));
        if (!hizmetiVeriyor) return sonuc;

        var gun = tarih.Date;
        var sure = TimeSpan.FromMinutes(hizmet.SureDakika);

        var musaitlikler = await _context.VeterinerMusaitlikleri
            .Where(m => m.VeterinerId == veterinerId && m.Gun == gun.DayOfWeek)
            .ToListAsync();

        var doluAraliklar = await DoluAraliklariGetirAsync(veterinerId, gun);

        foreach (var musaitlik in musaitlikler.OrderBy(m => m.BaslangicSaati))
        {
            var baslangic = gun + musaitlik.BaslangicSaati;
            var mesaiBitis = gun + musaitlik.BitisSaati;

            while (baslangic + sure <= mesaiBitis)
            {
                var bitis = baslangic + sure;
                bool cakisiyor = doluAraliklar.Any(d => baslangic < d.Bitis && d.Baslangic < bitis);

                if (baslangic > DateTime.Now && !cakisiyor)
                {
                    sonuc.Add(baslangic);
                }
                baslangic = baslangic.AddMinutes(AdimDakika);
            }
        }
        return sonuc;
    }

    public async Task<string?> RandevuOlusturAsync(Randevu randevu, string? kullaniciId, bool adminMi)
    {
        var hayvan = await _context.Hayvanlar
            .Include(h => h.HastaSahibi)
            .FirstOrDefaultAsync(h => h.Id == randevu.HayvanId);
        if (hayvan == null)
            return "Evcil hayvan bulunamadı.";

        if (!adminMi && hayvan.HastaSahibi?.IdentityUserId != kullaniciId)
            return "Sadece kendi evcil hayvanınız için randevu alabilirsiniz.";

        var uygunSaatler = await UygunSaatleriGetirAsync(randevu.VeterinerId, randevu.HizmetId, randevu.RandevuTarihi);
        if (!uygunSaatler.Contains(randevu.RandevuTarihi))
            return "Seçilen saat uygun değil. Lütfen uygun saatlerden birini seçiniz.";

        randevu.Durum = "Bekliyor";
        randevu.MuayeneNotu = null;
        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();
        return null;
    }
    public async Task<string?> DurumDegistirAsync(int randevuId, string yeniDurum, string? kullaniciId, bool adminMi)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .Include(r => r.Hayvan).ThenInclude(h => h!.HastaSahibi)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        if (randevu == null) return "Randevu bulunamadı.";

        bool kendiVeterineri = kullaniciId != null && randevu.Veteriner?.IdentityUserId == kullaniciId;
        bool hayvaninSahibi = kullaniciId != null && randevu.Hayvan?.HastaSahibi?.IdentityUserId == kullaniciId;

        switch (yeniDurum)
        {
            case "Onaylandı":
            case "Reddedildi":
                if (!adminMi && !kendiVeterineri)
                    return "Bu randevu için yetkiniz yok.";
                if (randevu.Durum != "Bekliyor")
                    return "Sadece bekleyen randevular onaylanabilir veya reddedilebilir.";
                break;

            case "İptal":
                if (!adminMi && !hayvaninSahibi)
                    return "Bu randevu için yetkiniz yok.";
                if (randevu.Durum != "Bekliyor" && randevu.Durum != "Onaylandı")
                    return "Bu randevu iptal edilemez.";
                if (randevu.RandevuTarihi <= DateTime.Now)
                    return "Geçmiş randevular iptal edilemez.";
                break;

            default:
                return "Geçersiz durum.";
        }

        randevu.Durum = yeniDurum;
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> MuayeneNotuKaydetAsync(int randevuId, string? not, string? kullaniciId, bool adminMi)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == randevuId);
        if (randevu == null) return "Randevu bulunamadı.";

        bool kendiVeterineri = kullaniciId != null && randevu.Veteriner?.IdentityUserId == kullaniciId;
        if (!adminMi && !kendiVeterineri)
            return "Bu randevu için yetkiniz yok.";
        if (randevu.Durum != "Onaylandı" && randevu.Durum != "Tamamlandı")
            return "Muayene notu sadece onaylanmış randevulara girilebilir.";
        if (string.IsNullOrWhiteSpace(not))
            return "Muayene notu boş olamaz.";

        randevu.MuayeneNotu = not.Trim();
        randevu.Durum = "Tamamlandı";
        await _context.SaveChangesAsync();
        return null;
    }
    private async Task<List<(DateTime Baslangic, DateTime Bitis)>> DoluAraliklariGetirAsync(int veterinerId, DateTime gun)
    {
        var ertesiGun = gun.AddDays(1);
        var randevular = await _context.Randevular
            .Include(r => r.Hizmet)
            .Where(r => r.VeterinerId == veterinerId
                     && r.RandevuTarihi >= gun
                     && r.RandevuTarihi < ertesiGun
                     && !PasifDurumlar.Contains(r.Durum))
            .ToListAsync();

        return randevular
            .Select(r => (r.RandevuTarihi, r.RandevuTarihi.AddMinutes(r.Hizmet!.SureDakika)))
            .ToList();
    }
}