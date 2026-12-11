using Microsoft.AspNetCore.Mvc;

namespace CarServices.Controllers;

public class ServicesController : Controller
{
    // GET /Services
    public IActionResult Index() => View();
}
