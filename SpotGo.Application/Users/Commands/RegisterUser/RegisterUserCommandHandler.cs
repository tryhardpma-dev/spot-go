using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Users.ValueObjects;
using SpotGo.Domain.Users;
using SpotGo.Domain.Profiles;
using CSharpFunctionalExtensions;
using MediatR;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.Application.Users.Commands.RegisterUser
{
    public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserRepository _userRepository;
        private readonly IProfileRepository _profileRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserCommandHandler(
            IPasswordHasher passwordHasher, 
            IUserRepository userRepository,
            IProfileRepository profileRepository,
            IUnitOfWork unitOfWork) {
            
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
            _profileRepository = profileRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken ct)
        {
            var email = EnsureSuccess(Email.Create(request.email));   
           
            if (await _userRepository.IsEmailUniqueAsync(email.Value, ct) == false)
            {
                throw new EmailAlreadyInUseException(email.Value);
            }

            var fullName = EnsureSuccess(FullName.Create(request.firstName, request.lastName));
            
            var password = EnsureSuccess(Password.Create(request.password));
            string hash = _passwordHasher.Hash(password);
            var hashedPassword = EnsureSuccess(Password.CreateFromHash(hash));

            var phoneNumber = EnsureSuccess(PhoneNumber.Create(request.phoneNumber));
            var region = EnsureSuccess(Region.Create(request.city, request.country));
           
            var user = EnsureSuccess(User.Create(email, hashedPassword));
            var profile = EnsureSuccess(Profile.Create(user.Id, fullName, phoneNumber, region));
            await _userRepository.AddUserAsync(user, ct);
            await _profileRepository.AddProfileAsync(profile, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return user.Id;
        }

        private static T EnsureSuccess<T>(Result<T> result)
        {
            if (result.IsFailure)
            {
                throw new DomainValidationException($"Error in Domain Validation -> {result.Error}");
            }

            return result.Value;
        }

    }
}
