using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class UsersViewController : Controller
{
    [Route("users")]
    public IActionResult Index()
    {
        return View("~/Views/Users/Index.cshtml");
    }
}
