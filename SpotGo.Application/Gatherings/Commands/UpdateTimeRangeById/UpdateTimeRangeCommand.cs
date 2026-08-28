using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateTimeRangeById
{
    public sealed record UpdateTimeRangeCommand(Guid userId, Guid gatheringId, DateTime start, DateTime end) : IRequest;
}
