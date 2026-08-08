using TravelBooking.Core.DTO.User;

namespace TravelBooking.Core.DTO;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime Expiration { get; set; }

    public UserDto User { get; set; } = null!;
}