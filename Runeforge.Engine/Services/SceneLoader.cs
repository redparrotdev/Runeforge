using Runeforge.Engine.Core;
using Runeforge.Engine.Data;
using System;
using System.IO;
using System.Text.Json;

namespace Runeforge.Engine.Services;

public interface ISceneLoader
{
    Scene LoadScene(string sceneFilePath);
}

internal sealed class SceneLoader : ISceneLoader
{
    private readonly ComponentsDatabase _componentsDatabase;

    public SceneLoader(ComponentsDatabase componentsDatabase)
    {
        _componentsDatabase = componentsDatabase;
    }

    public Scene LoadScene(string sceneFilePath)
    {
        if (!File.Exists(sceneFilePath))
        {
            throw new FileNotFoundException($"The scene file '{sceneFilePath}' does not exist.");
        }

        var json = File.ReadAllText(sceneFilePath);
        var sceneData = JsonSerializer.Deserialize<SceneData>(json, EngineConstants.SerializerOptions)
                        ?? throw new InvalidOperationException($"Failed to deserialize the scene file '{sceneFilePath}'.");

        var scene = Scene.CreateFromData(sceneData);

        foreach (var entityData in sceneData.Entities)
        {
            var entity = Entity.CreateFromData(entityData);

            foreach (var componentData in entityData.Components)
            {
                var componentType = _componentsDatabase.GetComponentTypeByName(componentData.Name);
                if (componentType == null)
                {
                    throw new InvalidOperationException($"Component type '{componentData.Name}' not found in the components database.");
                }

                var component = (IComponent)JsonSerializer.Deserialize(componentData.Data, componentType, EngineConstants.SerializerOptions)
                                ?? throw new InvalidOperationException($"Failed to deserialize component '{componentData.Name}' for entity '{entity.Name}'.");
                entity.AddComponent(component);
            }

            scene.AddEntity(entity);
        }

        return scene;
    }
}
