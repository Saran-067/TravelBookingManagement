using TravelBooking.Core.DTO.ScheduleSeats;

namespace TravelBooking.Core.Interface;

public interface IScheduleSeatService
{
    Task<IEnumerable<ScheduleSeatDto>>
        GetAllAsync();

    Task<IEnumerable<ScheduleSeatDto>>
        GetByScheduleIdAsync(
            int scheduleId);

    Task<IEnumerable<ScheduleSeatDto>>
        GetAvailableByScheduleIdAsync(
            int scheduleId);

    Task<ScheduleSeatDto?> GetByIdAsync(
        int scheduleId,
        int busId,
        string seatNumber);

    Task<IEnumerable<ScheduleSeatDto>>
        GetMyScheduleSeatsAsync(
            int currentUserId,
            int scheduleId);

    Task<ScheduleSeatDto> CreateAsync(
        int currentUserId,
        CreateScheduleSeatDto dto);

    Task<IEnumerable<ScheduleSeatDto>>
        CreateFromBusSeatsAsync(
            int currentUserId,
            int scheduleId);

    Task<ScheduleSeatDto> UpdateAsync(
        int currentUserId,
        int scheduleId,
        int busId,
        string seatNumber,
        UpdateScheduleSeatDto dto);

    Task DeleteAsync(
        int currentUserId,
        int scheduleId,
        int busId,
        string seatNumber);
}