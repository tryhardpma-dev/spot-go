using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Gatherings.ValueObjects
{
    public sealed class GeoPosition : ValueObject
    {
        public double Latitude { get; private set; }
        public double Longitude { get; private set; } 

        private GeoPosition(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
        public static Result<GeoPosition> Create(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90)
            {
                return Result.Failure<GeoPosition>("Invalid data for attribute Latitude");
            }
            if (longitude < -180 || longitude > 180)
            {
                return Result.Failure<GeoPosition>("Invalid data for attribute Longitude");
            }
            return Result.Success(new GeoPosition(latitude, longitude));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Latitude;
            yield return Longitude;
        }
    }
}
