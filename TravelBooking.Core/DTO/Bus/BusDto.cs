namespace TravelBooking.Core.DTO.Bus;

public class BusDto
{
    public int BusId { get; set; }

    public int OperatorId { get; set; }

    public string OperatorName { get; set; } = string.Empty;

    public int BusTypeId { get; set; }

    public string BusTypeName { get; set; } = string.Empty;

    public string RegistrationNumber { get; set; }
        = string.Empty;

    public string? Status { get; set; }

    public int TotalSeat { get; set; }
}