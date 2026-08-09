using MediatR;
using SpotGo.Domain.Profiles;

namespace SpotGo.Application.Profiles.Queries.GetProfileById
{
    public sealed record GetProfileRequest(Guid userId) : IRequest<Profile>;
    
}
