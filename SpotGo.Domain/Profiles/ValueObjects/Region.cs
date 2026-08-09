using CSharpFunctionalExtensions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Profiles.ValueObjects
{
    public sealed class Region : ValueObject
    {
        public string City { get; private set; } = null!;
        public string Country { get; private set; } = null!;

        private Region(string city, string country)
        {
            City = city;
            Country = country;
        }

        public static Result<Region> Create(string city, string country)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return Result.Failure<Region>("Invalid data for atribute City");
            }
            if (string.IsNullOrWhiteSpace(country))
            {
                return Result.Failure<Region>("Invalid data for atribute Country");
            }
            return Result.Success(new Region(city, country));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return City;
            yield return Country;
        }
    }
}
