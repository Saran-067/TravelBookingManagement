using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Seat;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SeatsController : ControllerBase
{
    private readonly ISeatService _seatService;

    public SeatsController(
        ISeatService seatService)
    {
        _seatService = seatService;
    }

    // GET: /api/Seats
    //
    // Admin, Customer and BusOperator can view seats.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<SeatDto>>> GetAll()
    {
        var seats =
            await _seatService.GetAllAsync();

        return Ok(seats);
    }

    // GET: /api/Seats/bus/5
    //
    // Admin, Customer and BusOperator can view
    // seats for a specific bus.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("bus/{busId:int}")]
    public async Task<
        ActionResult<IEnumerable<SeatDto>>>
        GetByBusId(int busId)
    {
        try
        {
            var seats =
                await _seatService.GetByBusIdAsync(
                    busId);

            return Ok(seats);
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
    }

    // GET: /api/Seats/bus/5/A1
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("bus/{busId:int}/{seatNumber}")]
    public async Task<ActionResult<SeatDto>> GetById(
        int busId,
        string seatNumber)
    {
        try
        {
            var seat =
                await _seatService.GetByIdAsync(
                    busId,
                    seatNumber);

            if (seat is null)
            {
                return NotFound(new
                {
                    message =
                        $"Seat '{seatNumber}' was not " +
                        $"found for bus ID {busId}."
                });
            }

            return Ok(seat);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // GET: /api/Seats/my-buses/5
    //
    // BusOperator can view seats only for an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("my-buses/{busId:int}")]
    public async Task<
        ActionResult<IEnumerable<SeatDto>>>
        GetMyBusSeats(int busId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var seats =
                await _seatService
                    .GetMyBusSeatsAsync(
                        currentUserId,
                        busId);

            return Ok(seats);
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

    // POST: /api/Seats
    //
    // BusOperator can add a seat only to an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<SeatDto>> Create(
        [FromBody] CreateSeatDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var seat =
                await _seatService.CreateAsync(
                    currentUserId,
                    dto);

            return StatusCode(
                StatusCodes.Status201Created,
                seat);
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

    // PUT: /api/Seats/bus/5/A1
    //
    // BusOperator can update a seat only for an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("bus/{busId:int}/{seatNumber}")]
    public async Task<ActionResult<SeatDto>> Update(
        int busId,
        string seatNumber,
        [FromBody] UpdateSeatDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var seat =
                await _seatService.UpdateAsync(
                    currentUserId,
                    busId,
                    seatNumber,
                    dto);

            return Ok(seat);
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

    // DELETE: /api/Seats/bus/5/A1
    //
    // BusOperator can delete a seat only for an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpDelete("bus/{busId:int}/{seatNumber}")]
    public async Task<IActionResult> Delete(
        int busId,
        string seatNumber)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            await _seatService.DeleteAsync(
                currentUserId,
                busId,
                seatNumber);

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