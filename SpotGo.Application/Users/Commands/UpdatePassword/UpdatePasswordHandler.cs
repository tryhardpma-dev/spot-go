using MediatR;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Application.Users.Commands.UpdatePassword
{
    public sealed class UpdatePasswordHandler : IRequestHandler<UpdatePasswordCommmand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        public UpdatePasswordHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(UpdatePasswordCommmand request, CancellationToken ct)
        {
            var user = await _userRepository.GetTrackedUserByIdAsync(request.userId, ct);
            if (user is null) throw new UserNotFoundException("user not found");

            var newPassword = Password.Create(request.newPassword);
            if (newPassword.IsFailure) throw new DomainValidationException(newPassword.Error);

            string hash = _passwordHasher.Hash(newPassword.Value);
            var hashedPassword = Password.CreateFromHash(hash);

            var updatePassword = user.ChangePassword(hashedPassword.Value);
            if (updatePassword.IsFailure) throw new DomainValidationException(updatePassword.Error);

            await _unitOfWork.SaveChangesAsync(ct);

        }
    }
}
