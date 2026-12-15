using Runeforge.Engine.Converters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Runeforge.Engine;

public static class EngineConstants
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new Vector2JsonConverter(),
            new PointJsonConverter(),
            new JsonStringEnumConverter()
        }
    };
}
