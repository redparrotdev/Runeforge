using System.Text.Json.Nodes;

namespace Runeforge.Engine.Data;

public sealed class ComponentData
{
    public string Name { get; set; }
    public JsonNode Data { get; set; }
}
