using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[PrimaryKey(nameof(ScheduleId), nameof(BusId), nameof(SeatNumber))]
public partial class ScheduleSeat
{
    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    [StringLength(10)]
    public string SeatNumber { get; set; } = null!;

    [StringLength(20)]
    public string SeatStatus { get; set; } = "Available";

    [Column(TypeName = "decimal(10,2)")]
    public decimal Fare { get; set; }

    public virtual Schedule Schedule { get; set; } = null!;

    public virtual Seat Seat { get; set; } = null!;

    public virtual ICollection<BookingSeat> BookingSeats { get; set; }
        = new List<BookingSeat>();
}