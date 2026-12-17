using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Mcp;

public class McpAnahtariHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SemaAdi = "McpAnahtari";
    public const string Saglayici = "MCP";
    public const string TokenAdi = "Anahtar";

    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public McpAnahtariHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder,
        ApplicationDbContext context, UserManager<IdentityUser> userManager)
        : base(options, logger, encoder)
    {
        _context = context;
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var baslik = Request.Headers.Authorization.ToString();
        if (!baslik.StartsWith("Bearer "))
            return AuthenticateResult.NoResult();

        var anahtar = baslik.Substring("Bearer ".Length).Trim();

        var kayit = await _context.UserTokens.FirstOrDefaultAsync(t =>
            t.LoginProvider == Saglayici && t.Name == TokenAdi && t.Value == anahtar);
        if (kayit == null)
            return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");

        var kullanici = await _userManager.FindByIdAsync(kayit.UserId);
        if (kullanici == null)
            return AuthenticateResult.Fail("Kullanıcı bulunamadı.");

        var bilgiler = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.Id),
            new Claim(ClaimTypes.Name, kullanici.UserName ?? "")
        };
        foreach (var rol in await _userManager.GetRolesAsync(kullanici))
            bilgiler.Add(new Claim(ClaimTypes.Role, rol));

        var kimlik = new ClaimsIdentity(bilgiler, SemaAdi);
        var bilet = new AuthenticationTicket(new ClaimsPrincipal(kimlik), SemaAdi);
        return AuthenticateResult.Success(bilet);
    }
}
