using AutoShield.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoShield.Controllers;
[Authorize, ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
public class PanelController(AuthService auth) : Controller {
    public async Task<IActionResult> Index() {
        var profile=await auth.ProfileAsync(User);
        return profile is null ? Challenge() : View(profile);
    }
}
