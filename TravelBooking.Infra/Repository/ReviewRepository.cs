using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Repository;

public class ReviewRepository : IReviewRepository
{
    private readonly ApplicationDbContext _context;

    public ReviewRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Review>>
        GetAllAsync()
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Include(review => review.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .OrderByDescending(review =>
                review.ReviewDate)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdAsync(
        int reviewId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Include(review => review.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .FirstOrDefaultAsync(review =>
                review.ReviewId == reviewId);
    }

    public async Task<Review?> GetByBookingIdAsync(
        int bookingId)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(review =>
                review.BookingId == bookingId);
    }

    public async Task<Review?>
        GetByIdAndUserIdAsync(
            int reviewId,
            int userId)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(review =>
                review.ReviewId == reviewId &&
                review.UserId == userId);
    }

    public async Task<IEnumerable<Review>>
        GetByUserIdAsync(
            int userId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(review => review.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
            .Where(review =>
                review.UserId == userId)
            .OrderByDescending(review =>
                review.ReviewDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Review>>
        GetByOperatorIdAsync(
            int operatorId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .Include(review => review.Booking)
                .ThenInclude(booking =>
                    booking.Schedule)
                    .ThenInclude(schedule =>
                        schedule.Bus)
            .Where(review =>
                review.Booking
                    .Schedule
                    .Bus
                    .OperatorId == operatorId)
            .OrderByDescending(review =>
                review.ReviewDate)
            .ToListAsync();
    }

    public async Task AddAsync(
        Review review)
    {
        await _context.Reviews.AddAsync(
            review);
    }

    public Task UpdateAsync(
        Review review)
    {
        _context.Reviews.Update(review);

        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        Review review)
    {
        _context.Reviews.Remove(review);

        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}