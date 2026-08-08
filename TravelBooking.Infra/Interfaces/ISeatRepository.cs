using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface ISeatRepository
{
    Task<IEnumerable<Seat>> GetAllAsync();

    Task<IEnumerable<Seat>> GetByBusIdAsync(
        int busId);

    Task<Seat?> GetByIdAsync(
        int busId,
        string seatNumber);

    Task<bool> IsSeatUsedInBookingAsync(
        int busId,
        string seatNumber);

    Task AddAsync(Seat seat);

    Task UpdateAsync(Seat seat);

    Task DeleteAsync(
        int busId,
        string seatNumber);

    Task SaveChangesAsync();
}
