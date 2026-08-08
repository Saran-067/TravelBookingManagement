using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(booking => booking.BookingSeats)
            .Include(booking => booking.User)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Bus)
                    .ThenInclude(bus => bus.Operator)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route => route.SourceCity)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route =>
                        route.DestinationCity)
            .OrderByDescending(booking =>
                booking.BookingDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>>
        GetByUserIdAsync(int userId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(booking => booking.BookingSeats)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Bus)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route => route.SourceCity)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route =>
                        route.DestinationCity)
            .Where(booking =>
                booking.UserId == userId)
            .OrderByDescending(booking =>
                booking.BookingDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>>
        GetByOperatorIdAsync(int operatorId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(booking => booking.BookingSeats)
            .Include(booking => booking.User)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Bus)
            .Where(booking =>
                booking.Schedule.Bus.OperatorId ==
                operatorId)
            .OrderByDescending(booking =>
                booking.BookingDate)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(
        int bookingId)
    {
        return await _context.Bookings
            .Include(booking => booking.BookingSeats)
            .Include(booking => booking.User)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Bus)
                    .ThenInclude(bus => bus.Operator)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route => route.SourceCity)
            .Include(booking => booking.Schedule)
                .ThenInclude(schedule => schedule.Route)
                    .ThenInclude(route =>
                        route.DestinationCity)
            .FirstOrDefaultAsync(booking =>
                booking.BookingId == bookingId);
    }

    //public async Task<Booking?>
    //    GetByIdAndUserIdAsync(
    //        int bookingId,
    //        int userId)
    //{
    //    return await _context.Bookings
    //        .Include(booking => booking.BookingSeats)
    //        .Include(booking => booking.Schedule)
    //            .ThenInclude(schedule => schedule.Bus)
    //        .FirstOrDefaultAsync(booking =>
    //            booking.BookingId == bookingId &&
    //            booking.UserId == userId);
    //}
    public async Task<Booking?> GetByIdAndUserIdAsync(
    int bookingId,
    int userId)
    {
        return await _context.Bookings
            .Include(booking =>
                booking.Payments)
            .Include(booking =>
                booking.BookingSeats)
            .Include(booking =>
                booking.Schedule)
                .ThenInclude(schedule =>
                    schedule.Bus)
            .FirstOrDefaultAsync(booking =>
                booking.BookingId == bookingId &&
                booking.UserId == userId);
    }

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
    }

    public async Task AddBookingSeatAsync(
        BookingSeat bookingSeat)
    {
        await _context.BookingSeats.AddAsync(
            bookingSeat);
    }

    public Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);

        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int bookingId)
    {
        var booking =
            await _context.Bookings
                .FirstOrDefaultAsync(booking =>
                    booking.BookingId == bookingId);

        if (booking is not null)
        {
            _context.Bookings.Remove(booking);
        }
    }

    public async Task<IDbContextTransaction>
        BeginTransactionAsync()
    {
        return await _context.Database
            .BeginTransactionAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}