using MediatR;
using SpotGo.Domain.Gatherings;

namespace SpotGo.Application.Gatherings.Queries.GetGatheringById
{
    public record GetGatheringRequest(Guid GatheringId) : IRequest<Gathering>;

}
