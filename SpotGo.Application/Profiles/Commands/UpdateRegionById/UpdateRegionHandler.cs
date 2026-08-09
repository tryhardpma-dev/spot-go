using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.Application.Profiles.Commands.UpdateRegionById
{
    public sealed class UpdateRegionHandler : IRequestHandler<UpdateRegionCommand>
    {
        private readonly IProfileRepository _profileRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRegionHandler(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
        {
            _profileRepository = profileRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateRegionCommand request, CancellationToken ct)
        {
            var profile = await _profileRepository.GetTrackedProfileByIdAsync(request.profileId, ct);
            if (profile is null) throw new ProfileNotFoundException("Profile not found");

            var region = Region.Create(request.city, request.country);
            if (region.IsFailure) throw new DomainValidationException(region.Error);

            var updatedRegion = profile.MoveToRegion(region.Value);

            if (updatedRegion.IsFailure) throw new DomainValidationException(updatedRegion.Error);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
