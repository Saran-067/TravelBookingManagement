using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Bus;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusesController : ControllerBase
{
    private readonly IBusService _busService;

    public BusesController(
        IBusService busService)
    {
        _busService = busService;
    }

    // GET: /api/Buses
    //
    // Admin, Customer and BusOperator can view all buses.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<BusDto>>> GetAll()
    {
        var buses =
            await _busService.GetAllAsync();

        return Ok(buses);
    }

    // GET: /api/Buses/1
    //
    // Admin, Customer and BusOperator can view a bus.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("{busId:int}")]
    public async Task<ActionResult<BusDto>> GetById(
        int busId)
    {
        if (busId <= 0)
        {
            return BadRequest(new
            {
                message =
                    "Bus ID must be greater than zero."
            });
        }

        var bus =
            await _busService.GetByIdAsync(busId);

        if (bus is null)
        {
            return NotFound(new
            {
                message =
                    $"Bus with ID {busId} was not found."
            });
        }

        return Ok(bus);
    }

    // GET: /api/Buses/my-buses
    //
    // BusOperator sees only buses belonging to the
    // authenticated BusOperator profile.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("my-buses")]
    public async Task<
        ActionResult<IEnumerable<BusDto>>> GetMyBuses()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var buses =
                await _busService.GetMyBusesAsync(
                    currentUserId);

            return Ok(buses);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }

    // GET: /api/Buses/my-buses/1
    //
    // BusOperator can access only their own bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("my-buses/{busId:int}")]
    public async Task<ActionResult<BusDto>>
        GetMyBusById(int busId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var bus =
                await _busService.GetMyBusByIdAsync(
                    currentUserId,
                    busId);

            return Ok(bus);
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

    // POST: /api/Buses
    //
    // Only BusOperator can create a bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<BusDto>> Create(
        [FromBody] CreateBusDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var bus =
                await _busService.CreateAsync(
                    currentUserId,
                    dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    busId = bus.BusId
                },
                bus);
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

    // PUT: /api/Buses/1
    //
    // BusOperator can update only their own bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("{busId:int}")]
    public async Task<ActionResult<BusDto>> Update(
        int busId,
        [FromBody] UpdateBusDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var bus =
                await _busService.UpdateAsync(
                    currentUserId,
                    busId,
                    dto);

            return Ok(bus);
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

    // DELETE: /api/Buses/1
    //
    // BusOperator can delete only their own bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpDelete("{busId:int}")]
    public async Task<IActionResult> Delete(
        int busId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            await _busService.DeleteAsync(
                currentUserId,
                busId);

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
        catch (InvalidOperationException)
        {
            return Conflict(new
            {
                message =
                    "This bus cannot be deleted because " +
                    "it is used by schedules, seats, or bookings."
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