using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface ICityRepository
{
    Task<IEnumerable<City>> GetAllAsync();

    Task<City?> GetByIdAsync(int id);

    Task<City?> GetByNameAndStateAsync(
        string cityName,
        string state);

    Task AddAsync(City city);

    Task UpdateAsync(City city);

    Task DeleteAsync(int id);

    Task SaveChangesAsync();
}