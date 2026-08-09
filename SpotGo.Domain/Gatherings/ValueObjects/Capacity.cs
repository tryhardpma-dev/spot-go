using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public sealed class Capacity : ValueObject
    {
        public int Value { get; private set; }
        private Capacity(int value)
        {
            Value = value;
        }

        public static Result<Capacity> Create(int value)
        {
            if (value <= 0)
            {
                return Result.Failure<Capacity>("Capacity must be greater than zero");
            }
            return Result.Success(new Capacity(value));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
