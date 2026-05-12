using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class DepartmentsViewController : Controller
{
    [Route("departments")]
    public IActionResult Index()
    {
        return View("~/Views/Departments/Index.cshtml");
    }
}
