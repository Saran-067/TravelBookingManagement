using TravelBooking.Core.DTO.User;

namespace TravelBooking.Core.DTO;

public class AuthResponseDto
{
    public string Message { get; set; } = string.Empty;

    public UserDto User { get; set; } = null!;
}