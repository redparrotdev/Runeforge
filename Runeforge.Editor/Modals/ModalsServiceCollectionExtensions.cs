using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Runeforge.Editor.Modals;

internal static class ModalsServiceCollectionExtensions
{
    public static IServiceCollection AddModalsFromAssembly(this IServiceCollection services)
    {
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => t.BaseType?.IsGenericType == true &&
                        t.BaseType.GetGenericTypeDefinition() == typeof(ModalBase<>));
        
        foreach (var modalType in types)
        {
            services.AddSingleton(modalType);
        }

        return services;
    }
}
