using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.UserEvents
{
    public sealed record UserCreatedEvent(Guid Id, string Email) : IDomainEvent
    {
    }
}
