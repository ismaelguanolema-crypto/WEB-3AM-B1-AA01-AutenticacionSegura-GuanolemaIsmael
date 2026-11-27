using AutoShield.Models;
using AutoShield.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace AutoShield.Controllers;
[ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public class AccountController(AuthService auth) : Controller {
    [HttpGet, AllowAnonymous] public IActionResult Login() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index","Panel") : View(new LoginForm());
    [HttpPost, AllowAnonymous] public async Task<IActionResult> Login(LoginForm form) {
        if (!ModelState.IsValid) return View(form);
        if (!await auth.LoginAsync(form)) { ModelState.AddModelError("","No se pudo iniciar sesión. Verifica tus datos o inténtalo más tarde."); return View(form); }
        return RedirectToAction("Index","Panel");
    }
    [HttpGet, AllowAnonymous] public IActionResult Register() => View(new RegisterForm());
    [HttpPost, AllowAnonymous] public async Task<IActionResult> Register(RegisterForm form) {
        if (!ModelState.IsValid) return View(form);
        var result = await auth.RegisterAsync(form);
        if (!result.Succeeded) { AddErrors(result); return View(form); }
        TempData["Message"]="Cuenta creada. Inicia sesión.";
        return RedirectToAction(nameof(Login));
    }
    [HttpPost, Authorize] public async Task<IActionResult> Logout() { await auth.LogoutAsync(User); return RedirectToAction(nameof(Login)); }
    [HttpGet, AllowAnonymous] public IActionResult Forgot() => View(new ForgotForm());
    [HttpPost, AllowAnonymous, EnableRateLimiting("recovery")] public async Task<IActionResult> Forgot(ForgotForm form) {
        if (!ModelState.IsValid) return View(form);
        await auth.RecoverAsync(form.Email);
        return View("Notice", "Si la cuenta está habilitada y registrada, se enviará un enlace de recuperación. Revisa también correo no deseado.");
    }
    [HttpGet, AllowAnonymous] public IActionResult Reset(string? userId,string? token) {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token)) return View("Notice","Enlace inválido o vencido.");
        return View(new ResetForm {UserId=userId,Token=token});
    }
    [HttpPost, AllowAnonymous] public async Task<IActionResult> Reset(ResetForm form) {
        if (!ModelState.IsValid) return View(form);
        var result=await auth.ResetAsync(form);
        if (!result.Succeeded) { AddErrors(result); return View(form); }
        TempData["Message"]="Contraseña restablecida. Inicia sesión con la nueva contraseña.";
        return RedirectToAction(nameof(Login));
    }
    [HttpGet, Authorize] public IActionResult Change() => View(new ChangeForm());
    [HttpPost, Authorize] public async Task<IActionResult> Change(ChangeForm form) {
        if (!ModelState.IsValid) return View(form);
        var result=await auth.ChangeAsync(User,form);
        if (!result.Succeeded) { AddErrors(result); return View(form); }
        TempData["Message"]="Contraseña actualizada. Inicia sesión nuevamente.";
        return RedirectToAction(nameof(Login));
    }
    [HttpGet, AllowAnonymous] public IActionResult Denied() { Response.StatusCode=403; return View("Notice","Acceso denegado. No tienes permisos para esta sección."); }
    [AllowAnonymous] public IActionResult Error() => View("Notice","Ocurrió un error. Inténtalo nuevamente o consulta al administrador.");
    private void AddErrors(IdentityResult result) {
        foreach (var error in result.Errors) ModelState.AddModelError("",error.Code switch {
            "DuplicateEmail" or "DuplicateUserName" => "El correo ya está registrado.",
            "InvalidToken" => "Enlace inválido, vencido o utilizado.",
            "PasswordMismatch" => "La contraseña actual es incorrecta.",
            "PasswordTooShort" or "PasswordRequiresDigit" or "PasswordRequiresLower" or "PasswordRequiresUpper" or "PasswordRequiresNonAlphanumeric" => "Usa al menos 10 caracteres, mayúscula, minúscula, número y símbolo.",
            _ => "No se pudo completar la operación. Revisa los datos e inténtalo nuevamente."
        });
    }
}
