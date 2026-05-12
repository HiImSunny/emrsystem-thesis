using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Doctor,Receptionist")]
public class MedicalRecordsViewController : Controller
{
    [Route("medical-records")]
    public IActionResult Index()
    {
        return View("~/Views/MedicalRecords/Index.cshtml");
    }
}
