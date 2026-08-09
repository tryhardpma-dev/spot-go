using MediatR;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Application.Users.Commands.LoginUser
{
    public sealed record LoginUserCommand(
        string email,
        string password) : IRequest<LoginUserResponse>; 
}
