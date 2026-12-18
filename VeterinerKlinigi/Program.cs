using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;
using Microsoft.AspNetCore.Authentication;
using VeterinerKlinigi.Mcp;


var builder = WebApplication.CreateBuilder(args);
var kultur = new CultureInfo("tr-TR");
kultur.NumberFormat.NumberDecimalSeparator = ".";
kultur.NumberFormat.NumberGroupSeparator = ",";
CultureInfo.DefaultThreadCurrentCulture = kultur;
CultureInfo.DefaultThreadCurrentUICulture = kultur;


// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<TurkceIdentityHatalari>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<RandevuServisi>();
builder.Services.AddScoped<KullaniciVeriServisi>();

// MCP sunucusu
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtariHandler>(McpAnahtariHandler.SemaAdi, null);
builder.Services.AddAuthorization(o =>
    o.AddPolicy("Mcp", p => p.AddAuthenticationSchemes(McpAnahtariHandler.SemaAdi).RequireAuthenticatedUser()));
builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithTools<KlinikMcpAraclari>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await SeedData.BaslangicVerileriniEkle(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapMcp("/mcp").RequireAuthorization("Mcp");
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
