using Microsoft.Extensions.DependencyInjection;
using Strategy.Application.Interface;

namespace Strategy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var strategies = typeof(IMessageStrategy)
            .Assembly
            .GetTypes()
            .Where(type =>
                typeof(IMessageStrategy).IsAssignableFrom(type) &&
                type is {IsInterface: false, IsAbstract: false});

        foreach (var strategy in strategies)
        {
            services.AddScoped(typeof(IMessageStrategy), strategy);
        }

        return services;
    }   
}