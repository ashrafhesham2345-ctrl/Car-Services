namespace CarServices.Models;

// الخدمة الواحدة: الاسم والسعر والقسم ومحتوياتها
public record ServiceItem(string Key, string Name, int Price, string Category, string Includes);

// الباقة
public record PlanItem(string Key, string Name, int Price, string Includes);

// الإضافة اللي بتتزود على الحجز
public record ExtraItem(string Key, string Name, int Price);

/// <summary>
/// كل الأسعار والخدمات في مكان واحد (زي array ثابت في PHP).
/// لو عايز تغير سعر، غيره هنا وبس.
/// </summary>
public static class Catalogue
{
    public static readonly List<ServiceItem> Services = new()
    {
        new("oil",        "Oil & filter change",      450, "engine",  "Oil & filter change, fluid top-up, 15-point check"),
        new("brake",      "Brake service",            600, "safety",  "Brake pads and discs check, brake fluid, road test"),
        new("ac",         "Car A/C",                  500, "comfort", "A/C gas check, cabin filter clean, cooling test"),
        new("electrical", "Electrical & battery",     350, "comfort", "Battery load test, alternator check, wiring and fuses"),
        new("tires",      "Tires & alignment",        300, "safety",  "Tread and pressure check, rotation, wheel alignment"),
        new("inspection", "Full 60-point inspection", 250, "engine",  "60-point inspection and a written report")
    };

    public static readonly List<PlanItem> Plans = new()
    {
        new("basic",    "Basic plan",    799,  "Oil & filter change, fluid check, engine wash"),
        new("complete", "Complete plan", 1499, "Everything in Basic, brake & tire check, A/C check, 60-point report"),
        new("travel",   "Travel plan",   999,  "Tire check & balancing, battery check, fluid top-up")
    };

    public static readonly List<ExtraItem> Extras = new()
    {
        new("pickup", "Home pick-up & drop-off", 100),
        new("wash",   "Interior & exterior wash", 80),
        new("scan",   "Computer fault scan", 150)
    };

    // معاملات حجم العربية
    public static readonly Dictionary<string, double> Sizes = new()
    {
        { "Small car", 1.0 },
        { "Mid-size sedan", 1.15 },
        { "SUV / 4x4", 1.3 }
    };

    public static readonly string[] Slots =
    {
        "Morning (9-12)", "Afternoon (12-4)", "Evening (4-10)"
    };

    // بندور على الخدمة أو الباقة بالمفتاح
    public static (string Name, int Price, string Includes)? Find(string key)
    {
        var s = Services.FirstOrDefault(x => x.Key == key);
        if (s != null) return (s.Name, s.Price, s.Includes);

        var p = Plans.FirstOrDefault(x => x.Key == key);
        if (p != null) return (p.Name, p.Price, p.Includes);

        return null;
    }

    // نفس معادلة السعر اللي في الجافاسكريبت: (السعر × معامل الحجم) + الإضافات
    public static int Price(int basePrice, double factor, int extrasTotal)
        => (int)Math.Round(basePrice * factor) + extrasTotal;
}
