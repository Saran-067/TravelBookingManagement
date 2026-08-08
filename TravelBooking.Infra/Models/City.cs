using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TravelBooking.Infra.Models;

public partial class City
{
    [Key]
    public int CityId { get; set; }

    [StringLength(100)]
    public string CityName { get; set; } = null!;

    [StringLength(100)]
    public string State { get; set; } = null!;

    [InverseProperty("DestinationCity")]
    public virtual ICollection<Routes> RouteDestinationCities { get; set; } = new List<Routes>();

    [InverseProperty("SourceCity")]
    public virtual ICollection<Routes> RouteSourceCities { get; set; } = new List<Routes>();
}
