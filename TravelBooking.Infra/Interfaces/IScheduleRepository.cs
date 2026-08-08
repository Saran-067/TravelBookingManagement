using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IScheduleRepository
{
    Task<IEnumerable<Schedule>> GetAllAsync();

    Task<Schedule?> GetByIdAsync(int scheduleId);

    Task<IEnumerable<Schedule>> GetByOperatorIdAsync(
        int operatorId);

    Task<bool> HasBusConflictAsync(
        int busId,
        DateTime departureDateTime,
        DateTime arrivalDateTime,
        int? excludeScheduleId = null);

    Task<bool> HasDriverConflictAsync(
        int driverId,
        DateTime departureDateTime,
        DateTime arrivalDateTime,
        int? excludeScheduleId = null);

    Task AddAsync(Schedule schedule);

    Task UpdateAsync(Schedule schedule);

    Task DeleteAsync(int scheduleId);

    Task SaveChangesAsync();
}