using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.GatheringEvents
{
    public record GatheringJoinRequestRejectedEvent(Guid GatreingId, Guid userId) : IDomainEvent
    {
    }
}
