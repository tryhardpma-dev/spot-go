using FluentValidation;

namespace SpotGo.Application.Gatherings.Commands.CreateGathering
{
    public sealed class CreateGatheringValidator : AbstractValidator<CreateGatheringRequest>
    {
        public CreateGatheringValidator()
        {
            RuleFor(g => g.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MinimumLength(5).WithMessage("Title must be at least 5 characters long.")
                .MaximumLength(30).WithMessage("Title cannot exceed 30 characters.");

            RuleFor(g => g.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters long.");
            
            RuleFor(g => g.Longitude)
                .NotEmpty().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");

            RuleFor(g => g.Latitude)
                .NotEmpty().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

            RuleFor(g => g.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(DateTime.UtcNow).WithMessage("Start date must be in the future.");

            RuleFor(g => g.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(g => g.StartDate).WithMessage("End date must be after the start date.");

            RuleFor(g => g.Capacity)
                .NotEmpty().WithMessage("Capacity is required")
                .LessThanOrEqualTo(0).WithMessage("Capacity must be greater than zero");
        }
    }
}
