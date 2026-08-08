using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class SeatRepository : ISeatRepository
{
    private readonly ApplicationDbContext _context;

    public SeatRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Seat>> GetAllAsync()
    {
        return await _context.Seats
            .AsNoTracking()
            .Include(seat => seat.Bus)
                .ThenInclude(bus => bus.Operator)
            .OrderBy(seat => seat.BusId)
            .ThenBy(seat => seat.SeatNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Seat>>
        GetByBusIdAsync(int busId)
    {
        return await _context.Seats
            .AsNoTracking()
            .Include(seat => seat.Bus)
                .ThenInclude(bus => bus.Operator)
            .Where(seat => seat.BusId == busId)
            .OrderBy(seat => seat.SeatNumber)
            .ToListAsync();
    }

    public async Task<Seat?> GetByIdAsync(
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        return await _context.Seats
            .Include(seat => seat.Bus)
                .ThenInclude(bus => bus.Operator)
            .FirstOrDefaultAsync(seat =>
                seat.BusId == busId &&
                seat.SeatNumber == normalizedSeatNumber);
    }

    public async Task<bool> IsSeatUsedInBookingAsync(
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        return await _context.BookingSeats
            .AnyAsync(bookingSeat =>
                bookingSeat.BusId == busId &&
                bookingSeat.SeatNumber ==
                    normalizedSeatNumber);
    }

    public async Task AddAsync(Seat seat)
    {
        await _context.Seats.AddAsync(seat);
    }

    public Task UpdateAsync(Seat seat)
    {
        _context.Seats.Update(seat);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(
        int busId,
        string seatNumber)
    {
        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var seat = await _context.Seats
            .FirstOrDefaultAsync(seat =>
                seat.BusId == busId &&
                seat.SeatNumber == normalizedSeatNumber);

        if (seat is not null)
        {
            _context.Seats.Remove(seat);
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