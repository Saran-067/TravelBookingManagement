namespace TravelBooking.Core.DTO.Schedule;

public class ScheduleDto
{
    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    public string RegistrationNumber { get; set; }
        = string.Empty;

    public int RouteId { get; set; }

    public string SourceCityName { get; set; }
        = string.Empty;

    public string DestinationCityName { get; set; }
        = string.Empty;

    public int DriverId { get; set; }

    public string DriverName { get; set; }
        = string.Empty;

    public DateTime DepartureDateTime { get; set; }

    public DateTime ArrivalDateTime { get; set; }

    public string? ScheduleStatus { get; set; }
}