using FluentValidation;

namespace SpotGo.Application.Gatherings.Commands.UpdateTimeRangeById
{
    public sealed class UpdateTimeRangeValidator : AbstractValidator<UpdateTimeRangeRequest>
    {
        public UpdateTimeRangeValidator()
        {
            RuleFor(g => g.start)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(DateTime.UtcNow).WithMessage("Start date must be in the future.");

            RuleFor(g => g.end)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(g => g.start).WithMessage("End date must be after the start date.");

        }
    }
}
