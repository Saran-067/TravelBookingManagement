using TravelBooking.Core.DTO.Schedule;

namespace TravelBooking.Core.Interface;

public interface IScheduleService
{
    Task<IEnumerable<ScheduleDto>> GetAllAsync();

    Task<ScheduleDto?> GetByIdAsync(
        int scheduleId);

    Task<IEnumerable<ScheduleDto>> GetMySchedulesAsync(
        int currentUserId);

    Task<ScheduleDto> CreateAsync(
        int currentUserId,
        CreateScheduleDto dto);

    Task<ScheduleDto> UpdateAsync(
        int currentUserId,
        int scheduleId,
        UpdateScheduleDto dto);

    Task DeleteAsync(
        int currentUserId,
        int scheduleId);
}