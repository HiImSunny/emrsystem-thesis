using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class SystemViewController : Controller
{
    [Route("system")]
    public IActionResult Index()
    {
        return View("~/Views/System/Index.cshtml");
    }

    [Route("system/ai-settings")]
    public IActionResult AISettings()
    {
        return View("~/Views/System/AISettings.cshtml");
    }
}
