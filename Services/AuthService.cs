using AutoShield.Models;
using AutoShield.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Security.Claims;
namespace AutoShield.Services;
public class AuthService(UserManager<AppUser> users, SignInManager<AppUser> signIn, AppDbContext db, AuditService audit, IEmailService mail, IConfiguration config, ILogger<AuthService> logger) {
    public async Task<IdentityResult> RegisterAsync(RegisterForm form) {
        var user = new AppUser {FullName=form.FullName.Trim(), Email=form.Email.Trim(), UserName=form.Email.Trim()};
        if (user.FullName.Length < 3) return Fail("Nombre inválido.");
        await using var tx = await db.Database.BeginTransactionAsync();
        var result = await users.CreateAsync(user,form.Password);
        if (!result.Succeeded) return result;
        result = await users.AddToRoleAsync(user,"Cliente");
        if (!result.Succeeded) return result;
        await audit.RecordAsync(user.Id,"Cuenta registrada");
        await tx.CommitAsync();
        return result;
    }
    public async Task<bool> LoginAsync(LoginForm form) {
        var user = await users.FindByEmailAsync(form.Email.Trim());
        if (user is null || !user.IsEnabled) return false;
        var result = await signIn.PasswordSignInAsync(user,form.Password,form.RememberMe,lockoutOnFailure:true);
        await audit.RecordAsync(user.Id,result.Succeeded ? "Inicio de sesión" : result.IsLockedOut ? "Bloqueo temporal" : "Intento fallido");
        return result.Succeeded;
    }
    public async Task LogoutAsync(ClaimsPrincipal principal) {
        var user = await users.GetUserAsync(principal);
        try {
            if (user != null) {
                var result = await users.UpdateSecurityStampAsync(user);
                if (result.Succeeded) await audit.RecordAsync(user.Id,"Cierre de sesión (todas las sesiones)");
                else logger.LogWarning("No se pudo revocar el sello durante el cierre de sesión.");
            }
        } finally { await signIn.SignOutAsync(); }
    }
    public async Task RecoverAsync(string email) {
        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null || !user.IsEnabled) return;
        var token = await users.GeneratePasswordResetTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var origin = config["App:PublicOrigin"] ?? "";
        if (!Uri.TryCreate(origin,UriKind.Absolute,out var uri) || uri.Scheme != "https") throw new InvalidOperationException("Configura un origen HTTPS válido.");
        var link = QueryHelpers.AddQueryString(origin.TrimEnd('/') + "/Account/Reset", new Dictionary<string,string?> { ["userId"]=user.Id, ["token"]=encoded });
        try {
            await mail.SendAsync(user.Email!,"AutoShield | Recuperación de acceso",$"Solicitaste una nueva contraseña. Abre este enlace en los próximos 30 minutos:\n{link}\nSi no lo solicitaste, ignora este mensaje.");
            await audit.RecordAsync(user.Id,"Correo de recuperación enviado");
        } catch (Exception ex) { logger.LogWarning("No se pudo enviar el correo de recuperación ({Type}). Revisa SMTP.",ex.GetType().Name); }
    }
    public async Task<IdentityResult> ResetAsync(ResetForm form) {
        var user = await users.FindByIdAsync(form.UserId);
        if (user is null || !user.IsEnabled) return Fail("Enlace inválido o vencido.");
        string token;
        try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(form.Token)); }
        catch (Exception ex) when (ex is FormatException or ArgumentException) {return Fail("Enlace inválido o vencido.");}
        var result = await users.ResetPasswordAsync(user,token,form.Password);
        if (result.Succeeded) {
            await users.ResetAccessFailedCountAsync(user);
            await users.SetLockoutEndDateAsync(user,null);
            await audit.RecordAsync(user.Id,"Contraseña restablecida");
        }
        return result;
    }
    public async Task<IdentityResult> ChangeAsync(ClaimsPrincipal principal, ChangeForm form) {
        var user = await users.GetUserAsync(principal);
        if (user is null) return Fail("Sesión inválida.");
        var result = await users.ChangePasswordAsync(user,form.CurrentPassword,form.Password);
        if (result.Succeeded) {
            await audit.RecordAsync(user.Id,"Contraseña modificada");
            await signIn.SignOutAsync();
        }
        return result;
    }
    public async Task<PersonalPanel?> ProfileAsync(ClaimsPrincipal principal) {
        var user = await users.GetUserAsync(principal);
        return user is null ? null : new PersonalPanel(user,await audit.OwnAsync(user.Id));
    }
    private static IdentityResult Fail(string message) => IdentityResult.Failed(new IdentityError {Description=message});
}
