using Microsoft.Extensions.DependencyInjection;
using Runeforge.Engine.Services;

namespace Runeforge.Engine.Extensions;

public static class EngineServicesServiceCollectionExtensions
{
    public static IServiceCollection AddEngineServices(this IServiceCollection services)
    {
        services.AddSingleton<IComponentsDatabase, ComponentsDatabase>();
        services.AddSingleton<ISceneLoader, SceneLoader>();

        return services;
    }
}
