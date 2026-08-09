using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;


namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public sealed class DateTimeRange : ValueObject
    {
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }

        private DateTimeRange(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }

        public static Result<DateTimeRange> Create(DateTime start, DateTime end)
        {
            if(start <= DateTime.UtcNow || end <= DateTime.UtcNow)
            {
                return Result.Failure<DateTimeRange>("Gathering cannot be scheduled in the past ");
            }

            if(end <= start)
            {
                return Result.Failure<DateTimeRange>("");
            }

            return Result.Success(new DateTimeRange(start, end));
        }


        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Start;
            yield return End;
        }
    }
}
