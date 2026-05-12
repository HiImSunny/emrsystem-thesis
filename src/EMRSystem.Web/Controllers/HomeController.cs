using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Web.Models;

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
        // Redirect to dashboard if authenticated, otherwise to login
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect("/dashboard");
        }
        return Redirect("/login");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
