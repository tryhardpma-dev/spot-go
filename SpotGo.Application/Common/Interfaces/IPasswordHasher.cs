using SpotGo.Domain.Users.ValueObjects;
using CSharpFunctionalExtensions;
namespace SpotGo.Application.Common.Interfaces
{
    public interface IPasswordHasher
    {
        string Hash(Password password);

        bool Verify(string password, string hashedPassword); 
    }



}
