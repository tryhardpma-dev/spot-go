using FluentValidation;

namespace SpotGo.Application.Users.Commands.UpdatePassword
{
    public sealed class UpdatePasswordValidator : AbstractValidator<UpdatePasswordCommmand>
    {
        public UpdatePasswordValidator()
        {
            RuleFor(x => x.newPassword)
                .NotEmpty().WithMessage(errorMessage: "Password is required.")
                .MinimumLength(8).WithMessage(errorMessage: "Password must be at least 8 characters long.")
                .MaximumLength(25).WithMessage(errorMessage: "Password must not exceed 25 characters.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");
        }
    }
}
