using FluentValidation;
using TravelBooking.Core.DTO.Bus;

namespace TravelBooking.Core.Validator.Bus;

public class UpdateBusDtoValidator
    : AbstractValidator<UpdateBusDto>
{
    public UpdateBusDtoValidator()
    {
        RuleFor(dto => dto.BusTypeId)
            .GreaterThan(0)
            .WithMessage(
                "Bus type ID must be greater than zero.");

        RuleFor(dto => dto.RegistrationNumber)
            .NotEmpty()
            .WithMessage(
                "Registration number is required.")
            .MaximumLength(50)
            .WithMessage(
                "Registration number cannot exceed 50 characters.")
            .Matches(@"^[A-Za-z0-9\- ]+$")
            .WithMessage(
                "Registration number contains invalid characters.");

        RuleFor(dto => dto.TotalSeat)
            .GreaterThan(0)
            .WithMessage(
                "Total seats must be greater than zero.")
            .LessThanOrEqualTo(100)
            .WithMessage(
                "Total seats cannot exceed 100.");

        RuleFor(dto => dto.Status)
            .MaximumLength(20)
            .WithMessage(
                "Status cannot exceed 20 characters.")
            .Must(status =>
                string.IsNullOrWhiteSpace(status) ||
                status.Equals(
                    "Available",
                    StringComparison.OrdinalIgnoreCase) ||
                status.Equals(
                    "Unavailable",
                    StringComparison.OrdinalIgnoreCase) ||
                status.Equals(
                    "Maintenance",
                    StringComparison.OrdinalIgnoreCase) ||
                status.Equals(
                    "Inactive",
                    StringComparison.OrdinalIgnoreCase))
            .WithMessage(
                "Status must be Available, Unavailable, " +
                "Maintenance, or Inactive.");
    }
}