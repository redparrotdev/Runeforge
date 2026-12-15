using Runeforge.Engine.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Runeforge.Engine.Services;

public interface IComponentsDatabase
{
    void Reload();
    IEnumerable<ComponentInfo> GetAllComponents();
    Type GetComponentTypeByName(string componentName);
}

public sealed class ComponentInfo
{
    public required string Name { get; init; }
    public required Type Type { get; init; }
    public bool IsScript { get; init; } = false;
}

internal sealed class ComponentsDatabase : IComponentsDatabase
{
    private static readonly Type _componentType = typeof(IComponent);

    private Dictionary<string, ComponentInfo> _infoCache = [];

    public void Reload()
    {
        _infoCache = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes().Where(t => _componentType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract))
            .ToDictionary(t => t.Name, t =>
            {
                var isScript = false;
                return new ComponentInfo { Name = t.Name, Type = t, IsScript = isScript };
            });
    }

    public IEnumerable<ComponentInfo> GetAllComponents()
    {
        return _infoCache.Values;
    }

    public Type GetComponentTypeByName(string componentName)
    {
        return _infoCache.TryGetValue(componentName, out var info) ? info.Type : null;
    }
}
