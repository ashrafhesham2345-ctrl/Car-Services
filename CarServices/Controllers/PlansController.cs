using Microsoft.AspNetCore.Mvc;

namespace CarServices.Controllers;

public class PlansController : Controller
{
    // GET /Plans
    public IActionResult Index() => View();
}
