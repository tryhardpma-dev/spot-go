using MediatR;

namespace SpotGo.Application.Users.Commands.RegisterUser
{
    public sealed record RegisterUserCommand(
        string firstName,
        string lastName,
        string email,
        string password,
        string phoneNumber,
        string city,
        string country) : IRequest<Guid>
    {
    }
}
