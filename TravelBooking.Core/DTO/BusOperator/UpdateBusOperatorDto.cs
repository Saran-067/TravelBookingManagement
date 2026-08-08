namespace TravelBooking.Core.DTO.BusOperator;

public class UpdateBusOperatorDto
{
    public string OperatorName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Address { get; set; }
}