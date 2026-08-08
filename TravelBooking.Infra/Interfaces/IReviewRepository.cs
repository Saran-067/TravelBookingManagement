using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IReviewRepository
{
    Task<IEnumerable<Review>> GetAllAsync();

    Task<Review?> GetByIdAsync(
        int reviewId);

    Task<Review?> GetByBookingIdAsync(
        int bookingId);

    Task<Review?> GetByIdAndUserIdAsync(
        int reviewId,
        int userId);

    Task<IEnumerable<Review>> GetByUserIdAsync(
        int userId);

    Task<IEnumerable<Review>> GetByOperatorIdAsync(
        int operatorId);

    Task AddAsync(Review review);

    Task UpdateAsync(Review review);

    Task DeleteAsync(Review review);

    Task SaveChangesAsync();
}