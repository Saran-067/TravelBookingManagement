namespace TravelBooking.Core.DTO.Cancellation;

public class CreateCancellationDto
{
    public int BookingId { get; set; }

    public string CancelReason { get; set; }
        = string.Empty;
}
