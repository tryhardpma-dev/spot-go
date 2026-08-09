using FluentValidation;

namespace SpotGo.Application.Users.Commands.LoginUser
{
    public sealed class LoginUserValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserValidator() 
        {
            RuleFor(e => e.email)
                .NotEmpty().WithMessage(errorMessage: "Email is required")
                .EmailAddress().WithMessage(errorMessage: "Incorrect email format");

            RuleFor(e => e.password)
                .NotEmpty().WithMessage(errorMessage: "Password is required");
        }
    }
}
