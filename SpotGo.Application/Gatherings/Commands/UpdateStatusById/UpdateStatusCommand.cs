using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateStatusById
{
    public sealed record UpdateStatusCommand(Guid userId, Guid gatheringId) : IRequest;
   
}
