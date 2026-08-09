using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;
using ValueObject = SpotGo.Domain.Common.ValueObject;

namespace SpotGo.Domain.Users.ValueObjects
{
    public sealed class Password : ValueObject
    {
        public string Value { get; private set; } = null!;
        private static readonly string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
        private static readonly int MIN_LENGTH = 8;
        private Password(string value)
        {
            Value = value;
        }

        public static Result<Password> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result.Failure<Password>("Password cannot be empty");
            }
            string formattedValue = value.Trim();
            if (formattedValue.Length < MIN_LENGTH)
            {
                return Result.Failure<Password>("Password length must be 8 symbols");
            }
            if (!Regex.IsMatch(formattedValue, PasswordPattern))
            {
                return Result.Failure<Password>("Invalid data for attribute Password. Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
            }
            return Result.Success(new Password(formattedValue));
        }

        public static Result<Password> CreateFromHash(string hashedValue)
        {
            if (string.IsNullOrWhiteSpace(hashedValue))
            {
                return Result.Failure<Password>("Password cannot be empty");
            }
            return Result.Success(new Password(hashedValue));
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
