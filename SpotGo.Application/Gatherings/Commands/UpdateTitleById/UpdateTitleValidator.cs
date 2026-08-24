using FluentValidation;

namespace SpotGo.Application.Gatherings.Commands.UpdateTitleById
{
    public sealed class UpdateTitleValidator : AbstractValidator<UpdateTitleRequest>
    {

        public UpdateTitleValidator() 
        {
            RuleFor(g => g.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MinimumLength(5).WithMessage("Title must be at least 5 characters long.")
                .MaximumLength(30).WithMessage("Title cannot exceed 30 characters.");
        }
    }
}
