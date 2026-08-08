using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelBooking.Infra.Models;

public partial class Booking
{
    [Key]
    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int ScheduleId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime BookingDate { get; set; }

    [StringLength(30)]
    public string? BookingStatus { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TotalAmount { get; set; }

    public int NoOfSeats { get; set; }

    [InverseProperty(nameof(BookingSeat.Booking))]
    public virtual ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();

    [InverseProperty(nameof(Cancellation.Booking))]
    public virtual ICollection<Cancellation> Cancellations { get; set; }
        = new List<Cancellation>();

    [InverseProperty(nameof(Payment.Booking))]
    public virtual ICollection<Payment> Payments { get; set; }
        = new List<Payment>();

    [InverseProperty(nameof(Review.Booking))]
    public virtual ICollection<Review> Reviews { get; set; }
        = new List<Review>();

    [ForeignKey(nameof(ScheduleId))]
    [InverseProperty(nameof(Schedule.Bookings))]
    public virtual Schedule Schedule { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    [InverseProperty(nameof(User.Bookings))]
    public virtual User User { get; set; } = null!;
}