namespace TravelBooking.Core.DTO.Bus;

public class UpdateBusDto
{
    public int BusTypeId { get; set; }

    public string RegistrationNumber { get; set; }
        = string.Empty;

    public string? Status { get; set; }

    public int TotalSeat { get; set; }
}