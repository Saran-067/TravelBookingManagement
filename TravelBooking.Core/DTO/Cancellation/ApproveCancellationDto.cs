namespace TravelBooking.Core.DTO.Cancellation;

public class ApproveCancellationDto
{
    public decimal RefundAmount { get; set; }

    public string RefundMethod { get; set; }
        = string.Empty;

    public string TransactionId { get; set; }
        = string.Empty;
}