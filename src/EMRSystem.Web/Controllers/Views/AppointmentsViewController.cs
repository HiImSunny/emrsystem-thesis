using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Doctor,Receptionist,Admin")]
public class AppointmentsViewController : Controller
{
    [Route("appointments")]
    public IActionResult Index()
    {
        return View("~/Views/Appointments/Index.cshtml");
    }
}
