namespace TravelBooking.Core.DTO.Payment;

public class CreatePaymentDto
{
    public int BookingId { get; set; }

    public string PaymentMethod { get; set; }
        = string.Empty;

    public string? TransactionId { get; set; }
}