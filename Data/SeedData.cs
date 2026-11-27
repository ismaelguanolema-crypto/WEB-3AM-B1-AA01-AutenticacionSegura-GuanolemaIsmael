using AutoShield.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace AutoShield.Data;
public static class SeedData {
    public static async Task InitializeAsync(IServiceProvider services) {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        foreach (var role in new[] {"Cliente", "Administrador"})
            if (!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole(role)));
        var admins = await users.GetUsersInRoleAsync("Administrador");
        if (admins.Any(u => u.IsEnabled)) return;
        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configura SeedAdmin:Email y SeedAdmin:Password mediante User Secrets.");
        // No convertir una cuenta pública existente en administrador.
        if (await users.FindByEmailAsync(email) != null) throw new InvalidOperationException("Usa un correo nuevo para el administrador inicial.");
        await using var tx = await db.Database.BeginTransactionAsync();
        var admin = new AppUser { UserName=email, Email=email, FullName="Administrador AutoShield" };
        Check(await users.CreateAsync(admin,password));
        Check(await users.AddToRoleAsync(admin,"Administrador"));
        await tx.CommitAsync();
    }
    private static void Check(IdentityResult result) {
        if (!result.Succeeded) throw new InvalidOperationException("No se pudo inicializar Identity: " + string.Join(", ",result.Errors.Select(e=>e.Code)));
    }
}
