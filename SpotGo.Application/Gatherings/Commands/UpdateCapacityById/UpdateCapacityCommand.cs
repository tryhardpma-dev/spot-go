using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateCapacityById
{
    public sealed record UpdateCapacityCommand(Guid userId, Guid gatheringId, int capacity) : IRequest;
    
}
