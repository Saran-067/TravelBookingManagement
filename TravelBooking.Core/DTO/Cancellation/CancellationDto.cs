namespace TravelBooking.Core.DTO.Cancellation;

public class CancellationDto
{
    public int CancellationId { get; set; }

    public int BookingId { get; set; }

    public string? CancelReason { get; set; }

    public decimal? RefundAmount { get; set; }

    public DateTime? CancellationDate { get; set; }

    public DateTime? RefundDate { get; set; }

    public string Status { get; set; }
        = string.Empty;

    public string? RefundMethod { get; set; }

    public string? TransactionId { get; set; }
}