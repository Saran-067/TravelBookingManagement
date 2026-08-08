using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IBusOperatorRepository
{
    Task<IEnumerable<BusOperator>> GetAllAsync();

    Task<BusOperator?> GetByIdAsync(int id);

    Task<BusOperator?> GetByUserIdAsync(int userId);

    Task AddAsync(BusOperator busOperator);

    Task UpdateAsync(BusOperator busOperator);

    Task DeleteAsync(int id);

    Task SaveChangesAsync();
}