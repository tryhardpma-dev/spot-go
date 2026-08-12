using MediatR;

namespace SpotGo.Application.Users.Commands.UpdatePassword
{
    public sealed record UpdatePasswordCommmand(Guid userId, string newPassword) : IRequest;
}
