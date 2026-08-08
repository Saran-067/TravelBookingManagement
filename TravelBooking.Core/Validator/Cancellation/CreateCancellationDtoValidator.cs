using FluentValidation;
using TravelBooking.Core.DTO.Cancellation;

namespace TravelBooking.Core.Validator.Cancellation;

public class CreateCancellationDtoValidator
    : AbstractValidator<CreateCancellationDto>
{
    public CreateCancellationDtoValidator()
    {
        RuleFor(dto => dto.BookingId)
            .GreaterThan(0)
            .WithMessage(
                "Booking ID must be greater than zero.");

        RuleFor(dto => dto.CancelReason)
            .NotEmpty()
            .WithMessage(
                "Cancellation reason is required.")
            .MaximumLength(255)
            .WithMessage(
                "Cancellation reason cannot exceed " +
                "255 characters.");
    }
}