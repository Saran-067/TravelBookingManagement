using FluentValidation;
using TravelBooking.Core.DTO.ScheduleSeats;
using TravelBooking.Core.DTO.ScheduleSeats;

namespace TravelBooking.Core.Validator.ScheduleSeat;

public class CreateScheduleSeatDtoValidator
    : AbstractValidator<CreateScheduleSeatDto>
{
    public CreateScheduleSeatDtoValidator()
    {
        RuleFor(dto => dto.ScheduleId)
            .GreaterThan(0)
            .WithMessage(
                "Schedule ID must be greater than zero.");

        RuleFor(dto => dto.BusId)
            .GreaterThan(0)
            .WithMessage(
                "Bus ID must be greater than zero.");

        RuleFor(dto => dto.SeatNumber)
            .NotEmpty()
            .WithMessage("Seat number is required.")
            .MaximumLength(10)
            .WithMessage(
                "Seat number cannot exceed 10 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage(
                "Seat number can contain only letters, " +
                "numbers, and hyphens.");

        RuleFor(dto => dto.SeatStatus)
            .MaximumLength(20)
            .WithMessage(
                "Seat status cannot exceed 20 characters.")
            .Must(BeValidStatus)
            .WithMessage(
                "Seat status must be Available, Booked, " +
                "Reserved, Blocked, or Unavailable.");

        RuleFor(dto => dto.Fare)
            .GreaterThan(0)
            .WithMessage(
                "Fare must be greater than zero.")
            .LessThanOrEqualTo(99999999.99m)
            .WithMessage(
                "Fare exceeds the supported limit.");
    }

    private static bool BeValidStatus(
        string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return true;
        }

        return status.Equals(
                   "Available",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Booked",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Reserved",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Blocked",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Unavailable",
                   StringComparison.OrdinalIgnoreCase);
    }
}