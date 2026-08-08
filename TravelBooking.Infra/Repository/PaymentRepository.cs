using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class PaymentRepository
    : IPaymentRepository
{
    private readonly ApplicationDbContext _context;

    public PaymentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Payment>>
        GetAllAsync()
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(payment => payment.Booking)
                .ThenInclude(booking => booking.User)
            .OrderByDescending(payment =>
                payment.PaymentDate)
            .ToListAsync();
    }

    public async Task<Payment?> GetByIdAsync(
        int paymentId)
    {
        return await _context.Payments
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.BookingSeats)
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .FirstOrDefaultAsync(payment =>
                payment.PaymentId == paymentId);
    }

    public async Task<Payment?> GetByBookingIdAsync(
        int bookingId)
    {
        return await _context.Payments
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.BookingSeats)
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .FirstOrDefaultAsync(payment =>
                payment.BookingId == bookingId);
    }

    public async Task<IEnumerable<Payment>>
        GetByUserIdAsync(
            int userId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(payment => payment.Booking)
            .Where(payment =>
                payment.Booking.UserId == userId)
            .OrderByDescending(payment =>
                payment.PaymentDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Payment>>
        GetByOperatorIdAsync(
            int operatorId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.User)
            .Include(payment => payment.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .Where(payment =>
                payment.Booking
                    .Schedule
                    .Bus
                    .OperatorId == operatorId)
            .OrderByDescending(payment =>
                payment.PaymentDate)
            .ToListAsync();
    }

    public async Task AddAsync(
        Payment payment)
    {
        await _context.Payments.AddAsync(
            payment);
    }

    public Task UpdateAsync(
        Payment payment)
    {
        _context.Payments.Update(payment);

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