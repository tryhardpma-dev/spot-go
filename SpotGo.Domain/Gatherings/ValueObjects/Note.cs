using CSharpFunctionalExtensions;
using ValueObject  = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public class Note : ValueObject
    {
        public string Value { get; private set; } = null!;

        private Note(string value) { Value = value; }

        public static Result<Note> Create (string value)
        {
            if(value.Length > 200)
            {
                return Result.Failure<Note>("");
            }

            var formattedValue = value.Trim();

            return Result.Success(new Note(formattedValue));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
