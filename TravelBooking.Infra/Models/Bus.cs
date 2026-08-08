using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

[Index("RegistrationNumber", Name = "UQ__Buses__E8864602BD5ED873", IsUnique = true)]
public partial class Bus
{
    [Key]
    public int BusId { get; set; }

    public int OperatorId { get; set; }

    public int BusTypeId { get; set; }

    [StringLength(50)]
    public string RegistrationNumber { get; set; } = null!;

    [StringLength(20)]
    public string? Status { get; set; }

    public int TotalSeat { get; set; }

    [ForeignKey("BusTypeId")]
    [InverseProperty("Buses")]
    public virtual BusType BusType { get; set; } = null!;

    [ForeignKey("OperatorId")]
    [InverseProperty("Buses")]
    public virtual BusOperator Operator { get; set; } = null!;

    [InverseProperty("Bus")]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    [InverseProperty("Bus")]
    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
