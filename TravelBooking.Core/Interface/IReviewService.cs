using TravelBooking.Core.DTO.Review;

namespace TravelBooking.Core.Interface;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>> GetAllAsync();

    Task<ReviewDto?> GetByIdAsync(
        int reviewId);

    Task<IEnumerable<ReviewDto>>
        GetMyReviewsAsync(
            int currentUserId);

    Task<IEnumerable<ReviewDto>>
        GetOperatorReviewsAsync(
            int currentUserId);

    Task<ReviewDto> CreateAsync(
        int currentUserId,
        CreateReviewDto dto);

    Task<ReviewDto> UpdateAsync(
        int currentUserId,
        int reviewId,
        UpdateReviewDto dto);

    Task DeleteAsync(
        int currentUserId,
        int reviewId);
}