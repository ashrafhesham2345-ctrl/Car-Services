using System.Security.Claims;
using CarServices.Data;
using CarServices.Models;
using CarServices.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarServices.Controllers;

// صفحة الحجز: عرض الفورم + استقبال الحجز وحفظه في الداتابيز
public class BookingController : Controller
{
    private readonly AppDbContext _db;

    public BookingController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Booking?svc=oil
    [HttpGet]
    public async Task<IActionResult> Index(string? svc = null)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            // مش مسجل دخول: الصفحة بتظهر رسالة "Log in to book"
            ViewBag.LoggedIn = false;
            return View(new BookingVm());
        }

        var user = await CurrentUser();
        ViewBag.LoggedIn = true;
        ViewBag.Email = user?.Email;
        ViewBag.Phone = user?.Phone;

        var model = new BookingVm
        {
            CustomerName = user?.FullName ?? "",
            ItemKey = ResolveKey(svc) ?? "",
            BookingDate = null
        };

        return View(model);
    }

    // POST /Booking/Create
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingVm model)
    {
        var user = await CurrentUser();
        if (user == null) return Challenge();

        // الحجز مايكونش في يوم فات
        // بنخلي التاريخ يوم بس، من غير وقت
        var bookingDate = model.BookingDate.GetValueOrDefault().Date;

        if (model.BookingDate is null || bookingDate < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.BookingDate), "Choose a date from today onward.");
        }

        // الخدمة أو الباقة لازم تكون موجودة في الكتالوج
        var item = Catalogue.Find(model.ItemKey);
        if (item == null)
        {
            ModelState.AddModelError(nameof(model.ItemKey), "Choose a service or a maintenance plan.");
        }

        if (!Catalogue.Sizes.ContainsKey(model.CarSize))
        {
            ModelState.AddModelError(nameof(model.CarSize), "Choose the car size.");
        }

        if (!Catalogue.Slots.Contains(model.Slot))
        {
            ModelState.AddModelError(nameof(model.Slot), "Choose a time slot.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.LoggedIn = true;
            ViewBag.Email = user.Email;
            ViewBag.Phone = user.Phone;
            return View("Index", model);
        }

        // الإضافات اللي اختارها
        var extras = new List<ExtraItem>();
        if (model.ExtraPickup) extras.Add(Catalogue.Extras.First(e => e.Key == "pickup"));
        if (model.ExtraWash) extras.Add(Catalogue.Extras.First(e => e.Key == "wash"));
        if (model.ExtraScan) extras.Add(Catalogue.Extras.First(e => e.Key == "scan"));

        // البند اللي اختاره (خدمة أو باقة) — اتأكدنا فوق إنه موجود
        var chosen = item.GetValueOrDefault();

        var extrasTotal = extras.Sum(e => e.Price);
        var factor = Catalogue.Sizes[model.CarSize];

        // السيرفر بيحسب السعر بنفسه، مش بيثق في اللي جاي من الصفحة
        var price = Catalogue.Price(chosen.Price, factor, extrasTotal);

        var booking = new Booking
        {
            UserId = user.Id,
            CustomerName = model.CustomerName.Trim(),
            CarBrand = model.CarBrand.Trim(),
            CarYear = model.CarYear ?? 0,
            ItemKey = model.ItemKey,
            ItemName = chosen.Name,
            ItemPrice = chosen.Price,
            CarSize = model.CarSize,
            SizeFactor = factor,
            Slot = model.Slot,
            BookingDate = bookingDate,
            Extras = extras.Count == 0 ? "None" : string.Join(", ", extras.Select(e => $"{e.Name} (+{e.Price})")),
            ExtrasTotal = extrasTotal,
            EstimatedPrice = price,
            Status = "Awaiting confirmation"
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmed), new { id = booking.Id });
    }

    // GET /Booking/Confirmed/5  →  رسالة الشكر بعد الحجز
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Confirmed(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var booking = await _db.Bookings
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (booking == null) return NotFound();

        // نص رسالة واتساب، زي ما كان بيعمل الجافاسكريبت قبل كده
        var lines = new[]
        {
            "New booking from the website",
            "Name: " + booking.CustomerName,
            "Email: " + (booking.User?.Email ?? ""),
            "Mobile: " + (booking.User?.Phone ?? ""),
            "Car: " + booking.CarBrand + " " + booking.CarYear,
            "Service: " + booking.ItemName,
            "Date - time slot: " + booking.BookingDate.ToString("yyyy-MM-dd") + " - " + booking.Slot,
            "Size: " + booking.CarSize,
            "Extras: " + booking.Extras,
            "Estimated price: " + booking.EstimatedPrice + " EGP"
        };
        ViewBag.WhatsApp = "https://wa.me/201067395954?text=" + Uri.EscapeDataString(string.Join("\n", lines));

        return View(booking);
    }

    // المستخدم الحالي من الكوكيز
    private async Task<AppUser?> CurrentUser()
    {
        var idText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idText, out var id)) return null;
        return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    // بنحوّل الرقم اللي جاي من كارت الخدمة (?svc=450) للمفتاح بتاعه
    private static string? ResolveKey(string? svc)
    {
        if (string.IsNullOrWhiteSpace(svc)) return null;
        if (Catalogue.Find(svc) != null) return svc;

        if (int.TryParse(svc, out var price))
        {
            var service = Catalogue.Services.FirstOrDefault(s => s.Price == price);
            if (service != null) return service.Key;
            var plan = Catalogue.Plans.FirstOrDefault(p => p.Price == price);
            if (plan != null) return plan.Key;
        }
        return null;
    }
}
