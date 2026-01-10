using BlueOrbit.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace BlueOrbit.Domain;

public static class DependencyInjection
{
    public static void AddDomain(this IServiceCollection services, string dbConnectionStr)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(dbConnectionStr));
    }
}
