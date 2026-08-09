using MediatR;

namespace SpotGo.Application.Profiles.Commands.UpdateRegionById
{
    public sealed record UpdateRegionCommand(Guid profileId, string city, string country) : IRequest;
}
