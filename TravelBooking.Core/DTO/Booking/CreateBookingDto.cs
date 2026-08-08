using TravelBooking.Core.DTO.BookingSeat;

namespace TravelBooking.Core.DTO.Booking;

public class CreateBookingDto
{
    public int ScheduleId { get; set; }

    public List<CreateBookingSeatDto> Seats { get; set; }
        = new();
}