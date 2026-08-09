using SpotGo.Domain.Common;
using SpotGo.Domain.Gatherings.Enums;
using SpotGo.Domain.Gatherings.ValueObjects;

namespace SpotGo.Domain.Gatherings
{
    public class JoinRequest : EntityBase
    {
        public Guid UserId { get; private set; }
        public DateTime RequestedAt { get; private set; }
        public Note Note { get; private set; } = null!;
        public JoinRequestStatus Status { get; private set; }

        protected JoinRequest() { }

        internal JoinRequest(Guid userId, Note note)
        {
            UserId = userId;
            Note = note;
            RequestedAt = DateTime.UtcNow;
            Status = JoinRequestStatus.Pending;
        }

        internal void Accept() => Status = JoinRequestStatus.Accepted;
        internal void Reject() => Status = JoinRequestStatus.Rejected;

    }
}
