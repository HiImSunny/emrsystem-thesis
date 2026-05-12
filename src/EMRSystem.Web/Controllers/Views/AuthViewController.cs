using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

public class AuthViewController : Controller
{
    [Route("login")]
    public IActionResult Login()
    {
        return View("~/Views/Auth/Login.cshtml");
    }

    [Route("access-denied")]
    public IActionResult AccessDenied()
    {
        return View("~/Views/Auth/AccessDenied.cshtml");
    }

    [Route("maintenance")]
    public IActionResult Maintenance()
    {
        return View("~/Views/Auth/Maintenance.cshtml");
    }
}
