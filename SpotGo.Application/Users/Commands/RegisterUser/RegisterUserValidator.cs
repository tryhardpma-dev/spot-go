using FluentValidation; 

namespace SpotGo.Application.Users.Commands.RegisterUser
{
    public sealed class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserValidator() 
        { 
            RuleFor(x => x.firstName)
                .NotEmpty().WithMessage(errorMessage: "First name is required.")
                .MinimumLength(2).WithMessage(errorMessage: "First name must be at least 2 characters long.")
                .MaximumLength(25).WithMessage(errorMessage: "First name must not exceed 25 characters.");

            RuleFor(x => x.lastName)
                .NotEmpty().WithMessage(errorMessage: "Last name is required.")
                .MinimumLength(2).WithMessage(errorMessage: "Last name must be at least 2 characters long.")
                .MaximumLength(25).WithMessage(errorMessage: "Last name must not exceed 25 characters.");

            RuleFor(x => x.email)
                .NotEmpty().WithMessage(errorMessage: "Email is required.")
                .EmailAddress().WithMessage(errorMessage: "Invalid email format.");

            RuleFor(x => x.password)
                .NotEmpty().WithMessage(errorMessage: "Password is required.")
                .MinimumLength(8).WithMessage(errorMessage: "Password must be at least 8 characters long.")
                .MaximumLength(25).WithMessage(errorMessage: "Password must not exceed 25 characters.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");

            RuleFor(x => x.phoneNumber)
                .NotEmpty().WithMessage(errorMessage: "Phone number is required.")
                .MaximumLength(15).WithMessage(errorMessage: "Phone number must not exceed 15 characters.")
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage(errorMessage: "Invalid phone number format.");

            RuleFor(x => x.city)
                .NotEmpty().WithMessage(errorMessage: "Region is required.")
                .MaximumLength(50).WithMessage(errorMessage: "City must not exceed 50 characters.");

            RuleFor(x => x.country)
                .NotEmpty().WithMessage(errorMessage: "Region is required.")
                .MaximumLength(50).WithMessage(errorMessage: "Country must not exceed 50 characters.");

        }
    }
}
