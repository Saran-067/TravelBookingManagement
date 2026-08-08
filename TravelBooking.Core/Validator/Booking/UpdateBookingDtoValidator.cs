using FluentValidation;
using TravelBooking.Core.DTO.Booking;

namespace TravelBooking.Core.Validator.Booking;

public class UpdateBookingDtoValidator
    : AbstractValidator<UpdateBookingDto>
{
    public UpdateBookingDtoValidator()
    {
        RuleFor(dto => dto.BookingStatus)
            .NotEmpty()
            .WithMessage(
                "Booking status is required.")
            .MaximumLength(20)
            .WithMessage(
                "Booking status cannot exceed " +
                "20 characters.")
            .Must(status =>
                string.Equals(
                    status,
                    "Completed",
                    StringComparison.OrdinalIgnoreCase))
            .WithMessage(
                "The booking status can be updated " +
                "only to Completed through this endpoint.");
    }
}