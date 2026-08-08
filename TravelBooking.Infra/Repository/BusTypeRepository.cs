using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repositories;

public class BusTypeRepository : IBusTypeRepository
{
    private readonly ApplicationDbContext _context;

    public BusTypeRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BusType>> GetAllAsync()
    {
        return await _context.BusTypes
            .AsNoTracking()
            .OrderBy(busType => busType.BusTypeName)
            .ToListAsync();
    }

    public async Task<BusType?> GetByIdAsync(int id)
    {
        return await _context.BusTypes
            .FirstOrDefaultAsync(busType =>
                busType.BusTypeId == id);
    }

    public async Task<BusType?> GetByNameAsync(
        string busTypeName)
    {
        var normalizedName =
            busTypeName.Trim().ToLower();

        return await _context.BusTypes
            .FirstOrDefaultAsync(busType =>
                busType.BusTypeName.ToLower() ==
                normalizedName);
    }

    public async Task AddAsync(BusType busType)
    {
        await _context.BusTypes.AddAsync(busType);
    }

    public Task UpdateAsync(BusType busType)
    {
        _context.BusTypes.Update(busType);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var busType =
            await _context.BusTypes
                .FirstOrDefaultAsync(busType =>
                    busType.BusTypeId == id);

        if (busType is not null)
        {
            _context.BusTypes.Remove(busType);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}