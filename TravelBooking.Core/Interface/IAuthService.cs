using TravelBooking.Core.DTO;

namespace TravelBooking.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(
        RegisterUserDto dto);

    Task<LoginResponseDto> LoginAsync(
        LoginDto dto);
}