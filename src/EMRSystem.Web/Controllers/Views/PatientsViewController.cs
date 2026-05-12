using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin,Doctor,Receptionist")]
public class PatientsViewController : Controller
{
    [Route("patients")]
    public IActionResult Index()
    {
        return View("~/Views/Patients/Index.cshtml");
    }

    [Route("patients/{id:int}")]
    public IActionResult Detail(int id)
    {
        ViewData["PatientId"] = id;
        return View("~/Views/Patients/Detail.cshtml");
    }
}
