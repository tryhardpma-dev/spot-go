using MediatR;

namespace SpotGo.Application.Gatherings.Commands.UpdateGeoPositionById
{
    public sealed record UpdateGeoPositionCommand(Guid userId, Guid gatheringId, double latitude, double longitude) : IRequest;
}
