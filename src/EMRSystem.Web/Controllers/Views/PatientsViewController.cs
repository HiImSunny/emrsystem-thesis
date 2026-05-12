using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize]
public class PatientsViewController : Controller
{
    [Route("patients")]
    public IActionResult Index()
    {
        return View("~/Views/Patients/Index.cshtml");
    }
}
