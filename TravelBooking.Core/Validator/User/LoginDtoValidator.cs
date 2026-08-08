using FluentValidation;
using TravelBooking.Core.DTO;

namespace TravelBooking.Core.Validators;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(login => login.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Enter a valid email address.");

        RuleFor(login => login.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
