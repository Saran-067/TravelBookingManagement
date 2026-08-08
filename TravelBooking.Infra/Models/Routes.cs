using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

public partial class Routes
{
    [Key]
    public int RouteId { get; set; }

    public int SourceCityId { get; set; }

    public int DestinationCityId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Distance { get; set; }

    [StringLength(50)]
    public string? EstimatedDuration { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [ForeignKey("DestinationCityId")]
    [InverseProperty("RouteDestinationCities")]
    public virtual City DestinationCity { get; set; } = null!;

    [InverseProperty("Route")]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    [ForeignKey("SourceCityId")]
    [InverseProperty("RouteSourceCities")]
    public virtual City SourceCity { get; set; } = null!;
}
