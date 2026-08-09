using SpotGo.Domain.Profiles;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Application.Profiles.Queries.GetProfileById;
using SpotGo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace SpotGo.Infrastructure.Repositories
{
    public sealed class ProfileRepository : IProfileRepository
    {
        private readonly ApplicationDbContext _dbcontext;

        public ProfileRepository(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task AddProfileAsync(Profile profile, CancellationToken ct)
        {
            await _dbcontext.Profiles.AddAsync(profile, ct);
        }

        public async Task<Profile?> GetProfileByIdAsync(Guid userId, CancellationToken ct)
        {
            return await _dbcontext.Profiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);
        }

        public async Task<Profile?> GetTrackedProfileByIdAsync(Guid userId, CancellationToken ct)
        {
            return await _dbcontext.Profiles
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);
        }

    }
}
