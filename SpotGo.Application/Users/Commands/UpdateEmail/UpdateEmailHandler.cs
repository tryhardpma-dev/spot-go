using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Application.Users.Commands.UpdateEmail
{
    public sealed class UpdateEmailHandler : IRequestHandler<UpdateEmailCommand>
	{
		private readonly IUserRepository _userRepository;
		private readonly IUnitOfWork _unitOfWork;

		public UpdateEmailHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
		{
			_userRepository = userRepository;
			_unitOfWork = unitOfWork;
		}


		public async Task Handle(UpdateEmailCommand request, CancellationToken ct)
		{
			var user = await _userRepository.GetTrackedUserByIdAsync(request.userId, ct);

			if (user is null) throw new UserNotFoundException("user not found");

			var newEmail = Email.Create(request.newEmail);

			if(newEmail.IsFailure) throw new DomainValidationException(newEmail.Error);

			var updatedEmail = user.ChangeEmail(newEmail.Value);

			await _unitOfWork.SaveChangesAsync(ct);
		}

	}
}
