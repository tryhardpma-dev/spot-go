using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Profiles.ValueObjects
{
    public sealed class PhoneNumber : ValueObject
    {
        public string Value { get; private set; } = null!;
        private static readonly int MAX_LENGTH = 15;
        private static readonly string PhoneNumberPattern = @"^\+?[1-9]\d{1,14}$";
        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static Result<PhoneNumber> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Failure<PhoneNumber>("Phone number cannot be empty");
            }

            string formattedValue = value.Trim();

            if (formattedValue.Length > MAX_LENGTH)
            {
                return Result.Failure<PhoneNumber>("Phone number cannot exceed 15 characters");
            }
            if (!Regex.IsMatch(formattedValue, PhoneNumberPattern))
            {
                return Result.Failure<PhoneNumber>("Invalid data for attribute PhoneNumber");
            }
            return Result.Success(new PhoneNumber(formattedValue));
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
