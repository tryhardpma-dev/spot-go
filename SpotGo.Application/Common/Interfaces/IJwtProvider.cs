using SpotGo.Domain.Users;

namespace SpotGo.Application.Common.Interfaces
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }
}
