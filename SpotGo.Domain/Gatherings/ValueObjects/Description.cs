using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public sealed class Description : ValueObject
    {

        public string Value { get; private set; } = null!;


        private Description(string value) { Value = value; }

        public static Result<Description> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Failure<Description>("Descriptiion must is not empty");
            }
            if (value.Length < 10)
            {
                return Result.Failure<Description>("Length of description must be at least 10 characters.");
            }

            return Result.Success(new Description(value));
        }



        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
