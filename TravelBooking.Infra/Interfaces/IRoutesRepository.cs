using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IRoutesRepository
{
    Task<IEnumerable<Routes>> GetAllAsync();

    Task<Routes?> GetByIdAsync(int id);

    Task<Routes?> GetByCitiesAsync(
        int sourceCityId,
        int destinationCityId);

    Task<Routes> AddAsync(Routes route);

    Task UpdateAsync(Routes route);

    Task DeleteAsync(int id);

    Task SaveChangesAsync();
}