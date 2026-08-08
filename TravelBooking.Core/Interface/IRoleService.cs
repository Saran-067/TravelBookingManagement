using TravelBooking.Core.DTO.Role;

namespace TravelBooking.Core.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();

        Task<RoleDto?> GetByIdAsync(int roleId);

        Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto);

        Task<RoleDto?> UpdateAsync(
            int roleId,
            UpdateRoleDto updateRoleDto);

        Task<bool> DeleteAsync(int roleId);
    }
}