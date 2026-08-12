using MediatR;

namespace SpotGo.Application.Users.Commands.UpdateEmail
{
    public sealed record UpdateEmailCommand(Guid userId, string newEmail) : IRequest;
    
}
