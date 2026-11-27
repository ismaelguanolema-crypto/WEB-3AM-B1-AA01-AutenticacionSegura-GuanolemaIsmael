using AutoShield.Data;
using AutoShield.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
namespace AutoShield.Services;
public class AdminService(UserManager<AppUser> users, AppDbContext db, AuditService audit) {
    public async Task<AdminDashboard> ListAsync() {
        var rows = new List<UserRow>();
        foreach (var u in await users.Users.OrderBy(u=>u.FullName).ToListAsync()) {
            var roles = await users.GetRolesAsync(u);
            rows.Add(new UserRow(u.Id,u.FullName,u.Email ?? "",roles.Contains("Administrador")?"Administrador":"Cliente",u.IsEnabled,await users.IsLockedOutAsync(u)));
        }
        return new AdminDashboard(rows,await audit.RecentAsync());
    }
    public async Task<string?> UpdateAsync(string actorId,string id,string role,bool enabled) {
        if (role != "Administrador" && role != "Cliente") return "Rol no permitido.";
        if (actorId == id) return "No puedes cambiar tu propio rol o estado desde este panel.";
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var actor = await users.FindByIdAsync(actorId);
        if (actor is null || !actor.IsEnabled || !await users.IsInRoleAsync(actor,"Administrador")) return "Acceso denegado.";
        var user = await users.FindByIdAsync(id);
        if (user is null) return "Usuario no encontrado.";
        var oldRoles = await users.GetRolesAsync(user);
        if (oldRoles.Contains("Administrador") && user.IsEnabled && (role != "Administrador" || !enabled)) {
            var admins = await users.GetUsersInRoleAsync("Administrador");
            if (admins.Count(a=>a.IsEnabled) <= 1) return "Debe permanecer al menos un administrador activo.";
        }
        var remove = oldRoles.Where(r=>r!=role).ToArray();
        if (remove.Length>0 && !(await users.RemoveFromRolesAsync(user,remove)).Succeeded) return "No se pudo actualizar el rol.";
        if (!oldRoles.Contains(role) && !(await users.AddToRoleAsync(user,role)).Succeeded) return "No se pudo asignar el rol.";
        user.IsEnabled=enabled;
        if (!(await users.UpdateAsync(user)).Succeeded) return "No se pudo actualizar la cuenta.";
        if (!(await users.UpdateSecurityStampAsync(user)).Succeeded) return "No se pudo revocar la sesión.";
        await audit.RecordAsync(user.Id,"Rol o estado actualizado por administración");
        await tx.CommitAsync();
        return null;
    }
}
