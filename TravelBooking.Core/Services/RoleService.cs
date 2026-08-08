using AutoMapper;
using TravelBooking.Core.DTO.Role;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(
            IRoleRepository roleRepository,
            IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }

        public async Task<RoleDto?> GetByIdAsync(int roleId)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role is null)
            {
                return null;
            }

            return _mapper.Map<RoleDto>(role);
        }

        public async Task<RoleDto> CreateAsync(
            CreateRoleDto createRoleDto)
        {
            var roleName = createRoleDto.RoleName.Trim();

            var existingRole =
                await _roleRepository.GetByNameAsync(roleName);

            if (existingRole is not null)
            {
                throw new InvalidOperationException(
                    $"Role '{roleName}' already exists.");
            }

            var role = _mapper.Map<Role>(createRoleDto);

            await _roleRepository.AddAsync(role);
            await _roleRepository.SaveChangesAsync();

            return _mapper.Map<RoleDto>(role);
        }

        public async Task<RoleDto?> UpdateAsync(
            int roleId,
            UpdateRoleDto updateRoleDto)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role is null)
            {
                return null;
            }

            var roleName = updateRoleDto.RoleName.Trim();

            var existingRole =
                await _roleRepository.GetByNameAsync(roleName);

            if (existingRole is not null &&
                existingRole.RoleId != roleId)
            {
                throw new InvalidOperationException(
                    $"Role '{roleName}' already exists.");
            }

            // Maps onto the existing tracked entity.
            // RoleId is preserved because it is ignored in MappingProfile.
            _mapper.Map(updateRoleDto, role);

            await _roleRepository.UpdateAsync(role);
            await _roleRepository.SaveChangesAsync();

            return _mapper.Map<RoleDto>(role);
        }

        public async Task<bool> DeleteAsync(int roleId)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role is null)
            {
                return false;
            }

            await _roleRepository.DeleteAsync(roleId);
            await _roleRepository.SaveChangesAsync();

            return true;
        }
    }
}