using FluentValidation;

namespace SpotGo.Application.Profiles.Commands.UpdatePhoneNumberById
{
    public sealed class UpdatePhoneNumberValidator : AbstractValidator<UpdatePhoneNumberCommand>
    {
        public UpdatePhoneNumberValidator()
        {
            RuleFor(x => x.phoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required")
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("Invalid phone number format");
        }
    }
}
