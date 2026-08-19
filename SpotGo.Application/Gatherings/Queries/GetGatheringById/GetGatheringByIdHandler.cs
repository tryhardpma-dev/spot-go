using MediatR;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Common.Exceptions;
using SpotGo.Domain.Gatherings;

namespace SpotGo.Application.Gatherings.Queries.GetGatheringById
{
    public sealed class GetGatheringByIdHandler : IRequestHandler<GetGatheringRequest, Gathering>
    {
        private readonly IGatheringRepository _gatheringRepostory;

        public GetGatheringByIdHandler(IGatheringRepository gatheringRepository)
        {
            _gatheringRepostory = gatheringRepository;
        }

        public async Task<Gathering> Handle(GetGatheringRequest query, CancellationToken ct)
        {
            var existingGathering = await _gatheringRepostory.GetGatheringByIdAsync(query.GatheringId, ct);
            if (existingGathering == null) throw new GatheringNotFoundException("Gathering not found");

            return existingGathering;
        }
    }
}
