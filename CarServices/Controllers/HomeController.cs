using Microsoft.AspNetCore.Mvc;

namespace CarServices.Controllers;

public class HomeController : Controller
{
    // GET /  →  الصفحة الرئيسية
    public IActionResult Index() => View();

    // صفحة الخطأ
    public IActionResult Error() => View();
}
