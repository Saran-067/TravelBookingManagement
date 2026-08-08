using FluentValidation;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO;

namespace TravelBooking.Core.Validators;

public class RegisterUserDtoValidator
    : AbstractValidator<RegisterUserDto>
{
    public RegisterUserDtoValidator()
    {
        RuleFor(user => user.RoleId)
            .Must(roleId =>
                roleId == RoleIds.Admin ||
                roleId == RoleIds.Passenger)
            .WithMessage(
                "Only Passenger and Admin can register directly.");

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

        RuleFor(user => user.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage(
                "Password must contain at least 8 characters.")
            .MaximumLength(100)
            .WithMessage(
                "Password cannot exceed 100 characters.")
            .Matches("[A-Z]")
            .WithMessage(
                "Password must contain at least one uppercase letter.")
            .Matches("[a-z]")
            .WithMessage(
                "Password must contain at least one lowercase letter.")
            .Matches("[0-9]")
            .WithMessage(
                "Password must contain at least one number.")
            .Matches(@"[^a-zA-Z0-9]")
            .WithMessage(
                "Password must contain at least one special character.");

        RuleFor(user => user.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Confirm password is required.")
            .Equal(user => user.Password)
            .WithMessage(
                "Password and confirm password do not match.");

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