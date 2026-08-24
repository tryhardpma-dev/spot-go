using SpotGo.Application.Common.Interfaces;
using SpotGo.Infrastructure.Persistence;
using SpotGo.Domain.Gatherings;
using Microsoft.EntityFrameworkCore;

namespace SpotGo.Infrastructure.Repositories
{
    public sealed class GatheringRepository : IGatheringRepository
    {
        private readonly ApplicationDbContext _dbcontext;

        public GatheringRepository(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Gathering?> GetGatheringByIdAsync(Guid gatheringId, CancellationToken ct)
        {
            return await _dbcontext.Gatherings.AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == gatheringId, ct);
        }

        public async Task<Gathering?> GetTrackedGatheringByIdAsync(Guid gatheringId, CancellationToken ct)
        {
            return await _dbcontext.Gatherings
                .FirstOrDefaultAsync(g => g.Id == gatheringId, ct);
        }

        public async Task AddGatheringAsync(Gathering gathering, CancellationToken ct)
        {
            await _dbcontext.Gatherings.AddAsync(gathering, ct);
        }
    }
}
