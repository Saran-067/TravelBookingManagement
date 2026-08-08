using FluentValidation;
using TravelBooking.Core.DTO.Schedule;

namespace TravelBooking.Core.Validator.Schedule;

public class CreateScheduleDtoValidator
    : AbstractValidator<CreateScheduleDto>
{
    public CreateScheduleDtoValidator()
    {
        RuleFor(dto => dto.BusId)
            .GreaterThan(0)
            .WithMessage(
                "Bus ID must be greater than zero.");

        RuleFor(dto => dto.RouteId)
            .GreaterThan(0)
            .WithMessage(
                "Route ID must be greater than zero.");

        RuleFor(dto => dto.DriverId)
            .GreaterThan(0)
            .WithMessage(
                "Driver ID must be greater than zero.");

        RuleFor(dto => dto.DepartureDateTime)
            .NotEmpty()
            .WithMessage(
                "Departure date and time are required.")
            .GreaterThan(DateTime.UtcNow)
            .WithMessage(
                "Departure date and time must be in the future.");

        RuleFor(dto => dto.ArrivalDateTime)
            .NotEmpty()
            .WithMessage(
                "Arrival date and time are required.")
            .GreaterThan(dto =>
                dto.DepartureDateTime)
            .WithMessage(
                "Arrival date and time must be after departure.");

        RuleFor(dto => dto.ScheduleStatus)
            .MaximumLength(20)
            .WithMessage(
                "Schedule status cannot exceed 20 characters.")
            .Must(BeValidStatus)
            .WithMessage(
                "Schedule status must be Scheduled, " +
                "Completed, Cancelled, or Delayed.");
    }

    private static bool BeValidStatus(
        string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return true;
        }

        return status.Equals(
                   "Scheduled",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Completed",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Cancelled",
                   StringComparison.OrdinalIgnoreCase) ||
               status.Equals(
                   "Delayed",
                   StringComparison.OrdinalIgnoreCase);
    }
}