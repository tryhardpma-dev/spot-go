using SpotGo.Domain.Profiles;
using SpotGo.Application.Profiles.Queries.GetProfileById;

namespace SpotGo.Application.Common.Interfaces
{
    public interface IProfileRepository
    {
        Task AddProfileAsync(Profile profile, CancellationToken ct);

        Task<Profile?> GetProfileByIdAsync(Guid userId, CancellationToken ct);
        Task<Profile?> GetTrackedProfileByIdAsync(Guid userId, CancellationToken ct);
    }
}
