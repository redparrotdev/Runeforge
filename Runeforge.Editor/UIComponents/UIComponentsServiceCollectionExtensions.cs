using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Linq;

namespace Runeforge.Editor.UIComponents;

internal static class UIComponentsServiceCollectionExtensions
{
    private static readonly Type _baseComponentType = typeof(UIComponentBase);

    public static IServiceCollection AddUIComponents(this IServiceCollection services)
    {
        services.AddUIComponentsFromAssembly();

        return services;
    }

    private static void AddUIComponentsFromAssembly(this IServiceCollection services)
    {
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes().Where(t => _baseComponentType.IsAssignableFrom(t) && !t.IsAbstract));

        foreach (var t in types)
        {
            services.AddSingleton(_baseComponentType, t);
        }
    }
}
