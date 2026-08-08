using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;

using TravelBooking.Core.DTO.ScheduleSeats;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ScheduleSeatsController
    : ControllerBase
{
    private readonly IScheduleSeatService
        _scheduleSeatService;

    public ScheduleSeatsController(
        IScheduleSeatService
            scheduleSeatService)
    {
        _scheduleSeatService =
            scheduleSeatService;
    }

    // GET: /api/ScheduleSeats
    //
    // Admin views all schedule seats.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<ScheduleSeatDto>>>
        GetAll()
    {
        var scheduleSeats =
            await _scheduleSeatService
                .GetAllAsync();

        return Ok(scheduleSeats);
    }

    // GET: /api/ScheduleSeats/schedule/5
    //
    // Admin, Customer and BusOperator can view
    // all seats for a schedule.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("schedule/{scheduleId:int}")]
    public async Task<
        ActionResult<IEnumerable<ScheduleSeatDto>>>
        GetByScheduleId(int scheduleId)
    {
        try
        {
            var scheduleSeats =
                await _scheduleSeatService
                    .GetByScheduleIdAsync(
                        scheduleId);

            return Ok(scheduleSeats);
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

    // GET:
    // /api/ScheduleSeats/schedule/5/available
    //
    // Customer and BusOperator can view
    // available seats before booking.
    [Authorize(
        Roles =
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet(
        "schedule/{scheduleId:int}/available")]
    public async Task<
        ActionResult<IEnumerable<ScheduleSeatDto>>>
        GetAvailable(int scheduleId)
    {
        try
        {
            var scheduleSeats =
                await _scheduleSeatService
                    .GetAvailableByScheduleIdAsync(
                        scheduleId);

            return Ok(scheduleSeats);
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

    // GET:
    // /api/ScheduleSeats/schedule/5/bus/2/A1
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet(
        "schedule/{scheduleId:int}/bus/" +
        "{busId:int}/{seatNumber}")]
    public async Task<ActionResult<ScheduleSeatDto>>
        GetById(
            int scheduleId,
            int busId,
            string seatNumber)
    {
        try
        {
            var scheduleSeat =
                await _scheduleSeatService
                    .GetByIdAsync(
                        scheduleId,
                        busId,
                        seatNumber);

            if (scheduleSeat is null)
            {
                return NotFound(new
                {
                    message =
                        $"Schedule seat '{seatNumber}' " +
                        "was not found."
                });
            }

            return Ok(scheduleSeat);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // GET:
    // /api/ScheduleSeats/my-schedules/5
    //
    // BusOperator sees seats only for an owned
    // schedule.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("my-schedules/{scheduleId:int}")]
    public async Task<
        ActionResult<IEnumerable<ScheduleSeatDto>>>
        GetMyScheduleSeats(int scheduleId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var scheduleSeats =
                await _scheduleSeatService
                    .GetMyScheduleSeatsAsync(
                        currentUserId,
                        scheduleId);

            return Ok(scheduleSeats);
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

    // POST: /api/ScheduleSeats
    //
    // BusOperator creates one schedule seat for
    // an owned schedule.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<ScheduleSeatDto>>
        Create(
            [FromBody]
            CreateScheduleSeatDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var scheduleSeat =
                await _scheduleSeatService
                    .CreateAsync(
                        currentUserId,
                        dto);

            return StatusCode(
                StatusCodes.Status201Created,
                scheduleSeat);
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

    // POST:
    // /api/ScheduleSeats/schedule/5/create-from-bus
    //
    // Copies all master bus seats into the
    // selected schedule.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost(
        "schedule/{scheduleId:int}/create-from-bus")]
    public async Task<
        ActionResult<IEnumerable<ScheduleSeatDto>>>
        CreateFromBusSeats(int scheduleId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var scheduleSeats =
                await _scheduleSeatService
                    .CreateFromBusSeatsAsync(
                        currentUserId,
                        scheduleId);

            return StatusCode(
                StatusCodes.Status201Created,
                scheduleSeats);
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

    // PUT:
    // /api/ScheduleSeats/schedule/5/bus/2/A1
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut(
        "schedule/{scheduleId:int}/bus/" +
        "{busId:int}/{seatNumber}")]
    public async Task<ActionResult<ScheduleSeatDto>>
        Update(
            int scheduleId,
            int busId,
            string seatNumber,
            [FromBody]
            UpdateScheduleSeatDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var scheduleSeat =
                await _scheduleSeatService
                    .UpdateAsync(
                        currentUserId,
                        scheduleId,
                        busId,
                        seatNumber,
                        dto);

            return Ok(scheduleSeat);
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

    // DELETE:
    // /api/ScheduleSeats/schedule/5/bus/2/A1
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpDelete(
        "schedule/{scheduleId:int}/bus/" +
        "{busId:int}/{seatNumber}")]
    public async Task<IActionResult> Delete(
        int scheduleId,
        int busId,
        string seatNumber)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            await _scheduleSeatService.DeleteAsync(
                currentUserId,
                scheduleId,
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