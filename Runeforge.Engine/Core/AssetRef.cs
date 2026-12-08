using Microsoft.Xna.Framework.Content;
using System.Text.Json.Serialization;

namespace Runeforge.Engine.Core;

public class AssetRef<T> where T: class
{
    [JsonIgnore] private T _cachedAsset;

    public string Path { get; set; }

    [JsonIgnore] public T Value => _cachedAsset;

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

    public bool IsValid() => !string.IsNullOrWhiteSpace(Path) && Value is not null;

    public static implicit operator AssetRef<T>(string path) => new(path);
}
