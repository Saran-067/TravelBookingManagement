using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class RoutesRepository : IRoutesRepository
{
    private readonly ApplicationDbContext _context;

    public RoutesRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Routes>> GetAllAsync()
    {
        return await _context.Routes
            .AsNoTracking()
            .Include(route => route.SourceCity)
            .Include(route => route.DestinationCity)
            .OrderBy(route =>
                route.SourceCity.CityName)
            .ThenBy(route =>
                route.DestinationCity.CityName)
            .ToListAsync();
    }

    public async Task<Routes?> GetByIdAsync(int id)
    {
        return await _context.Routes
            .Include(route => route.SourceCity)
            .Include(route => route.DestinationCity)
            .FirstOrDefaultAsync(route =>
                route.RouteId == id);
    }

    public async Task<Routes?> GetByCitiesAsync(
        int sourceCityId,
        int destinationCityId)
    {
        return await _context.Routes
            .FirstOrDefaultAsync(route =>
                route.SourceCityId == sourceCityId &&
                route.DestinationCityId ==
                    destinationCityId);
    }

    public async Task<Routes> AddAsync(Routes route)
    {
        await _context.Routes.AddAsync(route);

        return route;
    }

    public Task UpdateAsync(Routes route)
    {
        _context.Routes.Update(route);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var route =
            await _context.Routes
                .FirstOrDefaultAsync(route =>
                    route.RouteId == id);

        if (route is not null)
        {
            _context.Routes.Remove(route);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}