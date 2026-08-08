using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.BusOperator;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = RoleNames.BusOperator)]
public class BusOperatorsController : ControllerBase
{
    private readonly IBusOperatorService
        _busOperatorService;

    public BusOperatorsController(
        IBusOperatorService busOperatorService)
    {
        _busOperatorService = busOperatorService;
    }

    // GET: /api/BusOperators/my-profile
    [HttpGet("my-profile")]
    public async Task<ActionResult<BusOperatorDto>>
        GetMyProfile()
    {
        var userId = GetCurrentUserId();

        var busOperator =
            await _busOperatorService
                .GetMyProfileAsync(userId);

        if (busOperator is null)
        {
            return NotFound(new
            {
                message =
                    "Bus Operator profile was not found."
            });
        }

        return Ok(busOperator);
    }

    // POST: /api/BusOperators/my-profile
    [HttpPost("my-profile")]
    public async Task<ActionResult<BusOperatorDto>>
        CreateMyProfile(
            [FromBody] CreateBusOperatorDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();

            var busOperator =
                await _busOperatorService
                    .CreateMyProfileAsync(
                        userId,
                        dto);

            return StatusCode(
                StatusCodes.Status201Created,
                busOperator);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // PUT: /api/BusOperators/my-profile
    [HttpPut("my-profile")]
    public async Task<ActionResult<BusOperatorDto>>
        UpdateMyProfile(
            [FromBody] UpdateBusOperatorDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();

            var busOperator =
                await _busOperatorService
                    .UpdateMyProfileAsync(
                        userId,
                        dto);

            return Ok(busOperator);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }

    // DELETE: /api/BusOperators/my-profile
    [HttpDelete("my-profile")]
    public async Task<IActionResult>
        DeleteMyProfile()
    {
        try
        {
            var userId = GetCurrentUserId();

            await _busOperatorService
                .DeleteMyProfileAsync(userId);

            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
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
                "The authenticated user ID is missing or invalid.");
        }

        return userId;
    }
}