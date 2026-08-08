using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.BusType;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusTypesController : ControllerBase
{
    private readonly IBusTypeService _busTypeService;

    public BusTypesController(
        IBusTypeService busTypeService)
    {
        _busTypeService = busTypeService;
    }

    // GET: /api/BusTypes
    // Any authenticated user can view Bus Types.
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<BusTypeDto>>> GetAll()
    {
        var busTypes =
            await _busTypeService.GetAllAsync();

        return Ok(busTypes);
    }

    // GET: /api/BusTypes/1
    // Any authenticated user can view a Bus Type.
    [HttpGet("{busTypeId:int}")]
    public async Task<ActionResult<BusTypeDto>> GetById(
        int busTypeId)
    {
        if (busTypeId <= 0)
        {
            return BadRequest(new
            {
                message =
                    "Bus type ID must be greater than zero."
            });
        }

        var busType =
            await _busTypeService.GetByIdAsync(
                busTypeId);

        if (busType is null)
        {
            return NotFound(new
            {
                message =
                    $"Bus type with ID {busTypeId} was not found."
            });
        }

        return Ok(busType);
    }

    // POST: /api/BusTypes
    // Both Admin and BusOperator can create a Bus Type.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<BusTypeDto>> Create(
        [FromBody] CreateBusType dto)
    {
        try
        {
            var busType =
                await _busTypeService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    busTypeId = busType.BusTypeId
                },
                busType);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // PUT: /api/BusTypes/1
    // Both Admin and BusOperator can update a Bus Type.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPut("{busTypeId:int}")]
    public async Task<ActionResult<BusTypeDto>> Update(
        int busTypeId,
        [FromBody] UpdateBusTypeDto dto)
    {
        try
        {
            var busType =
                await _busTypeService.UpdateAsync(
                    busTypeId,
                    dto);

            return Ok(busType);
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

    // DELETE: /api/BusTypes/1
    // Both Admin and BusOperator can delete a Bus Type.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpDelete("{busTypeId:int}")]
    public async Task<IActionResult> Delete(
        int busTypeId)
    {
        try
        {
            await _busTypeService.DeleteAsync(
                busTypeId);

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
                    "This bus type cannot be deleted " +
                    "because one or more buses are using it."
            });
        }
    }
}