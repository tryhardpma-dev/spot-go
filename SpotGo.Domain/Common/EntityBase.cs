
using SpotGo.Domain.Interfaces;

namespace SpotGo.Domain.Common
{
    public abstract class EntityBase
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        private readonly List<IDomainEvent> _domainEvents = new();

        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        protected void ClearDomainEvent()
        {
            _domainEvents.Clear();
        }
    }
}
