using Runeforge.Engine.Data;
using Runeforge.Engine.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Runeforge.Engine.Core;

public sealed class Scene
{
    private readonly List<Entity> _entities = new();

    public string Name { get; set; }
    public IReadOnlyCollection<Entity> Entities => _entities.AsReadOnly();

    public Scene(string name)
    {
        Name = name;
    }

    public Entity CreateEntity(string name = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            name = EntityNameRandomizer.GenerateRandomName();
        }

        var entity = new Entity(name);
        _entities.Add(entity);
        return entity;
    }

    public void AddEntity(Entity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _entities.Add(entity);
    }

    public void RemoveEntity(Entity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _entities.Remove(entity);
    }

    public Entity FindEntityById(Guid id)
    {
        return _entities.FirstOrDefault(e => e.Id.Equals(id));
    }

    public Entity FindEntityByName(string name)
    {
        return _entities.FirstOrDefault(e => e.Name.Equals(name, StringComparison.Ordinal));
    }

    public void Clear()
    {
        _entities.Clear();
    }

    public static Scene CreateFromData(SceneData sceneData)
    {
        var scene = new Scene(sceneData.Name);

        return scene;
    }
}
