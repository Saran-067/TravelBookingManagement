namespace TravelBooking.Core.DTO.BusOperator;

public class BusOperatorDto
{
    public int OperatorId { get; set; }

    public int UserId { get; set; }

    public string OperatorName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Status { get; set; }
}