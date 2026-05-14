using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class Icd10CatalogViewController : Controller
{
    [Route("icd10-catalog")]
    public IActionResult Index()
    {
        return View("~/Views/Icd10Catalog/Index.cshtml");
    }
}
