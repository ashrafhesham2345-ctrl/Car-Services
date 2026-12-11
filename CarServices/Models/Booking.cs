namespace CarServices.Models;

// الحجز: ده أهم جدول في المشروع
public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }              // صاحب الحجز (مفتاح خارجي)
    public AppUser? User { get; set; }

    public string CustomerName { get; set; } = "";

    public string CarBrand { get; set; } = "";
    public int CarYear { get; set; }

    public string ItemKey { get; set; } = "";     // oil / brake / basic / complete ...
    public string ItemName { get; set; } = "";
    public int ItemPrice { get; set; }            // سعر الخدمة قبل معامل الحجم

    public string CarSize { get; set; } = "";     // Small car / Mid-size sedan / SUV
    public double SizeFactor { get; set; } = 1;   // 1 / 1.15 / 1.3

    public string Slot { get; set; } = "";        // Morning (9-12) ...
    public DateTime BookingDate { get; set; }

    public string Extras { get; set; } = "";      // أسماء الإضافات مفصولة بفاصلة
    public int ExtrasTotal { get; set; }

    public int EstimatedPrice { get; set; }       // الإجمالي اللي حسبه السيرفر
    public string Status { get; set; } = "Awaiting confirmation";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
