using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Route;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoutesController : ControllerBase
{
    private readonly IRoutesService _routesService;

    public RoutesController(
        IRoutesService routesService)
    {
        _routesService = routesService;
    }

    // GET: /api/Routes
    // All authenticated users can view routes.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator + "," +
            RoleNames.Driver)]
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<RouteDto>>> GetAll()
    {
        var routes =
            await _routesService.GetAllAsync();

        return Ok(routes);
    }

    // GET: /api/Routes/1
    // All authenticated users can view a route.
    [Authorize(
        Roles =
            RoleNames.Admin + "," +
            RoleNames.Passenger + "," +
            RoleNames.BusOperator + "," +
            RoleNames.Driver)]
    [HttpGet("{routeId:int}")]
    public async Task<ActionResult<RouteDto>> GetById(
        int routeId)
    {
        if (routeId <= 0)
        {
            return BadRequest(new
            {
                message =
                    "Route ID must be greater than zero."
            });
        }

        var route =
            await _routesService.GetByIdAsync(
                routeId);

        if (route is null)
        {
            return NotFound(new
            {
                message =
                    $"Route with ID {routeId} was not found."
            });
        }

        return Ok(route);
    }

    // POST: /api/Routes
    // Both Admin and BusOperator can create routes.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<RouteDto>> Create(
        [FromBody] CreateRouteDto dto)
    {
        try
        {
            var route =
                await _routesService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    routeId = route.RouteId
                },
                route);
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

    // PUT: /api/Routes/1
    // Both Admin and BusOperator can update routes.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPut("{routeId:int}")]
    public async Task<ActionResult<RouteDto>> Update(
        int routeId,
        [FromBody] UpdateRouteDto dto)
    {
        try
        {
            var route =
                await _routesService.UpdateAsync(
                    routeId,
                    dto);

            return Ok(route);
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

    // DELETE: /api/Routes/1
    // Both Admin and BusOperator can delete routes.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpDelete("{routeId:int}")]
    public async Task<IActionResult> Delete(
        int routeId)
    {
        try
        {
            await _routesService.DeleteAsync(
                routeId);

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
        catch (InvalidOperationException)
        {
            return Conflict(new
            {
                message =
                    "This route cannot be deleted because " +
                    "one or more schedules are using it."
            });
        }
    }
}