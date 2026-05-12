using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize]
public class DashboardViewController : Controller
{
    [Route("dashboard")]
    public IActionResult Index()
    {
        return View("~/Views/Dashboard/Index.cshtml");
    }
}
