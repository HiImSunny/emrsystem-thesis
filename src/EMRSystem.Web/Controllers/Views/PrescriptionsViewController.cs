using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Doctor,Receptionist")]
public class PrescriptionsViewController : Controller
{
    [Route("prescriptions")]
    public IActionResult Index()
    {
        return View("~/Views/Prescriptions/Index.cshtml");
    }
}
