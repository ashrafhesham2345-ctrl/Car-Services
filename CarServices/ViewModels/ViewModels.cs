using System.ComponentModel.DataAnnotations;

namespace CarServices.ViewModels;

// بيانات تسجيل الدخول
public class LoginVm
{
    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

// بيانات إنشاء حساب
public class RegisterVm
{
    [Required(ErrorMessage = "Enter your full name, 3 characters or more.")]
    [MinLength(3, ErrorMessage = "Enter your full name, 3 characters or more.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter a valid mobile number: 11 digits starting with 010, 011, 012 or 015.")]
    [RegularExpression(@"^01[0125][0-9]{8}$",
        ErrorMessage = "Enter a valid mobile number: 11 digits starting with 010, 011, 012 or 015.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Password must be at least 6 characters.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "The two passwords do not match.")]
    public string Confirm { get; set; } = "";
}

// فورم الحجز
public class BookingVm
{
    [Required(ErrorMessage = "Enter your full name, 3 characters or more.")]
    [MinLength(3, ErrorMessage = "Enter your full name, 3 characters or more.")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "Type the car make and model, at least 2 characters.")]
    [MinLength(2, ErrorMessage = "Type the car make and model, at least 2 characters.")]
    public string CarBrand { get; set; } = "";

    [Required(ErrorMessage = "Enter a year between 1990 and 2026.")]
    [Range(1990, 2026, ErrorMessage = "Enter a year between 1990 and 2026.")]
    public int? CarYear { get; set; }

    [Required(ErrorMessage = "Choose a service or a maintenance plan.")]
    public string ItemKey { get; set; } = "";

    [Required(ErrorMessage = "Choose a date from today onward.")]
    public DateTime? BookingDate { get; set; }

    [Required]
    public string CarSize { get; set; } = "Small car";

    [Required]
    public string Slot { get; set; } = "Morning (9-12)";

    public bool ExtraPickup { get; set; }
    public bool ExtraWash { get; set; }
    public bool ExtraScan { get; set; }
}

// فورم التواصل
public class ContactVm
{
    [Required(ErrorMessage = "Enter your name.")]
    [MinLength(3, ErrorMessage = "Enter your name, 3 characters or more.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    public string Email { get; set; } = "";

    [RegularExpression(@"^01[0125][0-9]{8}$",
        ErrorMessage = "Enter a valid mobile number: 11 digits starting with 010, 011, 012 or 015.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Write your message.")]
    [MinLength(10, ErrorMessage = "Write a little more, 10 characters or more.")]
    public string Message { get; set; } = "";
}
