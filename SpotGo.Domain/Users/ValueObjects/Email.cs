using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Users.ValueObjects
{
    public sealed class Email : ValueObject
    {
        public string Value { get; private set; } = null!;
        private static readonly string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        private Email(string value)
        {
            Value = value;  
        }

        public static Result<Email> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Failure<Email>("Email cannot be empty");
            }

            string formattedValue = value.Trim().ToLowerInvariant();

            if (!Regex.IsMatch(formattedValue, EmailPattern))
            {
                return Result.Failure<Email>("Invalid data for attribute Email");
            }

            return Result.Success(new Email(formattedValue));
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
