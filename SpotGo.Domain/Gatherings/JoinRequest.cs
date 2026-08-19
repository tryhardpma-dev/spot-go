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

        public JoinRequest(Guid userId, Note note)
        {
            UserId = userId;
            Note = note;
            RequestedAt = DateTime.UtcNow;
            Status = JoinRequestStatus.Pending;
        }

        public void Accept() => Status = JoinRequestStatus.Accepted;
        public void Reject() => Status = JoinRequestStatus.Rejected;

    }
}
