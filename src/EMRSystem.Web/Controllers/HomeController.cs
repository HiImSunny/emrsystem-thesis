using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Web.Models;
using System.Security.Claims;

namespace EMRSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var normalizedRole = role?.Trim().ToLowerInvariant();

            return normalizedRole switch
            {
                "receptionist" => Redirect("/appointments"),
                "doctor" => Redirect("/dashboard"),
                "admin" => Redirect("/dashboard"),
                _ => Redirect("/dashboard")
            };
        }
        return Redirect("/login");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
