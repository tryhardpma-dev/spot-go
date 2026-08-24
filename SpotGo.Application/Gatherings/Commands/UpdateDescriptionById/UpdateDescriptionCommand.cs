using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateDescriptionById
{
    public sealed record UpdateDescriptionCommand(Guid userId, Guid gatheringId, string description) : IRequest;

}
