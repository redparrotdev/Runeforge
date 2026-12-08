using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Runeforge.Editor.Projects;

internal static class GameProjectExtensions
{
    public static IEnumerable<string> GetAllProjectScenes(this GameProject project)
    {
        if (!Directory.Exists(project.ScenesFolder)) return [];

        var sceneFiles = Directory.GetFiles(project.ScenesFolder, "*.scene", SearchOption.TopDirectoryOnly);

        return sceneFiles.Select(p => Path.GetFileNameWithoutExtension(p));
    }
}
