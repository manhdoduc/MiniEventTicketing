using Microsoft.AspNetCore.Mvc;

namespace MiniEventTicketing.Controllers;

public class HomeController : Controller
{
    // GET: /
    public IActionResult Index()
    {
        return View();
    }
}
