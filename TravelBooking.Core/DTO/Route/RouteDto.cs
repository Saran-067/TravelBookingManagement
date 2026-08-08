namespace TravelBooking.Core.DTO.Route;

public class RouteDto
{
    public int RouteId { get; set; }

    public int SourceCityId { get; set; }

    public string SourceCityName { get; set; } = string.Empty;

    public int DestinationCityId { get; set; }

    public string DestinationCityName { get; set; }
        = string.Empty;

    public decimal? Distance { get; set; }

    public string? EstimatedDuration { get; set; }

    public string? Status { get; set; }
}