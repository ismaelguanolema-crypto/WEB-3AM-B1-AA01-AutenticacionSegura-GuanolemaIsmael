using AutoShield.Data;
using AutoShield.Models;
using Microsoft.EntityFrameworkCore;
namespace AutoShield.Services;
public class AuditService(AppDbContext db) {
    public async Task RecordAsync(string id, string action) {
        db.SecurityEvents.Add(new SecurityEvent {UserId=id, Action=action});
        await db.SaveChangesAsync();
    }
    public Task<List<SecurityEvent>> OwnAsync(string id) => db.SecurityEvents.AsNoTracking().Where(e=>e.UserId==id).OrderByDescending(e=>e.OccurredUtc).Take(15).ToListAsync();
    public Task<List<SecurityEvent>> RecentAsync() => db.SecurityEvents.AsNoTracking().OrderByDescending(e=>e.OccurredUtc).Take(20).ToListAsync();
}
