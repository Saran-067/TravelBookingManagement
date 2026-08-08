using FluentValidation;
using TravelBooking.Core.DTO.BookingSeat;

namespace TravelBooking.Core.Validator.Booking;

public class CreateBookingSeatDtoValidator
    : AbstractValidator<CreateBookingSeatDto>
{
    public CreateBookingSeatDtoValidator()
    {
        RuleFor(dto => dto.SeatNumber)
            .NotEmpty()
            .WithMessage(
                "Seat number is required.")
            .MaximumLength(10)
            .WithMessage(
                "Seat number cannot exceed 10 characters.")
            .Matches(@"^[A-Za-z0-9\-]+$")
            .WithMessage(
                "Seat number can contain only letters, " +
                "numbers, and hyphens.");

        RuleFor(dto => dto.PassengerName)
            .NotEmpty()
            .WithMessage(
                "Passenger name is required.")
            .MaximumLength(100)
            .WithMessage(
                "Passenger name cannot exceed " +
                "100 characters.");

        RuleFor(dto => dto.Age)
            .InclusiveBetween(1, 120)
            .WithMessage(
                "Passenger age must be between " +
                "1 and 120.")
            .When(dto =>
                dto.Age.HasValue);

        RuleFor(dto => dto.Gender)
            .MaximumLength(20)
            .WithMessage(
                "Gender cannot exceed 20 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(
                    dto.Gender));
    }
}