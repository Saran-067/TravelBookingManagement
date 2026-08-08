using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Booking;
using TravelBooking.Core.Interface;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService
        _bookingService;

    public BookingsController(
        IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // GET: /api/Bookings
    // Admin views all bookings.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<BookingDto>>>
        GetAll()
    {
        var bookings =
            await _bookingService.GetAllAsync();

        return Ok(bookings);
    }

    // GET: /api/Bookings/5
    // Admin views any booking.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("{bookingId:int}")]
    public async Task<ActionResult<BookingDto>>
        GetById(int bookingId)
    {
        try
        {
            var booking =
                await _bookingService.GetByIdAsync(
                    bookingId);

            if (booking is null)
            {
                return NotFound(new
                {
                    message =
                        $"Booking with ID {bookingId} " +
                        "was not found."
                });
            }

            return Ok(booking);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // GET: /api/Bookings/my-bookings
    //
    // Customer and BusOperator can view
    // bookings created using their own UserId.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("my-bookings")]
    public async Task<
        ActionResult<IEnumerable<BookingDto>>>
        GetMyBookings()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var bookings =
                await _bookingService
                    .GetMyBookingsAsync(
                        currentUserId);

            return Ok(bookings);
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

    // GET: /api/Bookings/my-bookings/5
    //
    // Customer and BusOperator can view only
    // a booking created with their own UserId.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("my-bookings/{bookingId:int}")]
    public async Task<ActionResult<BookingDto>>
        GetMyBookingById(int bookingId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var booking =
                await _bookingService
                    .GetMyBookingByIdAsync(
                        currentUserId,
                        bookingId);

            if (booking is null)
            {
                return NotFound(new
                {
                    message =
                        $"Booking with ID {bookingId} " +
                        "was not found for this user."
                });
            }

            return Ok(booking);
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

    // GET: /api/Bookings/operator-bookings
    //
    // BusOperator views bookings associated
    // with schedules using the operator's buses.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("operator-bookings")]
    public async Task<
        ActionResult<IEnumerable<BookingDto>>>
        GetOperatorBookings()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var bookings =
                await _bookingService
                    .GetOperatorBookingsAsync(
                        currentUserId);

            return Ok(bookings);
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

    // POST: /api/Bookings
    //
    // Customer or BusOperator books a ticket.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<BookingDto>>
        Create(
            [FromBody] CreateBookingDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var booking =
                await _bookingService.CreateAsync(
                    currentUserId,
                    dto);

            return CreatedAtAction(
                nameof(GetMyBookingById),
                new
                {
                    bookingId =
                        booking.BookingId
                },
                booking);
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

    // PUT: /api/Bookings/5/status
    //
    // Admin updates booking status.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{bookingId:int}/status")]
    public async Task<ActionResult<BookingDto>>
        UpdateStatus(
            int bookingId,
            [FromBody] UpdateBookingDto dto)
    {
        try
        {
            var booking =
                await _bookingService
                    .UpdateStatusAsync(
                        bookingId,
                        dto);

            return Ok(booking);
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