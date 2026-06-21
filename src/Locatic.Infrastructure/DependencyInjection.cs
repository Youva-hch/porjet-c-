using Locatic.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Locatic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LocaticDbContext>(o => o.UseSqlite(connectionString));
        services.AddScoped<ILocaticRepository, LocaticRepository>();
        return services;
    }
}
