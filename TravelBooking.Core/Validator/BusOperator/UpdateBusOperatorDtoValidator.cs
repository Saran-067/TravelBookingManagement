using FluentValidation;
using TravelBooking.Core.DTO.BusOperator;

namespace TravelBooking.Core.Validator.BusOperator;

public class UpdateBusOperatorDtoValidator
    : AbstractValidator<UpdateBusOperatorDto>
{
    public UpdateBusOperatorDtoValidator()
    {
        RuleFor(dto => dto.OperatorName)
            .NotEmpty()
            .WithMessage("Operator name is required.")
            .MaximumLength(100)
            .WithMessage(
                "Operator name cannot exceed 100 characters.");

        RuleFor(dto => dto.Phone)
            .Matches(@"^\+?[0-9]{7,15}$")
            .WithMessage(
                "Phone number must contain between 7 and 15 digits.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(dto.Phone));

        RuleFor(dto => dto.Address)
            .MaximumLength(255)
            .WithMessage(
                "Address cannot exceed 255 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(dto.Address));
    }
}