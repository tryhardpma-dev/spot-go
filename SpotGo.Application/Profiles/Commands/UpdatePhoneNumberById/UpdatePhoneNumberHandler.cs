using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.Application.Profiles.Commands.UpdatePhoneNumberById
{
    public sealed class UpdatePhoneNumberHandler : IRequestHandler<UpdatePhoneNumberCommand>
    {
        private readonly IProfileRepository _profileRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdatePhoneNumberHandler(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
        {
            _profileRepository = profileRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdatePhoneNumberCommand request, CancellationToken ct)
        {
            var profile = await _profileRepository.GetTrackedProfileByIdAsync(request.userId, ct);

            if (profile is null) throw new ProfileNotFoundException("Profile not found");

            var phoneNumberRes = PhoneNumber.Create(request.phoneNumber);
            
            if(phoneNumberRes.IsFailure) throw new DomainValidationException(phoneNumberRes.Error);

            var updatedProfile = profile.UpdatePhoneNumber(phoneNumberRes.Value);

            if (updatedProfile.IsFailure) throw new DomainValidationException(updatedProfile.Error);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
