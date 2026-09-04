using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Strategy.Application.Interface;
using Strategy.Application.StrategyAttribute;

namespace Strategy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var strategyTypes = typeof(IMessageStrategy).Assembly
            .GetTypes()
            .Where(assembly => typeof(IMessageStrategy).IsAssignableFrom(assembly) &&
                        assembly is { IsInterface: false, IsAbstract: false });

        foreach (var type in strategyTypes)
        {
            var attribute = type.GetCustomAttribute<StrategyKeyAttribute>()
                ?? throw new InvalidOperationException(
                    $"{type.Name} implementa IMessageStrategy mas não tem [StrategyKey].");

            services.AddKeyedScoped(typeof(IMessageStrategy), attribute.Key, type);
        }

        return services;
    }
}