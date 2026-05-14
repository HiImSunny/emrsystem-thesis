using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class SymptomsViewController : Controller
{
    [Route("symptoms")]
    public IActionResult Index()
    {
        return View("~/Views/Symptoms/Index.cshtml");
    }
}
