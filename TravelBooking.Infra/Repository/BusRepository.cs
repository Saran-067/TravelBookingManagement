using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class BusRepository : IBusRepository
{
    private readonly ApplicationDbContext _context;

    public BusRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Bus>> GetAllAsync()
    {
        return await _context.Buses
            .AsNoTracking()
            .Include(bus => bus.Operator)
            .Include(bus => bus.BusType)
            .OrderBy(bus => bus.RegistrationNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Bus>>
        GetByOperatorIdAsync(int operatorId)
    {
        return await _context.Buses
            .AsNoTracking()
            .Include(bus => bus.Operator)
            .Include(bus => bus.BusType)
            .Where(bus =>
                bus.OperatorId == operatorId)
            .OrderBy(bus => bus.RegistrationNumber)
            .ToListAsync();
    }

    public async Task<Bus?> GetByIdAsync(int busId)
    {
        return await _context.Buses
            .Include(bus => bus.Operator)
            .Include(bus => bus.BusType)
            .FirstOrDefaultAsync(bus =>
                bus.BusId == busId);
    }

    public async Task<Bus?>
        GetByRegistrationNumberAsync(
            string registrationNumber)
    {
        var normalizedRegistrationNumber =
            registrationNumber
                .Trim()
                .ToUpper();

        return await _context.Buses
            .FirstOrDefaultAsync(bus =>
                bus.RegistrationNumber.ToUpper() ==
                normalizedRegistrationNumber);
    }

    public async Task AddAsync(Bus bus)
    {
        await _context.Buses.AddAsync(bus);
    }

    public Task UpdateAsync(Bus bus)
    {
        _context.Buses.Update(bus);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int busId)
    {
        var bus =
            await _context.Buses
                .FirstOrDefaultAsync(bus =>
                    bus.BusId == busId);

        if (bus is not null)
        {
            _context.Buses.Remove(bus);
        }
    }

    public async Task<BusOperator?> GetByUserIdAsync(
    int userId)
    {
        return await _context.BusOperators
            .FirstOrDefaultAsync(busOperator =>
                busOperator.UserId == userId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}