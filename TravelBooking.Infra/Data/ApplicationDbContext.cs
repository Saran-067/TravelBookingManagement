using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Routes> Routes { get; set; }
    public DbSet<BusOperator> BusOperators { get; set; }
    public DbSet<BusType> BusTypes { get; set; }
    public DbSet<Bus> Buses { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<ScheduleSeat> ScheduleSeats { get; set; }
    public DbSet<BookingSeat> BookingSeats { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Cancellation> Cancellations { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // =========================
        // ROLES
        // =========================
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);

            entity.HasIndex(e => e.RoleName)
                  .IsUnique();
        });

        // =========================
        // USERS
        // =========================
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.HasIndex(e => e.Email)
                  .IsUnique();

            entity.Property(e => e.IsActive)
                  .HasDefaultValue(true);

            entity.Property(e => e.CreatedDate)
                  .HasDefaultValueSql("GETDATE()");

            entity.HasOne(e => e.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // CITIES
        // =========================
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId);
        });

        // =========================
        // ROUTES
        // =========================
        modelBuilder.Entity<Routes>(entity =>
        {
            entity.HasKey(e => e.RouteId);

            entity.Property(e => e.Status)
                  .HasDefaultValue("Active");

            entity.HasOne(e => e.SourceCity)
                  .WithMany(c => c.RouteSourceCities)
                  .HasForeignKey(e => e.SourceCityId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DestinationCity)
                  .WithMany(c => c.RouteDestinationCities)
                  .HasForeignKey(e => e.DestinationCityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // BUS OPERATORS
        // =========================
        modelBuilder.Entity<BusOperator>(entity =>
        {
            entity.HasKey(e => e.OperatorId);

            entity.Property(e => e.OperatorName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.Property(e => e.Address)
                .HasMaxLength(255);

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active");

            entity.HasIndex(e => e.UserId)
                .IsUnique();

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // BUS TYPES
        // =========================
        modelBuilder.Entity<BusType>(entity =>
        {
            entity.HasKey(e => e.BusTypeId);
        });

        // =========================
        // BUSES
        // =========================
        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.BusId);

            entity.HasIndex(e => e.RegistrationNumber)
                  .IsUnique();

            entity.Property(e => e.Status)
                  .HasDefaultValue("Available");

            entity.HasOne(e => e.Operator)
                  .WithMany(o => o.Buses)
                  .HasForeignKey(e => e.OperatorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.BusType)
                  .WithMany(bt => bt.Buses)
                  .HasForeignKey(e => e.BusTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // SCHEDULES
        // =========================
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);

            entity.Property(e => e.ScheduleStatus)
                  .HasDefaultValue("Scheduled");

            entity.HasOne(e => e.Bus)
                  .WithMany(b => b.Schedules)
                  .HasForeignKey(e => e.BusId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Route)
                  .WithMany(r => r.Schedules)
                  .HasForeignKey(e => e.RouteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Driver)
                  .WithMany(u => u.Schedules)
                  .HasForeignKey(e => e.DriverId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // SEATS
        // SQL:
        // PRIMARY KEY (BusId, SeatNumber)
        // =========================
        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => new
            {
                e.BusId,
                e.SeatNumber
            });

            entity.HasOne(e => e.Bus)
                  .WithMany(b => b.Seats)
                  .HasForeignKey(e => e.BusId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduleSeat>(entity =>
        {
            entity.HasKey(e => new
            {
                e.ScheduleId,
                e.BusId,
                e.SeatNumber
            });

            entity.Property(e => e.SeatStatus)
                  .HasDefaultValue("Available");

            entity.HasOne(e => e.Schedule)
                  .WithMany(s => s.ScheduleSeats)
                  .HasForeignKey(e => e.ScheduleId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Seat)
                  .WithMany(s => s.ScheduleSeats)
                  .HasForeignKey(e => new
                  {
                      e.BusId,
                      e.SeatNumber
                  })
                  .OnDelete(DeleteBehavior.Restrict);
        });
        // =========================
        // BOOKINGS
        // =========================
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId);

            entity.Property(e => e.BookingDate)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.BookingStatus)
                .HasMaxLength(30)
                .HasDefaultValue("PaymentPending");

            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(10, 2)");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Schedule)
                .WithMany(s => s.Bookings)
                .HasForeignKey(e => e.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // BOOKING SEATS
        // SQL:
        // PK (BookingId, BusId, SeatNumber)
        // FK (BusId, SeatNumber)
        // =========================
        modelBuilder.Entity<BookingSeat>(entity =>
        {
            entity.HasKey(e => new
            {
                e.BookingId,
                e.BusId,
                e.SeatNumber
            });

            entity.HasOne(e => e.Booking)
                  .WithMany(b => b.BookingSeats)
                  .HasForeignKey(e => e.BookingId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ScheduleSeat)
                  .WithMany(s => s.BookingSeats)
                  .HasForeignKey(e => new
                  {
                      e.ScheduleId,
                      e.BusId,
                      e.SeatNumber
                  })
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // PAYMENTS
        // =========================
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50);

            entity.Property(e => e.TransactionId)
                .HasMaxLength(100);

            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.HasOne(e => e.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // CANCELLATIONS
        // =========================
        modelBuilder.Entity<Cancellation>(entity =>
        {
            entity.HasKey(e => e.CancellationId);

            entity.Property(e => e.CancelReason)
                .HasMaxLength(255);

            entity.Property(e => e.RefundAmount)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.CancellationDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.RefundDate)
                .HasColumnType("datetime");

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Requested");

            entity.Property(e => e.RefundMethod)
                .HasMaxLength(50);

            entity.Property(e => e.TransactionId)
                .HasMaxLength(100);

            entity.HasIndex(e => e.TransactionId)
                .IsUnique()
                .HasFilter("[TransactionId] IS NOT NULL");

            entity.HasIndex(e => e.BookingId)
                .IsUnique();

            entity.HasOne(e => e.Booking)
                .WithMany(b => b.Cancellations)
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // REVIEWS
        // =========================
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId);

            entity.HasIndex(e => e.BookingId)
                .IsUnique();

            entity.Property(e => e.Rating);

            entity.Property(e => e.Comments)
                .HasMaxLength(500);

            entity.Property(e => e.ReviewDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");

            entity.HasOne(e => e.Booking)
                .WithMany(b => b.Reviews)
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });


        base.OnModelCreating(modelBuilder);
    }
}