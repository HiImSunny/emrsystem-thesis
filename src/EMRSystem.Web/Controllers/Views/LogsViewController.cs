using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class LogsViewController : Controller
{
    [Route("logs")]
    public IActionResult Index()
    {
        return View("~/Views/Logs/Index.cshtml");
    }
}
