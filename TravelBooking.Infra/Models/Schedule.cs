using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelBooking.Infra.Models;

public partial class Schedule
{
    [Key]
    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    public int RouteId { get; set; }

    public int DriverId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DepartureDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ArrivalDateTime { get; set; }

    [StringLength(20)]
    public string? ScheduleStatus { get; set; }

    [InverseProperty(nameof(Booking.Schedule))]
    public virtual ICollection<Booking> Bookings { get; set; }
        = new List<Booking>();

    [InverseProperty(nameof(ScheduleSeat.Schedule))]
    public virtual ICollection<ScheduleSeat> ScheduleSeats { get; set; }
        = new List<ScheduleSeat>();

    [ForeignKey(nameof(BusId))]
    [InverseProperty(nameof(Bus.Schedules))]
    public virtual Bus Bus { get; set; } = null!;

    [ForeignKey(nameof(DriverId))]
    [InverseProperty(nameof(User.Schedules))]
    public virtual User Driver { get; set; } = null!;

    [ForeignKey(nameof(RouteId))]
    [InverseProperty(nameof(Routes.Schedules))]
    public virtual Routes Route { get; set; } = null!;
}