using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class CancellationRepository
    : ICancellationRepository
{
    private readonly ApplicationDbContext _context;

    public CancellationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cancellation>>
        GetAllAsync()
    {
        return await _context.Cancellations
            .AsNoTracking()
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.User)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .OrderByDescending(cancellation =>
                cancellation.CancellationDate)
            .ToListAsync();
    }

    public async Task<Cancellation?> GetByIdAsync(
        int cancellationId)
    {
        return await _context.Cancellations
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.BookingSeats)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Payments)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.User)
            .FirstOrDefaultAsync(cancellation =>
                cancellation.CancellationId ==
                cancellationId);
    }

    public async Task<Cancellation?>
        GetByBookingIdAsync(
            int bookingId)
    {
        return await _context.Cancellations
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.BookingSeats)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Payments)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .FirstOrDefaultAsync(cancellation =>
                cancellation.BookingId ==
                bookingId);
    }

    public async Task<Cancellation?>
        GetByTransactionIdAsync(
            string transactionId)
    {
        var normalizedTransactionId =
            transactionId.Trim();

        return await _context.Cancellations
            .FirstOrDefaultAsync(cancellation =>
                cancellation.TransactionId ==
                normalizedTransactionId);
    }

    public async Task<IEnumerable<Cancellation>>
        GetByUserIdAsync(
            int userId)
    {
        return await _context.Cancellations
            .AsNoTracking()
            .Include(cancellation =>
                cancellation.Booking)
            .Where(cancellation =>
                cancellation.Booking.UserId ==
                userId)
            .OrderByDescending(cancellation =>
                cancellation.CancellationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cancellation>>
        GetByOperatorIdAsync(
            int operatorId)
    {
        return await _context.Cancellations
            .AsNoTracking()
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.User)
            .Include(cancellation =>
                cancellation.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .Where(cancellation =>
                cancellation.Booking
                    .Schedule
                    .Bus
                    .OperatorId == operatorId)
            .OrderByDescending(cancellation =>
                cancellation.CancellationDate)
            .ToListAsync();
    }

    public async Task AddAsync(
        Cancellation cancellation)
    {
        await _context.Cancellations.AddAsync(
            cancellation);
    }

    public Task UpdateAsync(
        Cancellation cancellation)
    {
        _context.Cancellations.Update(
            cancellation);

        return Task.CompletedTask;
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