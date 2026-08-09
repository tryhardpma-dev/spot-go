using MediatR;

namespace SpotGo.Application.Profiles.Commands.UpdatePhoneNumberById
{
    public sealed record UpdatePhoneNumberCommand(Guid userId, string phoneNumber) : IRequest;
}
