using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class ScheduleRepository : IScheduleRepository
{
    private readonly ApplicationDbContext _context;

    public ScheduleRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Schedule>> GetAllAsync()
    {
        return await _context.Schedules
            .AsNoTracking()
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.Operator)
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.BusType)
            .Include(schedule => schedule.Route)
                .ThenInclude(route => route.SourceCity)
            .Include(schedule => schedule.Route)
                .ThenInclude(route => route.DestinationCity)
            .Include(schedule => schedule.Driver)
            .OrderBy(schedule =>
                schedule.DepartureDateTime)
            .ToListAsync();
    }

    public async Task<Schedule?> GetByIdAsync(
        int scheduleId)
    {
        return await _context.Schedules
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.Operator)
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.BusType)
            .Include(schedule => schedule.Route)
                .ThenInclude(route => route.SourceCity)
            .Include(schedule => schedule.Route)
                .ThenInclude(route =>
                    route.DestinationCity)
            .Include(schedule => schedule.Driver)
            .FirstOrDefaultAsync(schedule =>
                schedule.ScheduleId == scheduleId);
    }

    public async Task<IEnumerable<Schedule>>
        GetByOperatorIdAsync(int operatorId)
    {
        return await _context.Schedules
            .AsNoTracking()
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.Operator)
            .Include(schedule => schedule.Bus)
                .ThenInclude(bus => bus.BusType)
            .Include(schedule => schedule.Route)
                .ThenInclude(route => route.SourceCity)
            .Include(schedule => schedule.Route)
                .ThenInclude(route =>
                    route.DestinationCity)
            .Include(schedule => schedule.Driver)
            .Where(schedule =>
                schedule.Bus.OperatorId == operatorId)
            .OrderBy(schedule =>
                schedule.DepartureDateTime)
            .ToListAsync();
    }

    public async Task<bool> HasBusConflictAsync(
        int busId,
        DateTime departureDateTime,
        DateTime arrivalDateTime,
        int? excludeScheduleId = null)
    {
        return await _context.Schedules
            .AnyAsync(schedule =>
                schedule.BusId == busId &&
                schedule.ScheduleStatus != "Cancelled" &&
                (!excludeScheduleId.HasValue ||
                 schedule.ScheduleId !=
                    excludeScheduleId.Value) &&
                departureDateTime <
                    schedule.ArrivalDateTime &&
                arrivalDateTime >
                    schedule.DepartureDateTime);
    }

    public async Task<bool> HasDriverConflictAsync(
        int driverId,
        DateTime departureDateTime,
        DateTime arrivalDateTime,
        int? excludeScheduleId = null)
    {
        return await _context.Schedules
            .AnyAsync(schedule =>
                schedule.DriverId == driverId &&
                schedule.ScheduleStatus != "Cancelled" &&
                (!excludeScheduleId.HasValue ||
                 schedule.ScheduleId !=
                    excludeScheduleId.Value) &&
                departureDateTime <
                    schedule.ArrivalDateTime &&
                arrivalDateTime >
                    schedule.DepartureDateTime);
    }

    public async Task AddAsync(Schedule schedule)
    {
        await _context.Schedules.AddAsync(schedule);
    }

    public Task UpdateAsync(Schedule schedule)
    {
        _context.Schedules.Update(schedule);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int scheduleId)
    {
        var schedule =
            await _context.Schedules
                .FirstOrDefaultAsync(schedule =>
                    schedule.ScheduleId == scheduleId);

        if (schedule is not null)
        {
            _context.Schedules.Remove(schedule);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}