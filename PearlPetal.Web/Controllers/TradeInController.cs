using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

public class TradeInController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Trade In";
        return View();
    }
}
