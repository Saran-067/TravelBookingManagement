using FluentValidation;
using TravelBooking.Core.DTO.Review;

namespace TravelBooking.Core.Validator.Review;

public class UpdateReviewDtoValidator
    : AbstractValidator<UpdateReviewDto>
{
    public UpdateReviewDtoValidator()
    {
        RuleFor(dto => dto.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage(
                "Rating must be between 1 and 5.");

        RuleFor(dto => dto.Comments)
            .MaximumLength(500)
            .WithMessage(
                "Comments cannot exceed 500 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(dto.Comments));
    }
}