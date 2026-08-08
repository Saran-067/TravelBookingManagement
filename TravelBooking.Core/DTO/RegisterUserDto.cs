namespace TravelBooking.Core.DTO;

public class RegisterUserDto
{
    public int RoleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

    public string? Gender { get; set; }

    public string? Address { get; set; }
}