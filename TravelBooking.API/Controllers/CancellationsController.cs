using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Cancellation;
using TravelBooking.Core.Interface;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CancellationsController : ControllerBase
{
    private readonly ICancellationService
        _cancellationService;

    public CancellationsController(
        ICancellationService cancellationService)
    {
        _cancellationService =
            cancellationService;
    }

    // GET: /api/Cancellations
    //
    // Admin views all cancellation records.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<CancellationDto>>> GetAll()
    {
        var cancellations =
            await _cancellationService.GetAllAsync();

        return Ok(cancellations);
    }

    // GET: /api/Cancellations/1
    //
    // Admin views one cancellation record.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("{cancellationId:int}")]
    public async Task<ActionResult<CancellationDto>> GetById(
        int cancellationId)
    {
        try
        {
            var cancellation =
                await _cancellationService.GetByIdAsync(
                    cancellationId);

            if (cancellation is null)
            {
                return NotFound(new
                {
                    message =
                        $"Cancellation with ID " +
                        $"{cancellationId} was not found."
                });
            }

            return Ok(cancellation);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // GET: /api/Cancellations/my-cancellations
    //
    // Customer or BusOperator views cancellation
    // requests for bookings created using their UserId.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("my-cancellations")]
    public async Task<
        ActionResult<IEnumerable<CancellationDto>>>
        GetMyCancellations()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var cancellations =
                await _cancellationService
                    .GetMyCancellationsAsync(
                        currentUserId);

            return Ok(cancellations);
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

    // GET:
    // /api/Cancellations/operator-cancellations
    //
    // BusOperator views cancellation requests for
    // schedules that use buses owned by the operator.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("operator-cancellations")]
    public async Task<
        ActionResult<IEnumerable<CancellationDto>>>
        GetOperatorCancellations()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var cancellations =
                await _cancellationService
                    .GetOperatorCancellationsAsync(
                        currentUserId);

            return Ok(cancellations);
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

    // POST: /api/Cancellations/request
    //
    // Customer or BusOperator requests cancellation
    // for a personally owned confirmed booking.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpPost("request")]
    public async Task<ActionResult<CancellationDto>>
        RequestCancellation(
            [FromBody] CreateCancellationDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var cancellation =
                await _cancellationService.RequestAsync(
                    currentUserId,
                    dto);

            return StatusCode(
                StatusCodes.Status201Created,
                cancellation);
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

    // PUT: /api/Cancellations/1/approve
    //
    // BusOperator approves a cancellation request
    // associated with one of the operator's buses.
    //
    // Approval:
    // Cancellation.Status = Refunded
    // Booking.Status = Cancelled
    // ScheduleSeat.Status = Available
    // Original Payment.Status remains Success
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("{cancellationId:int}/approve")]
    public async Task<ActionResult<CancellationDto>>
        Approve(
            int cancellationId,
            [FromBody] ApproveCancellationDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var cancellation =
                await _cancellationService.ApproveAsync(
                    currentUserId,
                    cancellationId,
                    dto);

            return Ok(cancellation);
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

    // PUT: /api/Cancellations/1/reject
    //
    // BusOperator rejects a cancellation request.
    //
    // Rejection:
    // Cancellation.Status = Rejected
    // Booking.Status = Confirmed
    // ScheduleSeat.Status remains Booked
    // Payment.Status remains Success
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("{cancellationId:int}/reject")]
    public async Task<ActionResult<CancellationDto>>
        Reject(
            int cancellationId,
            [FromBody] RejectCancellationDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var cancellation =
                await _cancellationService.RejectAsync(
                    currentUserId,
                    cancellationId,
                    dto);

            return Ok(cancellation);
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
                "The authenticated user ID is " +
                "missing or invalid.");
        }

        return userId;
    }
}