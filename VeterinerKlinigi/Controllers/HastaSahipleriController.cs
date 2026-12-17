using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using System.Security.Cryptography;
using VeterinerKlinigi.Mcp;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class HastaSahipleriController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public HastaSahipleriController(ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: HastaSahipleri (sadece Admin)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var liste = await _context.HastaSahipleri
            .Include(h => h.Hayvanlar)
            .OrderBy(h => h.AdSoyad)
            .ToListAsync();
        return View(liste);
    }

    // GET: HastaSahipleri/Profil
    public async Task<IActionResult> Profil()
    {
        var profil = await KendiProfilimAsync();
        if (profil == null) return RedirectToAction(nameof(ProfilOlustur));
        return View(profil);
    }

    // GET: HastaSahipleri/ProfilOlustur
    public async Task<IActionResult> ProfilOlustur()
    {
        if (await KendiProfilimAsync() != null) return RedirectToAction(nameof(Profil));
        return View(new HastaSahibi());
    }

    // POST: HastaSahipleri/ProfilOlustur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProfilOlustur([Bind("AdSoyad,Telefon,Adres")] HastaSahibi hastaSahibi)
    {
        if (await KendiProfilimAsync() != null) return RedirectToAction(nameof(Profil));
        if (!ModelState.IsValid) return View(hastaSahibi);

        hastaSahibi.IdentityUserId = KullaniciId();
        hastaSahibi.Email = User.Identity?.Name;
        _context.HastaSahipleri.Add(hastaSahibi);
        await _context.SaveChangesAsync();

        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici != null && !await _userManager.IsInRoleAsync(kullanici, "Uye"))
        {
            await _userManager.AddToRoleAsync(kullanici, "Uye");
            await _signInManager.RefreshSignInAsync(kullanici);
        }

        TempData["Mesaj"] = "Profiliniz oluşturuldu. Artık evcil hayvanlarınızı ekleyebilirsiniz.";
        return RedirectToAction(nameof(Profil));
    }

    // GET: HastaSahipleri/ProfilDuzenle
    public async Task<IActionResult> ProfilDuzenle()
    {
        var profil = await KendiProfilimAsync();
        if (profil == null) return RedirectToAction(nameof(ProfilOlustur));
        return View(profil);
    }

    // POST: HastaSahipleri/ProfilDuzenle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProfilDuzenle([Bind("AdSoyad,Telefon,Adres")] HastaSahibi form)
    {
        var profil = await KendiProfilimAsync();
        if (profil == null) return RedirectToAction(nameof(ProfilOlustur));
        if (!ModelState.IsValid) return View(form);

        profil.AdSoyad = form.AdSoyad;
        profil.Telefon = form.Telefon;
        profil.Adres = form.Adres;
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = "Profiliniz güncellendi.";
        return RedirectToAction(nameof(Profil));
    }
    // GET: HastaSahipleri/McpAnahtari
    public async Task<IActionResult> McpAnahtari()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return NotFound();

        ViewBag.Anahtar = await _userManager.GetAuthenticationTokenAsync(
            kullanici, McpAnahtariHandler.Saglayici, McpAnahtariHandler.TokenAdi);
        return View();
    }

    // POST: HastaSahipleri/McpAnahtariOlustur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> McpAnahtariOlustur()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return NotFound();

        var anahtar = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await _userManager.SetAuthenticationTokenAsync(
            kullanici, McpAnahtariHandler.Saglayici, McpAnahtariHandler.TokenAdi, anahtar);

        TempData["Mesaj"] = "Yeni MCP anahtarı oluşturuldu. Eski anahtar artık çalışmaz.";
        return RedirectToAction(nameof(McpAnahtari));
    }

    private string? KullaniciId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private Task<HastaSahibi?> KendiProfilimAsync()
    {
        var kullaniciId = KullaniciId();
        return _context.HastaSahipleri.FirstOrDefaultAsync(h => h.IdentityUserId == kullaniciId);
    }
}
