using System.Collections.Generic;

namespace Runeforge.Engine.Data;

public class SceneData
{
    public string Name { get; set; }
    public List<EntityData> Entities { get; set; } = [];
}
