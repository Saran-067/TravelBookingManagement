using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IBusRepository
{
    Task<IEnumerable<Bus>> GetAllAsync();

    Task<IEnumerable<Bus>> GetByOperatorIdAsync(
        int operatorId);

    Task<Bus?> GetByIdAsync(int busId);

    Task<Bus?> GetByRegistrationNumberAsync(
        string registrationNumber);
    Task<BusOperator?> GetByUserIdAsync(int userId);
    Task AddAsync(Bus bus);

    Task UpdateAsync(Bus bus);

    Task DeleteAsync(int busId);

    Task SaveChangesAsync();
}