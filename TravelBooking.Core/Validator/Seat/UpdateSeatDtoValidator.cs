using FluentValidation;
using TravelBooking.Core.DTO.Seat;

namespace TravelBooking.Core.Validator.Seat;

public class UpdateSeatDtoValidator
    : AbstractValidator<UpdateSeatDto>
{
    public UpdateSeatDtoValidator()
    {
        RuleFor(dto => dto.SeatType)
            .MaximumLength(20)
            .WithMessage(
                "Seat type cannot exceed 20 characters.")
            .Must(BeValidSeatType)
            .WithMessage(
                "Seat type must be Seater, Sleeper, " +
                "Semi Sleeper, Upper, or Lower.");

       

        RuleFor(dto => dto.Fare)
            .GreaterThan(0)
            .WithMessage(
                "Fare must be greater than zero.")
            .LessThanOrEqualTo(99999999.99m)
            .WithMessage(
                "Fare exceeds the supported limit.");
    }

    private static bool BeValidSeatType(string? seatType)
    {
        if (string.IsNullOrWhiteSpace(seatType))
        {
            return true;
        }

        return seatType.Equals(
                   "Seater",
                   StringComparison.OrdinalIgnoreCase) ||
               seatType.Equals(
                   "Sleeper",
                   StringComparison.OrdinalIgnoreCase) ||
               seatType.Equals(
                   "Semi Sleeper",
                   StringComparison.OrdinalIgnoreCase) ||
               seatType.Equals(
                   "Upper",
                   StringComparison.OrdinalIgnoreCase) ||
               seatType.Equals(
                   "Lower",
                   StringComparison.OrdinalIgnoreCase);
    }

    
}