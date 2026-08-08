using FluentValidation;
using TravelBooking.Core.DTO.Cancellation;

namespace TravelBooking.Core.Validator.Cancellation;

public class ApproveCancellationDtoValidator
    : AbstractValidator<ApproveCancellationDto>
{
    public ApproveCancellationDtoValidator()
    {
        RuleFor(dto => dto.RefundAmount)
            .GreaterThan(0)
            .WithMessage(
                "Refund amount must be greater than zero.")
            .LessThanOrEqualTo(99999999.99m)
            .WithMessage(
                "Refund amount exceeds the supported limit.");

        RuleFor(dto => dto.RefundMethod)
            .NotEmpty()
            .WithMessage(
                "Refund method is required.")
            .MaximumLength(50)
            .WithMessage(
                "Refund method cannot exceed 50 characters.")
            .Must(BeValidRefundMethod)
            .WithMessage(
                "Refund method must be UPI, Cash, " +
                "Credit Card, Debit Card, or Net Banking.");

        RuleFor(dto => dto.TransactionId)
            .NotEmpty()
            .WithMessage(
                "Refund transaction ID is required.")
            .MaximumLength(100)
            .WithMessage(
                "Refund transaction ID cannot exceed " +
                "100 characters.");
    }

    private static bool BeValidRefundMethod(
        string refundMethod)
    {
        if (string.IsNullOrWhiteSpace(refundMethod))
        {
            return false;
        }

        return refundMethod.Equals(
                   "UPI",
                   StringComparison.OrdinalIgnoreCase) ||
               refundMethod.Equals(
                   "Cash",
                   StringComparison.OrdinalIgnoreCase) ||
               refundMethod.Equals(
                   "Credit Card",
                   StringComparison.OrdinalIgnoreCase) ||
               refundMethod.Equals(
                   "Debit Card",
                   StringComparison.OrdinalIgnoreCase) ||
               refundMethod.Equals(
                   "Net Banking",
                   StringComparison.OrdinalIgnoreCase);
    }
}