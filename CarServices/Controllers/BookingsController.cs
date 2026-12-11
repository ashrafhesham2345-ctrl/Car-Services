using System.Security.Claims;
using CarServices.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarServices.Controllers;

// صفحة "My bookings": بتعرض حجوزات المستخدم من الداتابيز
public class BookingsController : Controller
{
    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Bookings
    public async Task<IActionResult> Index()
    {
        // لو مش مسجل دخول، الصفحة بتظهر رسالة "سجل دخول" (مش redirect)
        if (User.Identity?.IsAuthenticated != true) return View(null);

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var list = await _db.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)   // الأحدث الأول
            .ToListAsync();

        return View(list);
    }

    // POST /Bookings/Cancel/5  →  إلغاء الحجز
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // بنتأكد إن الحجز بتاع نفس المستخدم
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (booking != null && booking.Status != "Cancelled")
        {
            booking.Status = "Cancelled";
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
