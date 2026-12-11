using CarServices.Data;
using CarServices.Models;
using CarServices.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CarServices.Controllers;

public class ContactController : Controller
{
    private readonly AppDbContext _db;

    public ContactController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Contact
    [HttpGet]
    public IActionResult Index() => View(new ContactVm());

    // POST /Contact  →  الرسالة بتتخزن في الداتابيز
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(ContactVm model)
    {
        if (!ModelState.IsValid) return View("Index", model);

        _db.ContactMessages.Add(new ContactMessage
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = model.Phone.Trim(),
            Message = model.Message.Trim()
        });
        await _db.SaveChangesAsync();

        TempData["ContactOk"] = model.Name.Trim();
        return RedirectToAction(nameof(Index));
    }
}
