using Microsoft.Xna.Framework.Content;

namespace Runeforge.Engine.Core;

public struct AssetRef<T> where T: class
{
    public string Path { get; set; }

    public AssetRef(string path)
    {
        Path = path;
    }

    public T Resolve(ContentManager content)
    {
        return IsValid() ? content.Load<T>(Path) : null;
    }

    public readonly bool IsValid() => !string.IsNullOrWhiteSpace(Path);

    public static implicit operator AssetRef<T>(string path) => new(path);
}
