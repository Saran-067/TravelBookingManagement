using TravelBooking.Core.DTO.BookingSeat;

namespace TravelBooking.Core.DTO.Booking;

public class BookingDto
{
    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int ScheduleId { get; set; }

    public DateTime BookingDate { get; set; }

    public string? BookingStatus { get; set; }

    public decimal TotalAmount { get; set; }

    public int NoOfSeats { get; set; }

    public List<BookingSeatDto> Seats { get; set; }
        = new();
}