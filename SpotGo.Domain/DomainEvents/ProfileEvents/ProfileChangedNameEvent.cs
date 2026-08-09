using SpotGo.Domain.Interfaces;
using SpotGo.Domain.Profiles.ValueObjects;

namespace SpotGo.Domain.DomainEvents.ProfileEvents
{
    public sealed record ProfileChangedNameEvent(Guid Id, FullName newName) : IDomainEvent
    {
    }
}
