using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SimpleRouting.Models;

namespace SimpleRouting.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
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

    public IActionResult EvenOnly(int id) => Content($"Event ID: {id} is vaild and even.");

    public IActionResult OddOnly(int id) => Content($"Odd ID: {id} is vaild and odd.");

    public IActionResult AnyID(int id) => Content($"AnyID: {id} is vaild.");

    public IActionResult SpecialID() => Content($"Special route matched dynamically.");

    

}
