namespace TravelBooking.Core.DTO.Review;

public class CreateReviewDto
{
    public int BookingId { get; set; }

    public int Rating { get; set; }

    public string? Comments { get; set; }
}