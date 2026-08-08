using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class BusOperatorRepository
    : IBusOperatorRepository
{
    private readonly ApplicationDbContext _context;

    public BusOperatorRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BusOperator>> GetAllAsync()
    {
        return await _context.BusOperators
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<BusOperator?> GetByIdAsync(int id)
    {
        return await _context.BusOperators
            .FirstOrDefaultAsync(busOperator =>
                busOperator.OperatorId == id);
    }

    public async Task<BusOperator?> GetByUserIdAsync(
        int userId)
    {
        return await _context.BusOperators
            .FirstOrDefaultAsync(busOperator =>
                busOperator.UserId == userId);
    }

    public async Task AddAsync(
        BusOperator busOperator)
    {
        await _context.BusOperators.AddAsync(
            busOperator);
    }

    public Task UpdateAsync(
        BusOperator busOperator)
    {
        _context.BusOperators.Update(busOperator);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var busOperator =
            await _context.BusOperators
                .FirstOrDefaultAsync(busOperator =>
                    busOperator.OperatorId == id);

        if (busOperator is not null)
        {
            _context.BusOperators.Remove(busOperator);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}