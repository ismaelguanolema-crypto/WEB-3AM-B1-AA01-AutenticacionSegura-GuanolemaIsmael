using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace AutoShield.Models;
public class AppUser : IdentityUser {
    [MaxLength(100)] public string FullName { get; set; } = "";
    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
public class SecurityEvent {
    public int Id { get; set; }
    [MaxLength(450)] public string UserId { get; set; } = "";
    [MaxLength(100)] public string Action { get; set; } = "";
    public DateTime OccurredUtc { get; set; } = DateTime.UtcNow;
}
