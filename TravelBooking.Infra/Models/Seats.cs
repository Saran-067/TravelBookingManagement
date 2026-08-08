using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[PrimaryKey(nameof(BusId), nameof(SeatNumber))]
public partial class Seat
{
    public int BusId { get; set; }

    [StringLength(10)]
    public string SeatNumber { get; set; } = null!;

    [StringLength(20)]
    public string? SeatType { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Fare { get; set; }

    public virtual Bus Bus { get; set; } = null!;

    public virtual ICollection<ScheduleSeat> ScheduleSeats { get; set; }
        = new List<ScheduleSeat>();
}