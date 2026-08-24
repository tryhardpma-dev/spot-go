using CSharpFunctionalExtensions;
using SpotGo.Domain.Common;
using SpotGo.Domain.Gatherings.ValueObjects;
using SpotGo.Domain.Interfaces;
using SpotGo.Domain.Gatherings.Enums;
using SpotGo.Domain.DomainEvents.GatheringEvents;


namespace SpotGo.Domain.Gatherings
{
    public class Gathering : EntityBase, IAggregateRoot
    {
        public Guid CreatorId { get; private set; }
        public Title Title { get; private set; } = null!;
        public Description Description { get; private set; } = null!;
        public Capacity Capacity { get; private set; } = null!;
        public GeoPosition GeoPosition { get; private set; } = null!;
        public DateTimeRange GatheringPeriod { get; private set; } = null!;
        public GatheringStatus Status { get; private set; }

        private List<GatheringMember> _members = new();
        public IReadOnlyCollection<GatheringMember> Members => _members.AsReadOnly();

        private List<JoinRequest> _joinRequests = new();
        public IReadOnlyCollection<JoinRequest> JoinRequests => _joinRequests.AsReadOnly();


        protected Gathering() { }   
        private Gathering(Guid creatorId, Title title, Description description, Capacity capacity, GeoPosition geoPosition, DateTimeRange gatheringPeriod, GatheringStatus status)
        {
            CreatorId = creatorId;
            Title = title;
            Description = description;
            Capacity = capacity;
            GeoPosition = geoPosition;
            GatheringPeriod = gatheringPeriod;
            Status = status;
        }

        public static Result<Gathering> Create (
            Guid creatorId,
            Title title,
            Description description,
            Capacity capacity,
            GeoPosition geoPosition,
            DateTimeRange gatheringPeriod
            )
        {
            var newGathering = new Gathering(creatorId, title, description, capacity, geoPosition, gatheringPeriod, GatheringStatus.Scheduled);
            newGathering._members.Add(new GatheringMember(creatorId));

            return Result.Success(newGathering);
        }

        public Result SendJoinRequest(Guid userId, Note note)
        {
            if(Status != GatheringStatus.Scheduled)
            {
                return Result.Failure("Cannot send join request to a gathering that is not scheduled.");
            }

            if(_members.Any(x => x.UserId == userId))
            {
                return Result.Failure("User is already a member of the gathering.");
            }

            bool checkPendingRequest = _joinRequests.Any(r => r.UserId == userId && r.Status == JoinRequestStatus.Pending);
            if (checkPendingRequest)
            {
                return Result.Failure("User already has a pending join request for this gathering.");
            }

            var request = new JoinRequest(userId, note);
            _joinRequests.Add(request);

            //evet coming soon

            return Result.Success();
        }

        public Result AcceptJoinRequest(Guid requestId, Guid currentUserId)
        {
            if(CreatorId != currentUserId)
            {
                return Result.Failure("Only the creator of the gathering can accept join requests.");
            }

            var request = _joinRequests.FirstOrDefault(r => r.Id == requestId);
            if (request == null)
                return Result.Failure("Join request not found.");

            if (request.Status != JoinRequestStatus.Pending)
                return Result.Failure($"Cannot accept a request with status: {request.Status}");

            if(_members.Count >= Capacity.Value)
            {
                return Result.Failure("Cannot accept join request. Gathering is at full capacity.");
            }

            request.Accept();
            _members.Add(new GatheringMember(request.UserId));
            AddDomainEvent(new GatheringJoinRequestAcceptedEvent(Id, request.UserId));

            return Result.Success();
        }

        public Result RejectJoinRequest(Guid requestId, Guid currentUserId)
        {
            if(CreatorId != currentUserId)
            {
                return Result.Failure("Only the creator of the gathering can reject join requests");
            }

            var request = _joinRequests.FirstOrDefault(r => r.Id == requestId);
            if(request is null)
            {
                return Result.Failure("Join request not found");
            }

            if(request.Status != JoinRequestStatus.Pending)
            {
                return Result.Failure($"Cannot reject a request with status: {request.Status}");
            }

            request.Reject();
            AddDomainEvent(new GatheringJoinRequestRejectedEvent(Id, request.UserId));

            return Result.Success();
        }

        public Result CancelGathering(Guid userId)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator of the gathering can cancel it.");

            if (Status == GatheringStatus.Cancelled)
                return Result.Success();

            Status = GatheringStatus.Cancelled;
            //todo event coming soon
            return Result.Success();
        }

        public Result UpdateTitle(Guid userId, Title title)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator can update the title.");
            if (title is null)
                return Result.Failure("Title cannot be null.");
            if (Title == title)
                return Result.Success();

            Title = title;
        
            return Result.Success();
        }

        public Result UpdateDescription(Guid userId, Description description)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator can update the description.");
            if (description is null)
                return Result.Failure("Description cannot be null.");
            if (Description == description)
                return Result.Success();

            Description = description;
           
            return Result.Success();
        }

        public Result UpdateCapacity(Guid userId, Capacity capacity)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator can update the capacity.");
            if (capacity is null)
                return Result.Failure("Capacity cannot be null.");
            if (Capacity == capacity)
                return Result.Success();

            Capacity = capacity;
        
            return Result.Success();
        }

        public Result UpdateGeoPosition(Guid userId, GeoPosition geoPosition)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator can update the location.");
            if (geoPosition is null)
                return Result.Failure("GeoPosition cannot be null.");
            if (GeoPosition == geoPosition)
                return Result.Success();

            GeoPosition = geoPosition;
            //todo event
            return Result.Success();
        }

        public Result UpdateGatheringPeriod(Guid userId, DateTimeRange gatheringPeriod)
        {
            if (userId != CreatorId)
                return Result.Failure("Only the creator can update the gathering period.");
            if (gatheringPeriod is null)
                return Result.Failure("GatheringPeriod cannot be null.");
            if (GatheringPeriod == gatheringPeriod)
                return Result.Success();

            GatheringPeriod = gatheringPeriod;
            // Todo event
            return Result.Success();
        }

    }
}
