using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[PrimaryKey(nameof(BookingId), nameof(BusId), nameof(SeatNumber))]
public partial class BookingSeat
{
    public int BookingId { get; set; }

    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    [StringLength(10)]
    public string SeatNumber { get; set; } = null!;

    [StringLength(100)]
    public string PassengerName { get; set; } = null!;

    public int? Age { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Fare { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual ScheduleSeat ScheduleSeat { get; set; } = null!;
}