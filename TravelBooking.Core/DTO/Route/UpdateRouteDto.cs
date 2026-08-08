namespace TravelBooking.Core.DTO.Route;

public class UpdateRouteDto
{
    public int SourceCityId { get; set; }

    public int DestinationCityId { get; set; }

    public decimal? Distance { get; set; }

    public string? EstimatedDuration { get; set; }

    public string? Status { get; set; }
}