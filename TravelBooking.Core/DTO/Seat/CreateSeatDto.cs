namespace TravelBooking.Core.DTO.Seat
{
    public class CreateSeatDto
    {

        public int BusId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string? SeatType { get; set; }
     
        public decimal Fare { get; set; }

    }
}
