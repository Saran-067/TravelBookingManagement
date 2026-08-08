namespace TravelBooking.Core.DTO.Schedule
{
    public class CreateScheduleDto
    {

        public int BusId { get; set; }
        public int RouteId { get; set; }
        public int DriverId { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public string? ScheduleStatus { get; set; }

    }
}
