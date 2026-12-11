namespace CarServices.Models;

// المستخدم: نفس بيانات فورم إنشاء الحساب في الموقع
public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";      // بيتخزن lowercase، ومش بيتكرر
    public string Phone { get; set; } = "";
    public string PasswordHash { get; set; } = ""; // الباسورد مشفر، مش نص عادي
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Booking> Bookings { get; set; } = new();
}
