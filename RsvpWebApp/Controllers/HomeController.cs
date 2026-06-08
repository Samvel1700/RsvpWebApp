using Microsoft.AspNetCore.Mvc;
using RsvpWebApp.Models;
using System.Diagnostics;

namespace RsvpWebApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        int hour = DateTime.Now.Hour;
        ViewBag.Greeting = hour < 12 ? "Good Morning" : "Good Afternoon";
        ViewData["Greeting2"] = hour;
        return View();
    }

    [HttpGet]
    public IActionResult RsvpForm()
    {
        return View();
    }

    [HttpPost]
    public IActionResult RsvpForm(GuestResponse guestResponse)
    {
        //TODO: store response from DB
        Repository.AddResponse(guestResponse);
        return View("Thanks", guestResponse);
    }

    [HttpGet]
    public IActionResult ListResponses()
    {
        return View(Repository.Responses.Where(r => r.WillAttend == true));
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