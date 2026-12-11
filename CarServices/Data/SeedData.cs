using CarServices.Models;
using Microsoft.AspNetCore.Identity;

namespace CarServices.Data;

// بيانات تجريبية بتتحط أول مرة بس
public static class SeedData
{
    public static void Run(AppDbContext db)
    {
        if (db.Users.Any()) return;   // لو فيه مستخدمين، مفيش حاجة نعملها

        var hasher = new PasswordHasher<AppUser>();
        var demo = new AppUser
        {
            FullName = "Demo User",
            Email = "demo@carservices.com",
            Phone = "01000000000"
        };
        demo.PasswordHash = hasher.HashPassword(demo, "Demo@123");

        db.Users.Add(demo);
        db.SaveChanges();
    }
}
