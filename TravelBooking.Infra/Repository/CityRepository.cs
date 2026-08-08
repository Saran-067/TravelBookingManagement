using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repositories;

public class CityRepository : ICityRepository
{
    private readonly ApplicationDbContext _context;

    public CityRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<City>> GetAllAsync()
    {
        return await _context.Cities
            .AsNoTracking()
            .OrderBy(city => city.CityName)
            .ToListAsync();
    }

    public async Task<City?> GetByIdAsync(int id)
    {
        return await _context.Cities
            .FirstOrDefaultAsync(city =>
                city.CityId == id);
    }

    public async Task<City?> GetByNameAndStateAsync(
        string cityName,
        string state)
    {
        var normalizedCityName =
            cityName.Trim().ToLower();

        var normalizedState =
            state.Trim().ToLower();

        return await _context.Cities
            .FirstOrDefaultAsync(city =>
                city.CityName.ToLower() == normalizedCityName &&
                city.State.ToLower() == normalizedState);
    }

    public async Task AddAsync(City city)
    {
        await _context.Cities.AddAsync(city);
    }

    public Task UpdateAsync(City city)
    {
        _context.Cities.Update(city);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(city =>
                city.CityId == id);

        if (city is not null)
        {
            _context.Cities.Remove(city);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}