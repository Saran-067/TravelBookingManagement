using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.User;
using TravelBooking.Core.Exceptions;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using UnauthorizedAccessException = TravelBooking.Core.Exceptions.UnauthorizedAccessException;

namespace TravelBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Only Admin can view all users.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        var users =
            await _userService.GetAllAsync();

        return Ok(users);
    }

    // Admin and Bus Operator can view a user.
    [Authorize(
        Roles = RoleNames.Admin + "," + RoleNames.BusOperator)]
    [HttpGet("{userId:int}")]
    public async Task<ActionResult<UserDto>> GetById(
        int userId)
    {
        var user =
            await _userService.GetByIdAsync(userId);

        if (user is null)
        {
            return NotFound(new
            {
                message =
                    $"User with ID {userId} was not found."
            });
        }

        return Ok(user);
    }

    // POST: /api/Users/busoperators/create
    // Only Admin can create a Bus Operator.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("busoperators/create")]
    public async Task<ActionResult<UserDto>> CreateBusOperator(
        [FromBody] CreateUserDto dto)
    {
        try
        {
            var currentUserRole =
                User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrWhiteSpace(currentUserRole))
            {
                return Unauthorized(new
                {
                    message =
                        "The authenticated user's role is missing."
                });
            }

            // Do not trust the RoleId received from the client.
            // This endpoint always creates a Bus Operator.
            dto.RoleId = RoleIds.BusOperator;

            var createdUser =
                await _userService.CreateAsync(
                    dto,
                    currentUserRole);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    userId = createdUser.UserId
                },
                createdUser);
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

    // POST: /api/Users/driver/create
    // Only Bus Operator can create a Driver.
    [Authorize(Roles = RoleNames.BusOperator)]
    [HttpPost("driver/create")]
    public async Task<ActionResult<UserDto>> CreateDriver(
        [FromBody] CreateUserDto dto)
    {
        try
        {
            var currentUserRole =
                User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrWhiteSpace(currentUserRole))
            {
                return Unauthorized(new
                {
                    message =
                        "The authenticated user's role is missing."
                });
            }

            // Do not trust the RoleId received from the client.
            // This endpoint always creates a Driver.
            dto.RoleId = RoleIds.Driver;

            var createdUser =
                await _userService.CreateAsync(
                    dto,
                    currentUserRole);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    userId = createdUser.UserId
                },
                createdUser);
        }
        catch (DuplicateEmailException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (Core.Exceptions.UnauthorizedAccessException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = exception.Message
                });
        }
    }

    // Only Admin can update users.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{userId:int}")]
    public async Task<ActionResult<UserDto>> Update(
        int userId,
        [FromBody] UpdateUserDto dto)
    {
        try
        {
            var updatedUser =
                await _userService.UpdateAsync(
                    userId,
                    dto);

            return Ok(updatedUser);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
        catch (DuplicateEmailException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }

    // Only Admin can delete users.
    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{userId:int}")]
    public async Task<IActionResult> Delete(
        int userId)
    {
        try
        {
            await _userService.DeleteAsync(userId);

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
}



//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;
//using TravelBooking.Core.Constants;
//using TravelBooking.Core.DTO.User;
//using TravelBooking.Core.Exceptions;
//using TravelBooking.Core.Interface;
//using TravelBooking.Core.Interfaces;

//namespace TravelBooking.API.Controllers;

//[ApiController]
//[Route("api/[controller]")]
//[Authorize]
//public class UsersController : ControllerBase
//{
//    private readonly IUserService _userService;

//    public UsersController(IUserService userService)
//    {
//        _userService = userService;
//    }

//    [Authorize(Roles = RoleNames.Admin)]
//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
//    {
//        var users =
//            await _userService.GetAllAsync();

//        return Ok(users);
//    }

//    [Authorize(Roles =
//        RoleNames.Admin + "," + RoleNames.BusOperator)]
//    [HttpGet("{userId:int}")]
//    public async Task<ActionResult<UserDto>> GetById(
//        int userId)
//    {
//        var user =
//            await _userService.GetByIdAsync(userId);

//        if (user is null)
//        {
//            return NotFound(new
//            {
//                message =
//                    $"User with ID {userId} was not found."
//            });
//        }

//        return Ok(user);
//    }

//    [Authorize(Roles =
//        RoleNames.Admin + "," + RoleNames.BusOperator)]
//    [HttpPost]
//    public async Task<ActionResult<UserDto>> Create(
//        [FromBody] CreateUserDto dto)
//    {
//        try
//        {
//            var currentUserRole =
//                User.FindFirstValue(ClaimTypes.Role);

//            if (string.IsNullOrWhiteSpace(currentUserRole))
//            {
//                return Forbid();
//            }

//            var createdUser =
//                await _userService.CreateAsync(
//                    dto,
//                    currentUserRole);

//            return CreatedAtAction(
//                nameof(GetById),
//                new
//                {
//                    userId = createdUser.UserId
//                },
//                createdUser);
//        }
//        catch (DuplicateEmailException exception)
//        {
//            return Conflict(new
//            {
//                message = exception.Message
//            });
//        }
//        catch (UnauthorizedAccessException exception)
//        {
//            return StatusCode(
//                StatusCodes.Status403Forbidden,
//                new
//                {
//                    message = exception.Message
//                });
//        }
//    }

//    [Authorize(Roles = RoleNames.Admin)]
//    [HttpPut("{userId:int}")]
//    public async Task<ActionResult<UserDto>> Update(
//        int userId,
//        [FromBody] UpdateUserDto dto)
//    {
//        try
//        {
//            var updatedUser =
//                await _userService.UpdateAsync(
//                    userId,
//                    dto);

//            return Ok(updatedUser);
//        }
//        catch (KeyNotFoundException exception)
//        {
//            return NotFound(new
//            {
//                message = exception.Message
//            });
//        }
//        catch (DuplicateEmailException exception)
//        {
//            return Conflict(new
//            {
//                message = exception.Message
//            });
//        }
//    }

//    [Authorize(Roles = RoleNames.Admin)]
//    [HttpDelete("{userId:int}")]
//    public async Task<IActionResult> Delete(
//        int userId)
//    {
//        try
//        {
//            await _userService.DeleteAsync(userId);

//            return NoContent();
//        }
//        catch (KeyNotFoundException exception)
//        {
//            return NotFound(new
//            {
//                message = exception.Message
//            });
//        }
//    }
//}


