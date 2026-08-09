using SpotGo.Domain.Users;
using SpotGo.Domain.Users.ValueObjects;


namespace SpotGo.Application.Common.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> IsEmailUniqueAsync(string email, CancellationToken ct);
        Task AddUserAsync(User user, CancellationToken ct);

        Task<User?> FindUserByEmail(string email, CancellationToken ct);
    }
}