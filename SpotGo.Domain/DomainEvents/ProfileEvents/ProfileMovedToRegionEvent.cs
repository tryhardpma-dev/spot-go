using SpotGo.Domain.Interfaces;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.Domain.DomainEvents.ProfileEvents
{
    public sealed record ProfileMovedToRegionEvent(Guid Id, Region NewRegion) : IDomainEvent
    {
    }
}
