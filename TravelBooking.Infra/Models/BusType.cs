using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

public partial class BusType
{
    [Key]
    public int BusTypeId { get; set; }

    [StringLength(50)]
    public string BusTypeName { get; set; } = null!;

    [InverseProperty("BusType")]
    public virtual ICollection<Bus> Buses { get; set; } = new List<Bus>();
}
