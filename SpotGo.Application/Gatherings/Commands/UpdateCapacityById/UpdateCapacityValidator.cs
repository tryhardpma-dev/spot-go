using FluentValidation;

namespace SpotGo.Application.Gatherings.Commands.UpdateCapacityById
{
    public sealed class UpdateCapacityValidator : AbstractValidator<UpdateCapacityRequest>
    {
        public UpdateCapacityValidator() 
        {
            RuleFor(g => g.capacity)
               .NotEmpty().WithMessage("Capacity is required")
               .LessThanOrEqualTo(0).WithMessage("Capacity must be greater than zero");
        }
    }
}
