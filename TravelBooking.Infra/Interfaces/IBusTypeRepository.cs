using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IBusTypeRepository
{
    Task<IEnumerable<BusType>> GetAllAsync();

    Task<BusType?> GetByIdAsync(int id);

    Task<BusType?> GetByNameAsync(string busTypeName);

    Task AddAsync(BusType busType);

    Task UpdateAsync(BusType busType);

    Task DeleteAsync(int id);

    Task SaveChangesAsync();
}