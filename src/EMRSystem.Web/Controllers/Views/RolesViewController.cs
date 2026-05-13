using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class RolesViewController : Controller
{
    [Route("roles")]
    public IActionResult Index()
    {
        return View("~/Views/Roles/Index.cshtml");
    }
}
