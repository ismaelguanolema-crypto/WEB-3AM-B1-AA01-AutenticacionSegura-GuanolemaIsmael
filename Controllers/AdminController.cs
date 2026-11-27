using AutoShield.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Claims;
namespace AutoShield.Controllers;
[Authorize(Roles="Administrador"), ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public class AdminController(AdminService admin) : Controller {
    [HttpGet] public async Task<IActionResult> Index() => View(await admin.ListAsync());
    [HttpPost] public async Task<IActionResult> Update([BindRequired] string id,[BindRequired] string role,[BindRequired] bool enabled) {
        if (!ModelState.IsValid) return BadRequest();
        var result=await admin.UpdateAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!,id,role,enabled);
        TempData[result is null ? "Message" : "Error"]=result ?? "Usuario actualizado. Sus sesiones anteriores se revocaron.";
        return RedirectToAction(nameof(Index));
    }
}
