using FluentValidation;

namespace SpotGo.Application.Gatherings.Commands.UpdateDescriptionById
{
    public sealed class UpdateDescriptionValidator : AbstractValidator<UpdateDescriptionRequest>
    {
        public UpdateDescriptionValidator() 
        {
            RuleFor(g => g.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters long.");
        }
    }
}
