using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IScheduleSeatRepository
{
    Task<IEnumerable<ScheduleSeat>> GetAllAsync();

    Task<IEnumerable<ScheduleSeat>>
        GetByScheduleIdAsync(
            int scheduleId);

    Task<IEnumerable<ScheduleSeat>>
        GetAvailableByScheduleIdAsync(
            int scheduleId);

    Task<ScheduleSeat?> GetByIdAsync(
        int scheduleId,
        int busId,
        string seatNumber);

    Task<List<ScheduleSeat>> GetSelectedSeatsAsync(
        int scheduleId,
        int busId,
        IEnumerable<string> seatNumbers);

    Task<bool> HasBookingsAsync(
        int scheduleId,
        int busId,
        string seatNumber);

    Task AddAsync(
        ScheduleSeat scheduleSeat);

    Task AddRangeAsync(
        IEnumerable<ScheduleSeat> scheduleSeats);

    Task UpdateAsync(
        ScheduleSeat scheduleSeat);

    Task DeleteAsync(
        int scheduleId,
        int busId,
        string seatNumber);

    Task SaveChangesAsync();
}
