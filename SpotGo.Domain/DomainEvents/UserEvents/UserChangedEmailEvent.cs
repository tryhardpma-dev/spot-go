using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.UserEvents
{
    public sealed record UserChangedEmailEvent(Guid Id, string Email, string newEmail) : IDomainEvent
    {
    }
}
