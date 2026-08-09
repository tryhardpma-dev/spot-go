using CSharpFunctionalExtensions;
using SpotGo.Domain.Common;
using SpotGo.Domain.DomainEvents.ProfileEvents;
using SpotGo.Domain.Interfaces;
using SpotGo.Domain.Profiles.ValueObjects;



namespace SpotGo.Domain.Profiles
{
    public sealed class Profile : EntityBase, IAggregateRoot
    {
        public FullName FullName { get; private set; } = null!;
        public PhoneNumber PhoneNumber { get; private set; } = null!;
        public Region Region { get; private set; } = null!;
        public Guid UserId { get; private set; }

        private Profile() { }
        private Profile(Guid userId, FullName fullName, PhoneNumber phoneNumber, Region region)
        {
            UserId = userId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
            Region = region;
        }

        public static Result<Profile> Create(Guid userId, FullName fullName, PhoneNumber phoneNumber, Region region)
        {
            if (userId == Guid.Empty) return Result.Failure<Profile>("UserId cannot be empty");
            if (fullName is null) return Result.Failure<Profile>("First and last name is required!");
            if (phoneNumber is null) return Result.Failure<Profile>("Phone number is required!");
            if (region is null) return Result.Failure<Profile>("Region is required!");

            var profile = new Profile(userId, fullName, phoneNumber, region);
            profile.AddDomainEvent(new ProfileCreatedEvent(userId));
            
            return Result.Success(profile);
        }

        public Result ChangeName(FullName fullName)
        {
            if (fullName is null)
                return Result.Failure("First and last name cannot be null!");

            if (FullName == fullName)
                return Result.Success();

            FullName = fullName;

            AddDomainEvent(new ProfileChangedNameEvent(UserId, FullName));

            return Result.Success();
        }

        public Result MoveToRegion(Region region)
        {
            if (region is null)
                return Result.Failure("Region cannot be null!");

            if (Region == region)
                return Result.Success();

            Region = region;

            AddDomainEvent(new ProfileMovedToRegionEvent(UserId, Region));

            return Result.Success();
        }

        public Result UpdatePhoneNumber(PhoneNumber phoneNumber)
        {
            if (phoneNumber is null) return Result.Failure("Phone number cannot be empty");

            if(PhoneNumber == phoneNumber)
                return Result.Success();

            PhoneNumber = phoneNumber;

            AddDomainEvent(new ProfileUpdatedPhoneNumberEvent(UserId, PhoneNumber));

            return Result.Success();
        }
    }
}
