using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.DTO;
using TravelBooking.Core.Exceptions;
using TravelBooking.Core.Interfaces;
using UnauthorizedAccessException = TravelBooking.Core.Exceptions.UnauthorizedAccessException;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(
        [FromBody] RegisterUserDto dto)
    {
        try
        {
            var response =
                await _authService.RegisterAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (DuplicateEmailException exception)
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

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginDto dto)
    {
        try
        {
            var response =
                await _authService.LoginAsync(dto);

            return Ok(response);
        }
        catch (InvalidCredentialsException exception)
        {
            return Unauthorized(new
            {
                message = exception.Message
            });
        }
        catch (UnauthorizedAccessException exception)
        {
            return Unauthorized(new
            {
                message = exception.Message
            });
        }
    }
}