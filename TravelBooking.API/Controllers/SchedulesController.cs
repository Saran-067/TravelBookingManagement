using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Schedule;
using TravelBooking.Core.Interface;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService
        _scheduleService;

    public SchedulesController(
        IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    // GET: /api/Schedules
    //
    // Admin, Customer and BusOperator can view schedules.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<ScheduleDto>>> GetAll()
    {
        var schedules =
            await _scheduleService.GetAllAsync();

        return Ok(schedules);
    }

    // GET: /api/Schedules/1
    //
    // Admin, Customer and BusOperator can view a schedule.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator)]
    [HttpGet("{scheduleId:int}")]
    public async Task<ActionResult<ScheduleDto>> GetById(
        int scheduleId)
    {
        if (scheduleId <= 0)
        {
            return BadRequest(new
            {
                message =
                    "Schedule ID must be greater than zero."
            });
        }

        var schedule =
            await _scheduleService.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            return NotFound(new
            {
                message =
                    $"Schedule with ID {scheduleId} " +
                    "was not found."
            });
        }

        return Ok(schedule);
    }

    // GET: /api/Schedules/my-schedules
    //
    // BusOperator sees schedules only for their buses.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpGet("my-schedules")]
    public async Task<
        ActionResult<IEnumerable<ScheduleDto>>>
        GetMySchedules()
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var schedules =
                await _scheduleService
                    .GetMySchedulesAsync(
                        currentUserId);

            return Ok(schedules);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }

    // POST: /api/Schedules
    //
    // BusOperator can create a schedule only
    // for an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<ScheduleDto>> Create(
        [FromBody] CreateScheduleDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var schedule =
                await _scheduleService.CreateAsync(
                    currentUserId,
                    dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    scheduleId =
                        schedule.ScheduleId
                },
                schedule);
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

    // PUT: /api/Schedules/1
    //
    // BusOperator can update only schedules
    // belonging to an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPut("{scheduleId:int}")]
    public async Task<ActionResult<ScheduleDto>> Update(
        int scheduleId,
        [FromBody] UpdateScheduleDto dto)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            var schedule =
                await _scheduleService.UpdateAsync(
                    currentUserId,
                    scheduleId,
                    dto);

            return Ok(schedule);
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

    // DELETE: /api/Schedules/1
    //
    // BusOperator can delete only schedules
    // belonging to an owned bus.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpDelete("{scheduleId:int}")]
    public async Task<IActionResult> Delete(
        int scheduleId)
    {
        try
        {
            var currentUserId =
                GetCurrentUserId();

            await _scheduleService.DeleteAsync(
                currentUserId,
                scheduleId);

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
                    "This schedule cannot be deleted " +
                    "because one or more bookings use it."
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