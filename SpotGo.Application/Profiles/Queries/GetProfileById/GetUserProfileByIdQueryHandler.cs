using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Profiles;

namespace SpotGo.Application.Profiles.Queries.GetProfileById
{
    public sealed class GetUserProfileByIdQueryHandler : IRequestHandler<GetProfileRequest, Profile>
    {
        private readonly IProfileRepository _profileRepository;

        public GetUserProfileByIdQueryHandler(IProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public async Task<Profile> Handle(GetProfileRequest query, CancellationToken ct)
        {
            var existingProfile = await _profileRepository.GetProfileByIdAsync(query.userId, ct);

            if (existingProfile == null) throw new ProfileNotFoundException("Profile not found");

            return existingProfile;
        }
    }
}
