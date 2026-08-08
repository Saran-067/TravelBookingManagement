using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.City;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CitiesController : ControllerBase
{
    private readonly ICityService _cityService;

    public CitiesController(
        ICityService cityService)
    {
        _cityService = cityService;
    }

    // GET: /api/Cities
    [HttpGet]
    public async Task<
        ActionResult<IEnumerable<CityDto>>> GetAll()
    {
        var cities =
            await _cityService.GetAllAsync();

        return Ok(cities);
    }

    // GET: /api/Cities/5
    [HttpGet("{cityId:int}")]
    public async Task<ActionResult<CityDto>> GetById(
        int cityId)
    {
        if (cityId <= 0)
        {
            return BadRequest(new
            {
                message =
                    "City ID must be greater than zero."
            });
        }

        var city =
            await _cityService.GetByIdAsync(cityId);

        if (city is null)
        {
            return NotFound(new
            {
                message =
                    $"City with ID {cityId} was not found."
            });
        }

        return Ok(city);
    }

    // POST: /api/Cities
    // Both Admin and BusOperator can add a city.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPost]
    public async Task<ActionResult<CityDto>> Create(
        [FromBody] CreateCityDto dto)
    {
        try
        {
            var city =
                await _cityService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    cityId = city.CityId
                },
                city);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // PUT: /api/Cities/5
    // Both Admin and BusOperator can update a city.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpPut("{cityId:int}")]
    public async Task<ActionResult<CityDto>> Update(
        int cityId,
        [FromBody] UpdateCityDto dto)
    {
        try
        {
            var city =
                await _cityService.UpdateAsync(
                    cityId,
                    dto);

            return Ok(city);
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

    // DELETE: /api/Cities/5
    // Both Admin and BusOperator can delete a city.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpDelete("{cityId:int}")]
    public async Task<IActionResult> Delete(
        int cityId)
    {
        try
        {
            await _cityService.DeleteAsync(cityId);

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
    }
}