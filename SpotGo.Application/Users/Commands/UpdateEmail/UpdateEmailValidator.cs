using FluentValidation;

namespace SpotGo.Application.Users.Commands.UpdateEmail
{
    public sealed class UpdateEmailValidator : AbstractValidator<UpdateEmailCommand>
    {
        public UpdateEmailValidator()
        {
             RuleFor(x => x.newEmail)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
