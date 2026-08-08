using FluentValidation;
using TravelBooking.Core.DTO.City;

namespace TravelBooking.Core.Validator.City;

public class UpdateCityDtoValidator
    : AbstractValidator<UpdateCityDto>
{
    public UpdateCityDtoValidator()
    {
        RuleFor(city => city.CityName)
            .NotEmpty()
            .WithMessage("City name is required.")
            .MaximumLength(100)
            .WithMessage(
                "City name cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z\s\-'.]+$")
            .WithMessage(
                "City name contains invalid characters.");

        RuleFor(city => city.State)
            .NotEmpty()
            .WithMessage("State is required.")
            .MaximumLength(100)
            .WithMessage(
                "State cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z\s\-'.]+$")
            .WithMessage(
                "State contains invalid characters.");
    }
}