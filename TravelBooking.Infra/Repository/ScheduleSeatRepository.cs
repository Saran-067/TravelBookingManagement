
using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class ScheduleSeatRepository
    : IScheduleSeatRepository
{
    private readonly ApplicationDbContext _context;

    public ScheduleSeatRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ScheduleSeat>>
        GetAllAsync()
    {
        return await _context.ScheduleSeats
            .AsNoTracking()
            .Include(scheduleSeat =>
                scheduleSeat.Schedule)
                .ThenInclude(schedule =>
                    schedule.Bus)
            .Include(scheduleSeat =>
                scheduleSeat.Seat)
            .OrderBy(scheduleSeat =>
                scheduleSeat.ScheduleId)
            .ThenBy(scheduleSeat =>
                scheduleSeat.SeatNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<ScheduleSeat>>
        GetByScheduleIdAsync(
            int scheduleId)
    {
        return await _context.ScheduleSeats
            .AsNoTracking()
            .Include(scheduleSeat =>
                scheduleSeat.Schedule)
                .ThenInclude(schedule =>
                    schedule.Bus)
            .Include(scheduleSeat =>
                scheduleSeat.Seat)
            .Where(scheduleSeat =>
                scheduleSeat.ScheduleId ==
                scheduleId)
            .OrderBy(scheduleSeat =>
                scheduleSeat.SeatNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<ScheduleSeat>>
        GetAvailableByScheduleIdAsync(
            int scheduleId)
    {
        return await _context.ScheduleSeats
            .AsNoTracking()
            .Where(scheduleSeat =>
                scheduleSeat.ScheduleId ==
                    scheduleId &&
                scheduleSeat.SeatStatus ==
                    "Available")
            .OrderBy(scheduleSeat =>
                scheduleSeat.SeatNumber)
            .ToListAsync();
    }

    public async Task<ScheduleSeat?> GetByIdAsync(
        int scheduleId,
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        return await _context.ScheduleSeats
            .Include(scheduleSeat =>
                scheduleSeat.Schedule)
                .ThenInclude(schedule =>
                    schedule.Bus)
            .Include(scheduleSeat =>
                scheduleSeat.Seat)
            .FirstOrDefaultAsync(scheduleSeat =>
                scheduleSeat.ScheduleId ==
                    scheduleId &&
                scheduleSeat.BusId == busId &&
                scheduleSeat.SeatNumber ==
                    normalizedSeatNumber);
    }

    public async Task<List<ScheduleSeat>>
        GetSelectedSeatsAsync(
            int scheduleId,
            int busId,
            IEnumerable<string> seatNumbers)
    {
        var normalizedSeatNumbers =
            seatNumbers
                .Select(NormalizeSeatNumber)
                .Distinct()
                .ToList();

        return await _context.ScheduleSeats
            .Where(scheduleSeat =>
                scheduleSeat.ScheduleId ==
                    scheduleId &&
                scheduleSeat.BusId == busId &&
                normalizedSeatNumbers.Contains(
                    scheduleSeat.SeatNumber))
            .ToListAsync();
    }

    public async Task<bool> HasBookingsAsync(
        int scheduleId,
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        return await _context.BookingSeats
            .AnyAsync(bookingSeat =>
                bookingSeat.ScheduleId ==
                    scheduleId &&
                bookingSeat.BusId == busId &&
                bookingSeat.SeatNumber ==
                    normalizedSeatNumber);
    }

    public async Task AddAsync(
        ScheduleSeat scheduleSeat)
    {
        await _context.ScheduleSeats.AddAsync(
            scheduleSeat);
    }

    public async Task AddRangeAsync(
        IEnumerable<ScheduleSeat> scheduleSeats)
    {
        await _context.ScheduleSeats
            .AddRangeAsync(scheduleSeats);
    }

    public Task UpdateAsync(
        ScheduleSeat scheduleSeat)
    {
        _context.ScheduleSeats.Update(
            scheduleSeat);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(
        int scheduleId,
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var scheduleSeat =
            await _context.ScheduleSeats
                .FirstOrDefaultAsync(seat =>
                    seat.ScheduleId ==
                        scheduleId &&
                    seat.BusId == busId &&
                    seat.SeatNumber ==
                        normalizedSeatNumber);

        if (scheduleSeat is not null)
        {
            _context.ScheduleSeats.Remove(
                scheduleSeat);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    private static string NormalizeSeatNumber(
        string seatNumber)
    {
        return seatNumber
            .Trim()
            .ToUpperInvariant();
    }
}