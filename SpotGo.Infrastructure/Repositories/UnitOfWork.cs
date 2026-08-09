using Microsoft.EntityFrameworkCore;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Infrastructure.Persistence;

namespace SpotGo.Infrastructure.Repositories
{
    public sealed class UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext _dbContext;
        

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
