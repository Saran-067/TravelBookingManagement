namespace TravelBooking.Core.DTO.Review;

public class ReviewDto
{
    public int ReviewId { get; set; }

    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int? Rating { get; set; }

    public string? Comments { get; set; }

    public DateTime? ReviewDate { get; set; }
}