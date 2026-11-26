using Microsoft.AspNetCore.Mvc;

namespace Shopping.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();
}
