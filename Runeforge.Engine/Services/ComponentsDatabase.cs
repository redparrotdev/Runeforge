using Runeforge.Engine.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Runeforge.Engine.Services;

public sealed class ComponentsDatabase
{
    private static readonly Type _componentType = typeof(IComponent);

    private Dictionary<string, Type> _typesCache = [];

    public void Initialize()
    {
        _typesCache = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes().Where(t => _componentType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract))
            .ToDictionary(t => t.Name, t => t);
    }

    public IEnumerable<string> GetAllComponentsNames()
    {
        return _typesCache.Values.Select(t => t.Name);
    }

    public Type GetComponentTypeByName(string componentName)
    {
        return _typesCache.TryGetValue(componentName, out var type) ? type : null;
    }
}
