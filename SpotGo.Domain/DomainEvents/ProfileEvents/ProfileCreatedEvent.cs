using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.ProfileEvents
{
    public sealed record ProfileCreatedEvent(Guid userId) : IDomainEvent
    {
    }
}
