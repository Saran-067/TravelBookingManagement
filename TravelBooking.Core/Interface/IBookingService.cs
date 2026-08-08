using TravelBooking.Core.DTO.Booking;

namespace TravelBooking.Core.Interface;

public interface IBookingService
{
    Task<IEnumerable<BookingDto>> GetAllAsync();

    Task<BookingDto?> GetByIdAsync(
        int bookingId);

    Task<IEnumerable<BookingDto>> GetMyBookingsAsync(
        int currentUserId);

    Task<BookingDto?> GetMyBookingByIdAsync(
        int currentUserId,
        int bookingId);

    Task<IEnumerable<BookingDto>>
        GetOperatorBookingsAsync(
            int currentUserId);

    Task<BookingDto> CreateAsync(
        int currentUserId,
        CreateBookingDto dto);

    Task<BookingDto> UpdateStatusAsync(
        int bookingId,
        UpdateBookingDto dto);
}