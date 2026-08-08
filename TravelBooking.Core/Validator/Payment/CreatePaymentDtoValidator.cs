using FluentValidation;
using TravelBooking.Core.DTO.Payment;

namespace TravelBooking.Core.Validator.Payment;

public class CreatePaymentDtoValidator
    : AbstractValidator<CreatePaymentDto>
{
    public CreatePaymentDtoValidator()
    {
        RuleFor(dto => dto.BookingId)
            .GreaterThan(0)
            .WithMessage(
                "Booking ID must be greater than zero.");

        RuleFor(dto => dto.PaymentMethod)
            .NotEmpty()
            .WithMessage(
                "Payment method is required.")
            .MaximumLength(50)
            .WithMessage(
                "Payment method cannot exceed 50 characters.")
            .Must(BeValidPaymentMethod)
            .WithMessage(
                "Payment method must be UPI, Cash, " +
                "Credit Card, Debit Card, or Net Banking.");

        RuleFor(dto => dto.TransactionId)
            .MaximumLength(100)
            .WithMessage(
                "Transaction ID cannot exceed 100 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(
                    dto.TransactionId));
    }

    private static bool BeValidPaymentMethod(
        string paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            return false;
        }

        return paymentMethod.Equals(
                   "UPI",
                   StringComparison.OrdinalIgnoreCase) ||
               paymentMethod.Equals(
                   "Cash",
                   StringComparison.OrdinalIgnoreCase) ||
               paymentMethod.Equals(
                   "Credit Card",
                   StringComparison.OrdinalIgnoreCase) ||
               paymentMethod.Equals(
                   "Debit Card",
                   StringComparison.OrdinalIgnoreCase) ||
               paymentMethod.Equals(
                   "Net Banking",
                   StringComparison.OrdinalIgnoreCase);
    }
}