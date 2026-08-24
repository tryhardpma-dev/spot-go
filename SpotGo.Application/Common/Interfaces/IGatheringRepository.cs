using SpotGo.Domain.Gatherings;

namespace SpotGo.Application.Common.Interfaces
{
    public interface IGatheringRepository
    {
        Task<Gathering?> GetGatheringByIdAsync(Guid gatheringId, CancellationToken ct);

        Task<Gathering?> GetTrackedGatheringByIdAsync(Guid gatheringId, CancellationToken ct);

        Task AddGatheringAsync(Gathering gathering, CancellationToken ct);
    }
}
