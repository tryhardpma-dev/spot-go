using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public sealed class Title : ValueObject
    {

        public string Value { get; private set; } = null!;


        private Title(string value) { Value = value; }

        public static Result<Title> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Failure<Title>("Title must is not null");
            }
            if(value.Length < 5 || value.Length > 30)
            {
                return Result.Failure<Title>("Length of title must be from 5 until 30 characters");
            }

            return Result.Success(new Title(value));
        }



        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
