using Runeforge.Engine.Core;
using Runeforge.Engine.Data;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Runeforge.Editor.Projects;

internal static class SceneSerializer
{
    public static void SerializeScene(Scene scene, string filePath)
    {
        var folder = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var sceneData = new SceneData
        {
            Name = scene.Name,
            Entities = [.. scene.Entities.Select(ConvertToEntityData)]
        };

        var json = JsonSerializer.Serialize(sceneData, RuneforgeEditor.SerializerOptions);
        File.WriteAllText(filePath, json);
    }

    private static EntityData ConvertToEntityData(this Entity entity)
    {
        var entityData = new EntityData
        {
            Id = entity.Id,
            Name = entity.Name,
            IsActive = entity.IsActive,
            Position = entity.Transform.Position,
            Rotation = entity.Transform.Rotation,
            Scale = entity.Transform.Scale,
            Components = [.. entity.Components.Select(ConvertToComponentData)]
        };

        return entityData;
    }

    private static ComponentData ConvertToComponentData(this IComponent component)
    {
        var componentType = component.GetType();
        var componentData = new ComponentData
        {
            Name = componentType.Name,
            Data = JsonSerializer.SerializeToNode(component, componentType, RuneforgeEditor.SerializerOptions)
        };

        return componentData;
    }
}
