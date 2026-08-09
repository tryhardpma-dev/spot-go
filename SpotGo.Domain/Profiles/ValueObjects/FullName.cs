using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Profiles.ValueObjects
{
    public sealed class FullName : ValueObject
    {
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;

        private static readonly int MAX_LENGTH = 25;

        private FullName(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static Result<FullName> Create(string FirstName, string LastName)
        {
            if (string.IsNullOrWhiteSpace(FirstName) || FirstName.Length > MAX_LENGTH)
            {
                return Result.Failure<FullName>("Invalid data for atribute FirstName");
            }

            if(string.IsNullOrWhiteSpace(LastName) || LastName.Length > MAX_LENGTH)
            {
                return Result.Failure<FullName>("Invalid data for atribute LastName");
            }

            return Result.Success(new FullName(FirstName, LastName));
        }


        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }
    }
}
