using Microsoft.EntityFrameworkCore; 
using SpotGo.Application.Common.Interfaces;
using SpotGo.Infrastructure.Persistence;
using SpotGo.Domain.Users;
using SpotGo.Domain.Users.ValueObjects;

namespace SpotGo.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> IsEmailUniqueAsync(string email, CancellationToken ct)
        {
            var emailVo = Email.Create(email).Value;

            var isUnique = await _dbContext.Users.AnyAsync(u => u.Email == emailVo, ct);

            return !isUnique;
        }

        public async Task AddUserAsync(User user, CancellationToken ct)
        {
            await _dbContext.Users.AddAsync(user, ct);
        }

        public async Task<User?> FindUserByEmailAsync(string email, CancellationToken ct)
        {
            var emailVo = Email.Create(email).Value;
            var user = await _dbContext.Users.FirstOrDefaultAsync(e => e.Email == emailVo, ct);

            return user;
        }

        public async Task<User?> GetTrackedUserByIdAsync(Guid userId, CancellationToken ct)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
		}

    }
}