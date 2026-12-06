using Microsoft.Xna.Framework.Content;
using System.Text.Json.Serialization;

namespace Runeforge.Engine.Core;

public struct AssetRef<T> where T: class
{
    [JsonIgnore] private T _cachedAsset;

    public string Path { get; set; } = string.Empty;

    [JsonIgnore] public readonly T Value => _cachedAsset;

    public AssetRef(string path)
    {
        Path = path;
        _cachedAsset = null;
    }

    public void Resolve(ContentManager content)
    {
        if (_cachedAsset is not null) return;
        _cachedAsset = content.Load<T>(Path);
    }

    public readonly bool IsValid() => !string.IsNullOrWhiteSpace(Path) && Value is not null;

    public static implicit operator AssetRef<T>(string path) => new(path);
}
