using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Extensions.DependencyInjection;
using Strategy.Application.Interface;
using Strategy.Application.StrategyAttribute;

namespace Strategy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //Obtem todas as classes no DLL de application pqe IMessageStrategy está na aplication
        var strategyTypes = typeof(IMessageStrategy).Assembly
            .GetTypes()
            // Filtro classe atual é atribuível a partir de IMessageStrategy
            // Não é uma interface e não é abstract
            .Where(assembly => typeof(IMessageStrategy).IsAssignableFrom(assembly) &&
                        assembly is { IsInterface: false, IsAbstract: false });

        foreach (var strategy in strategyTypes)
        {
            // Tenta pegar o atributo das classes que tem IMessageStrategy como interface
            // se não existir então lança uma exception
            var attribute = strategy.GetCustomAttribute<StrategyKeyAttribute>()
                ?? throw new InvalidOperationException(
                    $"{strategy.Name} implementa IMessageStrategy mas não tem [StrategyKey].");

            // Injeta a classe 
            // AddKeyedScoped(Type serviceType, object? serviceKey, Type implementationType)
            // o retorno de "typeof(IMessageStrategy)" é um objeto Type
            // strategyTypes é um IEnumerable<Type>?
            services.AddKeyedScoped(typeof(IMessageStrategy), attribute.Key, strategy);
        }

        return services;
    }
}