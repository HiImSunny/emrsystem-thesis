using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize]
public class DoctorsViewController : Controller
{
    [Route("doctors")]
    public IActionResult Index()
    {
        return View("~/Views/Doctors/Index.cshtml");
    }
}
