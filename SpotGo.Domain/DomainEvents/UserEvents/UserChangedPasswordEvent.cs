using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.UserEvents
{
    public sealed record UserChangedPasswordEvent(Guid Id) : IDomainEvent
    {
    }
}
