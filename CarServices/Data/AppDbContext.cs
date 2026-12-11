using CarServices.Models;
using Microsoft.EntityFrameworkCore;

namespace CarServices.Data;

// DbContext = البوابة بين الكود والداتابيز
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // الإيميل مايتكررش
        modelBuilder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();

        // المستخدم عنده حجوزات كتير، ولو المستخدم اتمسح حجوزاته تتمسح
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
