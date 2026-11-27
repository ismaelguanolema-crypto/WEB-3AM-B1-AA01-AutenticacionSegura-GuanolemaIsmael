using AutoShield.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace AutoShield.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options) {
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);
        builder.Entity<IdentityUserLogin<string>>().Property(x=>x.LoginProvider).HasMaxLength(128);
        builder.Entity<IdentityUserLogin<string>>().Property(x=>x.ProviderKey).HasMaxLength(128);
        builder.Entity<IdentityUserToken<string>>().Property(x=>x.LoginProvider).HasMaxLength(128);
        builder.Entity<IdentityUserToken<string>>().Property(x=>x.Name).HasMaxLength(128);
        builder.Entity<AppUser>().HasIndex(u => u.NormalizedEmail).IsUnique();
        builder.Entity<SecurityEvent>().HasIndex(e => new {e.UserId, e.OccurredUtc});
    }
}
