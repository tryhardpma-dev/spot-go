using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpotGo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using SpotGo.Application.Common.Interfaces;
using SpotGo.Infrastructure.Repositories;
using SpotGo.Infrastructure.Services;
using Microsoft.Extensions.Logging;

namespace SpotGo.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options
                    .UseNpgsql(configuration.GetConnectionString("DatabaseConnection"))
                    .UseSnakeCaseNamingConvention()
                    .LogTo(Console.WriteLine, LogLevel.Information)
            );
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddSingleton<IJwtProvider, JwtService>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IProfileRepository, ProfileRepository>();
            services.AddScoped<IGatheringRepository, GatheringRepository>();
            

            return services;
        }
    }
}
