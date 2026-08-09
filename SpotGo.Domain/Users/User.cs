using CSharpFunctionalExtensions;
using SpotGo.Domain.Common;
using SpotGo.Domain.DomainEvents.UserEvents;
using SpotGo.Domain.Interfaces;
using SpotGo.Domain.Users.Enums;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Domain.Users
{
    public class User : EntityBase, IAggregateRoot
    {
       
        public Email Email { get; private set; } = null!;
        public Password Password { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }
        public UserStatus Status { get; private set; } 
        public UserRole Role { get; private set; } = UserRole.User;

        protected User() { }

        private User(Email email, Password password)
        {
            Email = email;
            Password = password;
            CreatedAt = DateTime.UtcNow;
            Status = UserStatus.Unverified;
        }
        public static Result<User> Create(Email email, Password password)
        {
            if (email is null) return Result.Failure<User>("Email is required!");
            if (password is null) return Result.Failure<User>("Password is required!");    

            User user = new User(email, password);

            user.AddDomainEvent(new UserCreatedEvent(user.Id, user.Email.Value));

            return Result.Success(user);
        }



        public Result ChangePassword(Password newPassword)
        {
            if (newPassword is null)
                return Result.Failure("New password cannot be null!");

            if (Status == UserStatus.Blocked)
                return Result.Failure("Blocked user cannot change password!");

            if (Password == newPassword)
                return Result.Success();

            Password = newPassword;

            AddDomainEvent(new UserChangedPasswordEvent(Id));

            return Result.Success();
        }


        public Result ChangeEmail(Email newEmail)
        {
            if (newEmail is null) return Result.Failure("New email cannot be null!");
            if (Status == UserStatus.Blocked) return Result.Failure("Blocked user cannot change email!");
            if (Email == newEmail) return Result.Success();

            var oldEmail = Email;   

            Email = newEmail;
            Status = UserStatus.Unverified;

            AddDomainEvent(new UserChangedEmailEvent(Id, oldEmail.Value, Email.Value));

            return Result.Success();
        }

        public Result VerifyEmail()
        {
            if (Status == UserStatus.Blocked) return Result.Failure("Verification is unavailable, because user is blocked");

            if (Status != UserStatus.Unverified) return Result.Success();

            Status = UserStatus.Verified;

            AddDomainEvent(new UserVerifiedEmailEvent(Id));

            return Result.Success();
            
        }

        public void BlockUser()
        {
            if (Status == UserStatus.Blocked) return;  

            Status = UserStatus.Blocked;

            AddDomainEvent(new UserBlockedEvent(Id));
        }

        public void UnblockUser()
        {
            if (Status != UserStatus.Blocked) return;

            Status = UserStatus.Verified;
           
            AddDomainEvent(new UserUnblockedEvent(Id));
        }


    }
}
