using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.DomainEvents.GatheringEvents
{
    public record GatheringJoinRequestAcceptedEvent(Guid GatheringId, Guid userId) : IDomainEvent
    {
    }
}
