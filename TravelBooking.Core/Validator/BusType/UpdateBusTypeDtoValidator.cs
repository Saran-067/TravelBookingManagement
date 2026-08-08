using FluentValidation;
using TravelBooking.Core.DTO.BusType;

namespace TravelBooking.Core.Validator.BusType;

public class UpdateBusTypeDtoValidator
    : AbstractValidator<UpdateBusTypeDto>
{
    public UpdateBusTypeDtoValidator()
    {
        RuleFor(dto => dto.BusTypeName)
            .NotEmpty()
            .WithMessage("Bus type name is required.")
            .MaximumLength(50)
            .WithMessage(
                "Bus type name cannot exceed 50 characters.")
            .Matches(@"^[a-zA-Z0-9\s\-]+$")
            .WithMessage(
                "Bus type name contains invalid characters.");
    }
}