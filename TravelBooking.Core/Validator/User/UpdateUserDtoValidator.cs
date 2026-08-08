using FluentValidation;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.User;

namespace TravelBooking.Core.Validators;

public class UpdateUserDtoValidator
    : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        RuleFor(user => user.RoleId)
            .Must(roleId =>
                roleId == RoleIds.Admin ||
                roleId == RoleIds.Passenger ||
                roleId == RoleIds.BusOperator ||
                roleId == RoleIds.Driver)
            .WithMessage("Invalid role ID.");

        RuleFor(user => user.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name cannot exceed 100 characters.");

        RuleFor(user => user.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Enter a valid email address.")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters.");

        RuleFor(user => user.Phone)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .Matches(@"^\+?[0-9]{7,15}$")
            .WithMessage(
                "Phone number must contain between 7 and 15 digits.");

        RuleFor(user => user.Gender)
            .MaximumLength(20)
            .WithMessage("Gender cannot exceed 20 characters.")
            .When(user =>
                !string.IsNullOrWhiteSpace(user.Gender));

        RuleFor(user => user.Address)
            .MaximumLength(500)
            .WithMessage("Address cannot exceed 500 characters.")
            .When(user =>
                !string.IsNullOrWhiteSpace(user.Address));
    }
}