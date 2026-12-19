using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public sealed class BadmintonDbContext(DbContextOptions<BadmintonDbContext> options) : DbContext(options)
{
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CourtService> Services => Set<CourtService>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<BookingService> BookingServices => Set<BookingService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var courts = modelBuilder.Entity<Court>();
        courts.HasIndex(court => court.Name).IsUnique();
        courts.Property(court => court.HourlyRate).HasPrecision(18, 2);

        var customers = modelBuilder.Entity<Customer>();
        customers.HasIndex(customer => customer.Phone).IsUnique();
        customers.Property(customer => customer.Phone).IsUnicode(false);

        var services = modelBuilder.Entity<CourtService>();
        services.HasIndex(service => service.Name).IsUnique();
        services.Property(service => service.Price).HasPrecision(18, 2);

        var bookings = modelBuilder.Entity<Booking>();
        bookings.ToTable("Bookings", table => table.HasCheckConstraint("CK_Bookings_StartHour", "[StartHour] BETWEEN 0 AND 23"));
        bookings.HasIndex(booking => new { booking.CourtId, booking.PlayDate, booking.StartHour })
            .IsUnique().HasFilter("[IsCancelled] = 0");
        bookings.HasIndex(booking => booking.PlayDate);
        bookings.Property(booking => booking.CourtRate).HasPrecision(18, 2);
        bookings.Property(booking => booking.Revision).IsConcurrencyToken();
        bookings.HasOne(booking => booking.Court).WithMany().HasForeignKey(booking => booking.CourtId)
            .OnDelete(DeleteBehavior.NoAction);
        bookings.HasOne(booking => booking.Customer).WithMany().HasForeignKey(booking => booking.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        var payments = modelBuilder.Entity<Payment>();
        payments.ToTable("Payments", table => table.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0"));
        payments.Property(payment => payment.Amount).HasPrecision(18, 2);
        payments.HasOne<Booking>().WithMany(booking => booking.Payments).HasForeignKey(payment => payment.BookingId)
            .OnDelete(DeleteBehavior.NoAction);

        var bookingServices = modelBuilder.Entity<BookingService>();
        bookingServices.ToTable("BookingServices", table =>
            table.HasCheckConstraint("CK_BookingServices_Quantity", "[Quantity] BETWEEN 1 AND 1000"));
        bookingServices.HasIndex(service => new { service.BookingId, service.ServiceId }).IsUnique();
        bookingServices.Property(service => service.UnitPrice).HasPrecision(18, 2);
        bookingServices.HasOne<Booking>().WithMany(booking => booking.Services).HasForeignKey(service => service.BookingId)
            .OnDelete(DeleteBehavior.NoAction);
        bookingServices.HasOne(service => service.Service).WithMany().HasForeignKey(service => service.ServiceId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
