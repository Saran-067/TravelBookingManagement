using FluentValidation;
using TravelBooking.Core.DTO.Cancellation;

namespace TravelBooking.Core.Validator.Cancellation;

public class RejectCancellationDtoValidator
    : AbstractValidator<RejectCancellationDto>
{
    public RejectCancellationDtoValidator()
    {
        RuleFor(dto => dto.RejectionReason)
            .NotEmpty()
            .WithMessage(
                "Rejection reason is required.")
            .MaximumLength(150)
            .WithMessage(
                "Rejection reason cannot exceed " +
                "150 characters.");
    }
}