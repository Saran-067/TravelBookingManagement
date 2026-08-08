namespace TravelBooking.Core.DTO.BookingSeat;

public class BookingSeatDto
{
    public int BookingId { get; set; }

    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    public string SeatNumber { get; set; }
        = string.Empty;

    public string PassengerName { get; set; }
        = string.Empty;

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public decimal Fare { get; set; }
}