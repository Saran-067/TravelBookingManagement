namespace TravelBooking.Core.DTO.BookingSeat;

public class CreateBookingSeatDto
{
    public string SeatNumber { get; set; }
        = string.Empty;

    public string PassengerName { get; set; }
        = string.Empty;

    public int? Age { get; set; }

    public string? Gender { get; set; }
}