namespace TravelBooking.Core.DTO.Seat
{
    public class SeatDto
    {

        public int BusId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string? SeatType { get; set; }
     
        public decimal Fare { get; set; }

    }
}
