using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMRSystem.Web.Controllers.Views;

[Authorize(Roles = "Admin")]
public class MedicinesViewController : Controller
{
    [Route("medicines")]
    public IActionResult Index()
    {
        return View("~/Views/Medicines/Index.cshtml");
    }
}
