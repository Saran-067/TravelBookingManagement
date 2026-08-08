namespace TravelBooking.Core.DTO.ScheduleSeats;

public class CreateScheduleSeatDto
{
    public int ScheduleId { get; set; }

    public int BusId { get; set; }

    public string SeatNumber { get; set; }
        = string.Empty;

    public string? SeatStatus { get; set; }

    public decimal Fare { get; set; }
}