using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Review;
using TravelBooking.Core.Interface;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(
        IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // GET: /api/Reviews/my-reviews
    //
    // Only Passenger can view reviews personally created
    // using the authenticated UserId.
    [Authorize(Roles = RoleNames.Passenger)]
    [HttpGet("my-reviews")]
    public async Task<
        ActionResult<IEnumerable<ReviewDto>>>
        GetMyReviews()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var reviews =
                await _reviewService
                    .GetMyReviewsAsync(
                        currentUserId);

            return Ok(reviews);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // GET: /api/Reviews/operator-reviews
    //
    // BusOperator can only view reviews received
    // for bookings associated with owned buses.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("operator-reviews")]
    public async Task<
        ActionResult<IEnumerable<ReviewDto>>>
        GetOperatorReviews()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var reviews =
                await _reviewService
                    .GetOperatorReviewsAsync(
                        currentUserId);

            return Ok(reviews);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // POST: /api/Reviews
    //
    // Only Passenger can create a review.
    //
    // The booking must:
    // 1. Belong to the authenticated Passenger.
    // 2. Have BookingStatus = Completed.
    // 3. Not already have a review.
    [Authorize(Roles = RoleNames.Passenger)]
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(
        [FromBody] CreateReviewDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var review =
                await _reviewService.CreateAsync(
                    currentUserId,
                    dto);

            return StatusCode(
                StatusCodes.Status201Created,
                review);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // PUT: /api/Reviews/1
    //
    // Only Passenger can update a review.
    // The service verifies that the review belongs
    // to the authenticated Passenger.
    [Authorize(Roles = RoleNames.Passenger)]
    [HttpPut("{reviewId:int}")]
    public async Task<ActionResult<ReviewDto>> Update(
        int reviewId,
        [FromBody] UpdateReviewDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var review =
                await _reviewService.UpdateAsync(
                    currentUserId,
                    reviewId,
                    dto);

            return Ok(review);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // DELETE: /api/Reviews/1
    //
    // Only Passenger can delete a review.
    // The service verifies that the review belongs
    // to the authenticated Passenger.
    [Authorize(Roles = RoleNames.Passenger)]
    [HttpDelete("{reviewId:int}")]
    public async Task<IActionResult> Delete(
        int reviewId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            await _reviewService.DeleteAsync(
                currentUserId,
                reviewId);

            return NoContent();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    private int GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!int.TryParse(
                userIdValue,
                out var userId))
        {
            throw new UnauthorizedAccessException(
                "The authenticated User ID is " +
                "missing or invalid.");
        }

        return userId;
    }
}