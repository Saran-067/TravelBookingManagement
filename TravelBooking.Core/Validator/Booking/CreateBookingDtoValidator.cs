using FluentValidation;
using TravelBooking.Core.DTO.Booking;
using TravelBooking.Core.DTO.BookingSeat;

namespace TravelBooking.Core.Validator.Booking;

public class CreateBookingDtoValidator
    : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(dto => dto.ScheduleId)
            .GreaterThan(0)
            .WithMessage(
                "Schedule ID must be greater than zero.");

        RuleFor(dto => dto.Seats)
            .NotNull()
            .WithMessage(
                "Seat details are required.")
            .NotEmpty()
            .WithMessage(
                "At least one seat must be selected.")
            .Must(seats =>
                seats is null ||
                seats.Count <= 10)
            .WithMessage(
                "A maximum of 10 seats can be " +
                "booked at once.");

        RuleForEach(dto => dto.Seats)
            .SetValidator(
                new CreateBookingSeatDtoValidator());

        RuleFor(dto => dto.Seats)
            .Must(HaveUniqueSeatNumbers)
            .WithMessage(
                "The same seat cannot be selected " +
                "more than once.");
    }

    private static bool HaveUniqueSeatNumbers(
        List<CreateBookingSeatDto>? seats)
    {
        if (seats is null)
        {
            return true;
        }

        var seatNumbers =
            seats
                .Where(seat =>
                    !string.IsNullOrWhiteSpace(
                        seat.SeatNumber))
                .Select(seat =>
                    seat.SeatNumber
                        .Trim()
                        .ToUpperInvariant())
                .ToList();

        return seatNumbers.Count ==
               seatNumbers.Distinct().Count();
    }
}