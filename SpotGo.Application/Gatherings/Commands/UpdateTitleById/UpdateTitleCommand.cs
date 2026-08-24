using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateTitleById
{
    public sealed record UpdateTitleCommand(Guid userId, Guid gatheringId, string Title) : IRequest;
 
}
