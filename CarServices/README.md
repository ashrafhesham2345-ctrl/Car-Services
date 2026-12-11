# Car Services — Online Car Maintenance

موقع صيانة السيارات الأونلاين، **الباك اند مكتوب بـ C# / ASP.NET Core MVC** بدل PHP.
الواجهة (HTML / CSS / Bootstrap / jQuery) هي هي زي ما هي، من غير أي تغيير في الشكل.

---

## 1) إيه اللي اتغير؟

| قبل | بعد |
|---|---|
| مفيش سيرفر، الحسابات في `localStorage` في المتصفح | الحسابات في داتابيز SQLite على السيرفر |
| الباسورد مخزّن نص عادي في المتصفح | الباسورد متشفر بـ `PasswordHasher` (PBKDF2) |
| الحجز بيتسجل في المتصفح + رسالة واتساب | الحجز بيتسجل في الداتابيز، وبيظهر في صفحة My bookings |
| صفحة Contact مفيش فيها فورم | فورم رسالة بيتخزن في جدول `ContactMessages` |
| ٦ صفحات HTML ثابتة | ٧ صفحات بتتعمل من السيرفر (Razor Views) |

الواجهة نفسها (الألوان، الـ layout، الحركة، الفلتر، السعر التقديري) ملمسناهاش.

---

## 2) إزاي تشغّله

### من التيرمنال
```bash
dotnet restore      # أول مرة بس، محتاج نت
dotnet run
```
هيظهرلك عنوان زي `http://localhost:5080` — افتحه في المتصفح.

### من غير تيرمنال (أسهل طريقة)
دوس دوبل كليك على **Start.bat** في فولدر المشروع، وهو هيشغل السيرفر ويفتح المتصفح.
لو .NET مش متسطب على الجهاز، هيقولك تنزّله منين.

### من Visual Studio
افتح `CarServices.csproj` ودوس **F5**.

### حساب تجريبي جاهز
- الإيميل: `demo@carservices.com`
- الباسورد: `Demo@123`

أو اعمل حساب جديد من صفحة **Log in ← Create account**.

> أول تشغيل بيعمل ملف `carservices.db` لوحده ويحط فيه المستخدم التجريبي.
> لو مسحت الملف، شغّل المشروع تاني وهو هيعمله من جديد.

---

## 3) شكل الفولدرات

```
CarServices/
├── Program.cs                 ← نقطة البداية: إعداد الداتابيز، تسجيل الدخول، والمسارات
├── CarServices.csproj         ← إعدادات المشروع (net8.0 + EF Core Sqlite)
├── Start.bat                  ← دوس عليه يشغّل المشروع على ويندوز
├── appsettings.json           ← سطر الاتصال بالداتابيز
├── Properties/launchSettings.json  ← بورت التشغيل (5080) لما تشغله من Visual Studio
│
├── Models/                    ← الكلاسات اللي بتمثل جداول الداتابيز
│   ├── AppUser.cs             ← المستخدم (الاسم، الإيميل، الموبايل، الباسورد المشفر)
│   ├── Booking.cs             ← الحجز
│   ├── ContactMessage.cs      ← رسالة من فورم التواصل
│   └── Catalogue.cs           ← الخدمات والباقات والأسعار والإضافات (ثابتة في الكود)
│
├── Data/
│   ├── AppDbContext.cs        ← الجداول والعلاقات (مفتاح الإيميل مش بيتكرر)
│   └── SeedData.cs            ← بيانات تجريبية أول مرة
│
├── ViewModels/ViewModels.cs   ← الفورمات + قواعد التحقق (Required / Range / RegularExpression)
│
├── Controllers/               ← كل صفحة ليها Controller
│   ├── HomeController.cs      ← /
│   ├── ServicesController.cs  ← /Services
│   ├── PlansController.cs     ← /Plans
│   ├── BookingController.cs   ← /Booking  +  /Booking/Create  +  /Booking/Confirmed/{id}
│   ├── BookingsController.cs  ← /Bookings  +  /Bookings/Cancel/{id}
│   ├── ContactController.cs   ← /Contact  +  /Contact/Send
│   └── AccountController.cs   ← /Account/Login  +  /Account/Register  +  /Account/Logout
│
├── Views/                     ← صفحات HTML (Razor)
│   ├── Shared/_Layout.cshtml  ← الهيدر والفوتر والقائمة (بتتكرر في كل صفحة)
│   ├── Home/Index.cshtml
│   ├── Services/Index.cshtml
│   ├── Plans/Index.cshtml
│   ├── Booking/Index.cshtml   ← فورم الحجز
│   ├── Booking/Confirmed.cshtml
│   ├── Bookings/Index.cshtml  ← صفحة حجوزاتي
│   ├── Contact/Index.cshtml
│   └── Account/Login.cshtml + Register.cshtml
│
├── wwwroot/                   ← الملفات اللي المتصفح بيحملها زي ما هي
│   ├── css/style.css          ← نفس ملف التصميم القديم
│   ├── css/bootstrap.min.css  ← Bootstrap 5.3.3 (محلي، مش CDN)
│   ├── js/main.js             ← الحركة + الفلتر + السعر التقديري
│   ├── lib/jquery.min.js      ← jQuery 3.7.1 (محلي)
│   └── images/workshop.svg
│
└── database/carservices.sql   ← سكريبت إنشاء الجداول، لو الدكتور طلبه
```

---

## 4) الداتابيز: ٣ جداول

```
Users (AppUser)
  Id            رقم
  FullName      الاسم
  Email         الإيميل (unique)
  Phone         الموبايل
  PasswordHash  الباسورد مشفر
  CreatedAt     تاريخ التسجيل
        │ 1
        │
        │ *
Bookings (Booking)
  Id, UserId (مفتاح خارجي → Users.Id)
  CustomerName, CarBrand, CarYear
  ItemKey, ItemName, ItemPrice     ← الخدمة أو الباقة اللي اختارها
  CarSize, SizeFactor              ← Small 1 / Mid-size 1.15 / SUV 1.3
  Slot, BookingDate
  Extras, ExtrasTotal
  EstimatedPrice, Status           ← Awaiting confirmation / Cancelled
  CreatedAt

ContactMessages (ContactMessage)
  Id, Name, Email, Phone, Message, CreatedAt
```

العلاقة: مستخدم واحد ليه حجوزات كتير (one-to-many).
ولو المستخدم اتمسح، حجوزاته تتمسح معاه (`Cascade`).

---

## 5) الحجز بيمشي إزاي؟ (ده أهم جزء في المناقشة)

1. المستخدم يدوس **Book this service** → `GET /Booking?svc=brake`
2. `BookingController.Index` بيشوف مين مسجل دخول من الكوكيز، وبيجيب بياناته من الداتابيز، وبيحط الخدمة المختارة في الفورم.
3. المستخدم يملأ الفورم ويختار إضافات، والسعر التقديري بيتحسب في المتصفح (`main.js`) عشان يشوفه وهو بيختار.
4. يدوس **Confirm booking** → `POST /Booking/Create`
5. على السيرفر:
   - التحقق من البيانات (`ModelState`) — الاسم، السنة، التاريخ مش في الماضي، الخدمة موجودة.
   - **السعر بيتحسب تاني على السيرفر** `Catalogue.Price(...)` — مش بناخد رقم جاي من المتصفح.
   - الحجز بيتحفظ في الداتابيز.
   - `RedirectToAction("Confirmed", new { id })`
6. صفحة التأكيد بتقرأ الحجز من الداتابيز بالـ id، وبتبني رسالة الواتساب من بياناته.

### تسجيل الدخول إزاي شغال؟
- `AccountController.Register` بيتأكد إن الإيميل مش متكرر، بيشفر الباسورد، بيحفظ المستخدم، وبعدها بيعمل `SignInAsync`.
- التوقيع بيتم بكوكي (`Cookie Authentication`)، والكوكي فيه `Claims`: رقم المستخدم، اسمه، إيميله، وموبايله.
- الصفحات المحمية عليها `[Authorize]`، فلو حد فتحها وهو مش مسجل، بيروح لصفحة تسجيل الدخول.
- `Logout` بيمسح الكوكي.

---

## 6) حاجات مهمة للدكتور

- **ليه Razor Views مش HTML ثابت؟** عشان الصفحة تتعمل على السيرفر: النافبار يعرض اسم المستخدم، وفورم الحجز يبقى فيه اسمه، وصفحة حجوزاتي تعرض بياناته من الداتابيز.
- **ليه الـ ViewModel منفصل عن الـ Model؟** الـ Model هو شكل الجدول في الداتابيز، والـ ViewModel هو شكل الفورم. ده بيمنع إن المستخدم يبعت حقول مش المفروض تتحفظ (زي `Status` أو `EstimatedPrice`).
- **Anti-forgery token**: كل فورم POST فيه `__RequestVerificationToken` (بيديه الـ tag helper لوحده)، وده بيمنع CSRF.
- **الباسورد**: مش بيتخزن أبدًا زي ما هو. `PasswordHasher` بيستخدم PBKDF2 مع salt عشوائي.
- **مفيش SQL مكتوب بإيد** — كله EF Core، فمفيش SQL Injection في الفورمات.
- **الأسعار**: الأسعار اللي بتتحسب فعليًا موجودة في `Models/Catalogue.cs`، وهي اللي بتبني قايمة الخدمات في فورم الحجز وتحسب الإجمالي على السيرفر. صفحات Services و Plans فيها نفس الأرقام مكتوبة في الـ HTML (زي ما كانت في التصميم الأصلي)، فلو غيّرت سعر لازم تغيّره في المكانين: `Catalogue.cs` والصفحة. لو الدكتور سأل "ليه مش من مصدر واحد؟" الإجابة: عشان التصميم كان جاهز بكروت مكتوبة، وتوحيدها كان هيغيّر شكل الصفحة.

---

## 7) أسئلة متوقعة وإجاباتها

**إيه الفرق بين MVC و Web API؟**
MVC بيرجّع صفحات HTML (Views)، وWeb API بيرجّع بيانات JSON. هنا استخدمنا MVC عشان الموقع صفحاته بتترندر على السيرفر.

**الـ Controller بيعمل إيه؟**
بيستقبل الريكوست، بيتكلم مع الداتابيز عن طريق `AppDbContext`، ويرجّع View أو Redirect.

**الـ Routing بيشتغل إزاي؟**
في `Program.cs`:
`{controller=Home}/{action=Index}/{id?}`
يعني `/Booking/Create` معناها `BookingController.Create`.

**إيه `[HttpPost]` و`[HttpGet]`؟**
بيحددوا نوع الريكوست اللي الأكشن بيرد عليه. `Index` بيعرض، `Create` بيستقبل بيانات.

**إيه `[ValidateAntiForgeryToken]`؟**
بيمنع إن موقع تاني يبعت فورم باسم المستخدم من غير علمه (CSRF).

**إيه `EnsureCreated`؟ هل هي زي Migrations؟**
لأ. `EnsureCreated` بتعمل الداتابيز من الموديلز أول مرة بس. Migrations بتعمل تحديثات متدرجة. استخدمنا `EnsureCreated` عشان المشروع بسيط.

**إزاي بيتأكد إن الإيميل مش متكرر؟**
`HasIndex(u => u.Email).IsUnique()` في `AppDbContext` + فحص في `Register`.

**إيه `DeleteBehavior.Cascade`؟**
لو المستخدم اتمسح، كل حجوزاته تتمسح معاه تلقائيًا.

**إزاي الحجز بيتلغي؟**
`POST /Bookings/Cancel/{id}` — بيتأكد إن الحجز بتاع نفس المستخدم، وبعدين بيغيّر `Status` لـ `Cancelled` (مش بيمسحه، عشان يفضل سجل).

---

## 8) حدود المشروع (اتكلم فيها بصراحة في المناقشة)

- الأسعار وأسعار الباقات **أرقام تجريبية** لازم صاحب الورشة يراجعها.
- مفيش إرسال إيميل ولا SMS — رسالة الواتساب بتتفتح من المتصفح (زي ما كانت).
- مفيش صفحة أدمن لإدارة الحجوزات. (لو عايزها: `BookingsController` + `[Authorize(Roles="Admin")]` + عمود `Role` في `Users`.)
- الـ 15% خصم الافتتاح لسه **مش مطبق** في الحساب (زي النسخة القديمة).
