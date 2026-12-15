using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Data;

public static class SeedData
{
    public static async Task BaslangicVerileriniEkle(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        string[] adminler = { "B261210374@sakarya.edu.tr", "B261210801@sakarya.edu.tr" };
        foreach (var email in adminler)
        {
            var kullanici = await userManager.FindByEmailAsync(email);
            if (kullanici == null)
            {
                kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var sonuc = await userManager.CreateAsync(kullanici, "sau");
                if (!sonuc.Succeeded)
                {
                    throw new Exception(string.Join(", ", sonuc.Errors.Select(e => e.Description)));
                }
            }
            if (!await userManager.IsInRoleAsync(kullanici, "Admin"))
            {
                await userManager.AddToRoleAsync(kullanici, "Admin");
            }
        }
    }
}
