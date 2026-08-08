using FluentValidation;
using TravelBooking.Core.DTO.Route;

namespace TravelBooking.Core.Validator.Routes;

public class CreateRouteDtoValidator
    : AbstractValidator<CreateRouteDto>
{
    public CreateRouteDtoValidator()
    {
        RuleFor(dto => dto.SourceCityId)
            .GreaterThan(0)
            .WithMessage(
                "Source city ID must be greater than zero.");

        RuleFor(dto => dto.DestinationCityId)
            .GreaterThan(0)
            .WithMessage(
                "Destination city ID must be greater than zero.");

        RuleFor(dto => dto)
            .Must(dto =>
                dto.SourceCityId != dto.DestinationCityId)
            .WithMessage(
                "Source city and destination city cannot be the same.");

        RuleFor(dto => dto.Distance)
            .GreaterThan(0)
            .WithMessage(
                "Distance must be greater than zero.")
            .LessThanOrEqualTo(99999999.99m)
            .WithMessage(
                "Distance exceeds the supported limit.")
            .When(dto => dto.Distance.HasValue);

        RuleFor(dto => dto.EstimatedDuration)
            .MaximumLength(50)
            .WithMessage(
                "Estimated duration cannot exceed 50 characters.")
            .When(dto =>
                !string.IsNullOrWhiteSpace(
                    dto.EstimatedDuration));

        RuleFor(dto => dto.Status)
            .MaximumLength(20)
            .WithMessage(
                "Status cannot exceed 20 characters.")
            .Must(status =>
                string.IsNullOrWhiteSpace(status) ||
                status.Equals(
                    "Active",
                    StringComparison.OrdinalIgnoreCase) ||
                status.Equals(
                    "Inactive",
                    StringComparison.OrdinalIgnoreCase))
            .WithMessage(
                "Status must be Active or Inactive.");
    }
}