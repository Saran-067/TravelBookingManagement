using Microsoft.AspNetCore.Mvc;
using TravelBooking.Core.DTO.Role;
using TravelBooking.Core.Interfaces;

namespace TravelBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET: api/roles
        [HttpGet]
        [ProducesResponseType(
            typeof(IEnumerable<RoleDto>),
            StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
        {
            var roles = await _roleService.GetAllAsync();

            return Ok(roles);
        }

        // GET: api/roles/1
        [HttpGet("{roleId:int}")]
        [ProducesResponseType(
            typeof(RoleDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDto>> GetById(int roleId)
        {
            var role = await _roleService.GetByIdAsync(roleId);

            if (role is null)
            {
                return NotFound(new
                {
                    message = $"Role with ID {roleId} was not found."
                });
            }

            return Ok(role);
        }

        // POST: api/roles
        [HttpPost]
        [ProducesResponseType(
            typeof(RoleDto),
            StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<RoleDto>> Create(
            [FromBody] CreateRoleDto createRoleDto)
        {
            try
            {
                var createdRole =
                    await _roleService.CreateAsync(createRoleDto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { roleId = createdRole.RoleId },
                    createdRole);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
        }

        // PUT: api/roles/1
        [HttpPut("{roleId:int}")]
        [ProducesResponseType(
            typeof(RoleDto),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<RoleDto>> Update(
            int roleId,
            [FromBody] UpdateRoleDto updateRoleDto)
        {
            try
            {
                var updatedRole = await _roleService.UpdateAsync(
                    roleId,
                    updateRoleDto);

                if (updatedRole is null)
                {
                    return NotFound(new
                    {
                        message =
                            $"Role with ID {roleId} was not found."
                    });
                }

                return Ok(updatedRole);
            }
            catch (InvalidOperationException exception)
            {
                return Conflict(new
                {
                    message = exception.Message
                });
            }
        }

        // DELETE: api/roles/1
        [HttpDelete("{roleId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int roleId)
        {
            var deleted = await _roleService.DeleteAsync(roleId);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = $"Role with ID {roleId} was not found."
                });
            }

            return NoContent();
        }
    }
}