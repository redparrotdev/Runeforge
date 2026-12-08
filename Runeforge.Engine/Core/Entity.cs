using Runeforge.Engine.Core.Components;
using Runeforge.Engine.Data;
using Runeforge.Engine.Helpers;
using System;
using System.Collections.Generic;

namespace Runeforge.Engine.Core;

public class Entity
{
    private readonly Dictionary<Type, IComponent> _components = new();

    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; }
    public bool IsActive { get; set; } = true;
    public Transform2D Transform { get; set; }
    public ICollection<IComponent> Components => _components.Values;

    public Entity(string name)
    {
        Name = name;
        Transform = new();
    }

    public Entity() : this(EntityNameRandomizer.GenerateRandomName())
    { }

    public Entity AddComponent<T>(T component) where T: class, IComponent
    {
        ArgumentNullException.ThrowIfNull(component);

        var componentType = component.GetType();
        _components[componentType] = component;

        return this;
    }

    public Entity AddComponent<T>(T component, Action<T> configureAction) where T : class, IComponent
    {
        ArgumentNullException.ThrowIfNull(configureAction);
        configureAction(component);
        var entity = AddComponent(component);
        return entity;
    }

    public Entity CreateComponent<T>() where T : class, IComponent, new()
    {
        var component = new T();
        return AddComponent(component);
    }

    public Entity CreateComponent<T>(Action<T> configureAction) where T : class, IComponent, new()
    {
        ArgumentNullException.ThrowIfNull(configureAction);
        var component = new T();
        configureAction(component);
        return AddComponent(component);
    }

    public T GetComponent<T>() where T : class, IComponent
    {
        if (TryGetComponent<T>(out var component))
        {
            return component;
        }

        throw new InvalidOperationException($"Component of type {typeof(T).Name} not found in entity {Name}.");
    }

    public bool TryGetComponent<T>(out T component) where T: class, IComponent
    {
        var componentType = typeof(T);
        if (_components.TryGetValue(componentType, out var existingComponent))
        {
            component = existingComponent as T;
            return true;
        }

        component = null;
        return false;
    }

    public bool HasComponent<T>() where T : class, IComponent
    {
        var componentType = typeof(T);
        return _components.ContainsKey(componentType);
    }

    public T RemoveComponent<T>() where T : class, IComponent
    {
        var componentType = typeof(T);
        if (_components.TryGetValue(componentType, out var existingComponent))
        {
            _components.Remove(componentType);
            return existingComponent as T;
        }

        return null;
    }

    public static Entity CreateFromData(EntityData entityData)
    {
        var entity = new Entity(entityData.Name)
        {
            Id = entityData.Id,
            IsActive = entityData.IsActive,
            Transform = new Transform2D
            {
                Position = entityData.Position,
                Rotation = entityData.Rotation,
                Scale = entityData.Scale
            }
        };

        return entity;
    }
}
