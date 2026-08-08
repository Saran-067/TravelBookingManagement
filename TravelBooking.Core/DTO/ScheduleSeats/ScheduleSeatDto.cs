namespace TravelBooking.Core.DTO.ScheduleSeats;

public class ScheduleSeatDto
{
    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    public string SeatNumber { get; set; }
        = string.Empty;

    public string SeatStatus { get; set; }
        = string.Empty;

    public decimal Fare { get; set; }
}