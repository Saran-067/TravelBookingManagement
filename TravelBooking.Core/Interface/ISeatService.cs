using TravelBooking.Core.DTO.Seat;

namespace TravelBooking.Core.Interface;

public interface ISeatService
{
    Task<IEnumerable<SeatDto>> GetAllAsync();

    Task<IEnumerable<SeatDto>> GetByBusIdAsync(
        int busId);

    Task<SeatDto?> GetByIdAsync(
        int busId,
        string seatNumber);

    Task<IEnumerable<SeatDto>> GetMyBusSeatsAsync(
        int currentUserId,
        int busId);

    Task<SeatDto> CreateAsync(
        int currentUserId,
        CreateSeatDto dto);

    Task<SeatDto> UpdateAsync(
        int currentUserId,
        int busId,
        string seatNumber,
        UpdateSeatDto dto);

    Task DeleteAsync(
        int currentUserId,
        int busId,
        string seatNumber);
}