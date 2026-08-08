using FluentValidation;
using TravelBooking.Core.DTO.Payment;

namespace TravelBooking.Core.Validator.Payment;

public class UpdatePaymentStatusDtoValidator
    : AbstractValidator<UpdatePaymentStatusDto>
{
    public UpdatePaymentStatusDtoValidator()
    {
        RuleFor(dto => dto.PaymentStatus)
            .NotEmpty()
            .WithMessage(
                "Payment status is required.")
            .MaximumLength(20)
            .WithMessage(
                "Payment status cannot exceed 20 characters.")
            .Must(BeValidPaymentStatus)
            .WithMessage(
                "Payment status must be Success or Failed.");

        RuleFor(dto => dto.TransactionId)
            .MaximumLength(100)
            .WithMessage(
                "Transaction ID cannot exceed 100 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(
                    dto.TransactionId));
    }

    private static bool BeValidPaymentStatus(
        string paymentStatus)
    {
        if (string.IsNullOrWhiteSpace(paymentStatus))
        {
            return false;
        }

        return paymentStatus.Equals(
                   "Success",
                   StringComparison.OrdinalIgnoreCase) ||
               paymentStatus.Equals(
                   "Failed",
                   StringComparison.OrdinalIgnoreCase);
    }
}