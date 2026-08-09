using SpotGo.Application.Common.Interfaces;
using SpotGo.Domain.Users.ValueObjects;
using BCrypt;

namespace SpotGo.Infrastructure.Services
{
    public sealed class PasswordHasher : IPasswordHasher
    {
        public string Hash(Password password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password.Value, 12);  
        }

        public bool Verify(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
