using AutoMapper;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Review;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository
        _reviewRepository;

    private readonly IBookingRepository
        _bookingRepository;

    private readonly IUserRepository
        _userRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public ReviewService(
        IReviewRepository reviewRepository,
        IBookingRepository bookingRepository,
        IUserRepository userRepository,
        IBusOperatorRepository busOperatorRepository,
        IMapper mapper)
    {
        _reviewRepository =
            reviewRepository;

        _bookingRepository =
            bookingRepository;

        _userRepository =
            userRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<ReviewDto>>
        GetAllAsync()
    {
        var reviews =
            await _reviewRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<ReviewDto>>(
            reviews);
    }

    public async Task<ReviewDto?> GetByIdAsync(
        int reviewId)
    {
        ValidateReviewId(reviewId);

        var review =
            await _reviewRepository.GetByIdAsync(
                reviewId);

        return review is null
            ? null
            : _mapper.Map<ReviewDto>(review);
    }

    public async Task<IEnumerable<ReviewDto>>
        GetMyReviewsAsync(
            int currentUserId)
    {
        await EnsureReviewUserAsync(
            currentUserId);

        var reviews =
            await _reviewRepository
                .GetByUserIdAsync(
                    currentUserId);

        return _mapper.Map<IEnumerable<ReviewDto>>(
            reviews);
    }

    public async Task<IEnumerable<ReviewDto>>
        GetOperatorReviewsAsync(
            int currentUserId)
    {
        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var reviews =
            await _reviewRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<IEnumerable<ReviewDto>>(
            reviews);
    }

    public async Task<ReviewDto> CreateAsync(
        int currentUserId,
        CreateReviewDto dto)
    {
        await EnsureReviewUserAsync(
            currentUserId);

        var booking =
            await _bookingRepository
                .GetByIdAndUserIdAsync(
                    dto.BookingId,
                    currentUserId);

        if (booking is null)
        {
            throw new KeyNotFoundException(
                $"Booking with ID {dto.BookingId} " +
                "was not found for this user.");
        }

        /*
         * Normally a review should be created only
         * after the journey is completed.
         */
        if (!string.Equals(
                booking.BookingStatus,
                BookingStatuses.Completed,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A review can be submitted only for " +
                "a completed booking.");
        }

        var existingReview =
            await _reviewRepository
                .GetByBookingIdAsync(
                    booking.BookingId);

        if (existingReview is not null)
        {
            throw new InvalidOperationException(
                "A review already exists for this booking.");
        }

        var review = new Review
        {
            BookingId =
                booking.BookingId,

            // Ownership comes from the JWT.
            UserId =
                currentUserId,

            Rating =
                dto.Rating,

            Comments =
                NormalizeComments(
                    dto.Comments),

            ReviewDate =
                DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(
            review);

        await _reviewRepository
            .SaveChangesAsync();

        return _mapper.Map<ReviewDto>(
            review);
    }

    public async Task<ReviewDto> UpdateAsync(
        int currentUserId,
        int reviewId,
        UpdateReviewDto dto)
    {
        ValidateReviewId(reviewId);

        await EnsureReviewUserAsync(
            currentUserId);

        var review =
            await _reviewRepository
                .GetByIdAndUserIdAsync(
                    reviewId,
                    currentUserId);

        if (review is null)
        {
            throw new KeyNotFoundException(
                $"Review with ID {reviewId} " +
                "was not found for this user.");
        }

        review.Rating =
            dto.Rating;

        review.Comments =
            NormalizeComments(
                dto.Comments);

        /*
         * ReviewDate can represent the date of the
         * most recent review update.
         */
        review.ReviewDate =
            DateTime.UtcNow;

        await _reviewRepository.UpdateAsync(
            review);

        await _reviewRepository
            .SaveChangesAsync();

        return _mapper.Map<ReviewDto>(
            review);
    }

    public async Task DeleteAsync(
        int currentUserId,
        int reviewId)
    {
        ValidateReviewId(reviewId);

        await EnsureReviewUserAsync(
            currentUserId);

        var review =
            await _reviewRepository
                .GetByIdAndUserIdAsync(
                    reviewId,
                    currentUserId);

        if (review is null)
        {
            throw new KeyNotFoundException(
                $"Review with ID {reviewId} " +
                "was not found for this user.");
        }

        await _reviewRepository.DeleteAsync(
            review);

        await _reviewRepository
            .SaveChangesAsync();
    }

    private async Task EnsureReviewUserAsync(
        int currentUserId)
    {
        if (currentUserId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var user =
            await _userRepository.GetByIdAsync(
                currentUserId);

        if (user is null)
        {
            throw new KeyNotFoundException(
                "The authenticated user was not found.");
        }

        var canReview =
            user.RoleId == RoleIds.Passenger ||
            user.RoleId == RoleIds.BusOperator;

        if (!canReview)
        {
            throw new UnauthorizedAccessException(
                "Only Customers and Bus Operators can " +
                "review their own completed bookings.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "The user account is inactive.");
        }
    }

    private async Task<BusOperator>
        GetActiveBusOperatorAsync(
            int currentUserId)
    {
        if (currentUserId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(
                    currentUserId);

        if (busOperator is null)
        {
            throw new KeyNotFoundException(
                "Bus Operator profile was not found.");
        }

        if (!string.Equals(
                busOperator.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "The Bus Operator profile is inactive.");
        }

        return busOperator;
    }

    private static string? NormalizeComments(
        string? comments)
    {
        return string.IsNullOrWhiteSpace(comments)
            ? null
            : comments.Trim();
    }

    private static void ValidateReviewId(
        int reviewId)
    {
        if (reviewId <= 0)
        {
            throw new ArgumentException(
                "Review ID must be greater than zero.");
        }
    }
}