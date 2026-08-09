using Microsoft.EntityFrameworkCore;
using SpotGo.Domain.Users;
using SpotGo.Domain.Gatherings;
using SpotGo.Domain.Profiles;

namespace SpotGo.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Gathering> Gatherings => Set<Gathering>();
        public DbSet<Profile> Profiles => Set<Profile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
