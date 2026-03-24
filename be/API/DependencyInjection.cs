using Application.Builders;
using Application.Builders.Interfaces;
using Application.Factories;
using Application.Factories.Interfaces;
using Domain.Actions;
using Domain.RNG;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Repositories.Interfaces;

namespace API;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddSimulationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddSingleton<ISimulationRepository>(sp => 
            new SimulationRepository(connectionString)
        );
        
        services.AddScoped<ISimulationBuilder, SimulationBuilder>();
        services.AddScoped<IAgentBuilder, AgentBuilder>();
        services.AddScoped<IRNG, RNG>();
        services.AddScoped<IRequestResolverFactory, RequestResolverFactory>();
        services.AddScoped<IFieldFactory>(serviceProvider => 
            new FieldFactory(serviceProvider.GetRequiredService<IRNG>()));

        services.AddScoped<IActionBuilder, ActionBuilder>();
        services.AddScoped<IConditionFactory, ConditionFactory>();
        services.AddScoped<IEffectFactory, EffectFactory>();
        services.AddScoped<ITargetSelectorFactory, TargetSelectorFactory>();

        return services;
    }
}