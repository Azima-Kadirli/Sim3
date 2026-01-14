using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sim3.Controllers;
[Authorize]

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
