using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OurEventSystem.Models;

namespace OurEventSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        DateTime eventDate = new DateTime(2027, 5, 05, 05, 0, 0); // „À«·: 1 ÌÊ‰ÌÊ 2025 - 10 ’»«Õ«

        ViewBag.EventDate = eventDate.ToString("yyyy-MM-ddTHH:mm:ss"); //  ‰”Ìﬁ „‰«”» ··‹ JavaScript
      
        return View();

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
