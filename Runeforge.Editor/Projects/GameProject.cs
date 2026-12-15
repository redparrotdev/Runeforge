using System.IO;
using System.Text.Json.Serialization;

namespace Runeforge.Editor.Projects;

public sealed class GameProject
{
    public int Version { get; set; } = 1;
    public string Name { get; set; } = string.Empty;
    [JsonIgnore] public string ProjectFolder { get; set; } = string.Empty;

    [JsonIgnore] public string ContentProjectName => $"{Name}.Content";
    [JsonIgnore] public string ScriptsProjectName => $"{Name}.Scripts";
    [JsonIgnore] public string BuildFolder => Path.Combine(ProjectFolder, "Build");
    [JsonIgnore] public string AssetsFolder => Path.Combine(ProjectFolder, ContentProjectName, "Assets");
    [JsonIgnore] public string ScenesFolder => Path.Combine(AssetsFolder, "Scenes");
}
