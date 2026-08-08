using TravelBooking.Core.DTO.User;

namespace TravelBooking.Core.Interface;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(int userId);

    Task<UserDto> CreateAsync(
        CreateUserDto dto,
        string currentUserRole);

    Task<UserDto> UpdateAsync(
        int userId,
        UpdateUserDto dto);

    Task DeleteAsync(int userId);
}