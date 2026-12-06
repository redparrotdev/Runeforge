using Runeforge.Engine.Core;
using Runeforge.Engine.Data;
using System.IO;
using System.Text.Json;

namespace Runeforge.Editor.Projects;

internal static class SceneSerializer
{
    public static void SerializeScene(Scene scene, string filePath)
    {
        var sceneData = new SceneData
        {
            Name = scene.Name
        };

        var json = JsonSerializer.Serialize(sceneData, RuneforgeEditor.SerializerOptions);
        File.WriteAllText(filePath, json);
    }
}
