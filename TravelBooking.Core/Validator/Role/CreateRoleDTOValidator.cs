using FluentValidation;
using TravelBooking.Core.DTO.Role;

namespace TravelBooking.Core.Validators.Role
{
    public class CreateRoleDtoValidator : AbstractValidator<CreateRoleDto>
    {
        public CreateRoleDtoValidator()
        {
            RuleFor(role => role.RoleName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Role name is required.")
                .MinimumLength(2)
                .WithMessage("Role name must contain at least 2 characters.")
                .MaximumLength(50)
                .WithMessage("Role name must not exceed 50 characters.")
                .Matches(@"^[a-zA-Z][a-zA-Z0-9 _-]*$")
                .WithMessage(
                    "Role name must start with a letter and can contain only letters, numbers, spaces, hyphens, and underscores.");
        }
    }
}