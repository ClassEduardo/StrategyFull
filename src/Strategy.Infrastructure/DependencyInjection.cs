using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Strategy.Domain.Repository;
using Strategy.Infrastructure.Connection;
using Strategy.Infrastructure.Data;
using Strategy.Infrastructure.Interfaces;
using Strategy.Infrastructure.Repository;

namespace Strategy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MySqlConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString),
                mySqlOptions =>
                {
                    mySqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromMinutes(5),
                        errorNumbersToAdd: null
                    );
                }
            );

            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        });

        services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
        services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));

        return services;
    }
}