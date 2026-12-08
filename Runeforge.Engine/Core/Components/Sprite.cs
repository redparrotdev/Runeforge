using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text.Json.Serialization;

namespace Runeforge.Engine.Core.Components;

public class Sprite : IComponent
{
    public AssetRef<Texture2D>TextureRef { get; set; }
    [JsonIgnore] public Texture2D Texture => TextureRef.Value;
    public Rectangle SourceRectangle { get; set; }
    [JsonIgnore] public int Width => SourceRectangle.Width;
    [JsonIgnore] public int Height => SourceRectangle.Height;
    [JsonIgnore] public Vector2 Center => SourceRectangle.Size.ToVector2() / 2f;
    public Vector2 Origin { get; set; }
    public Color Color { get; set; } = Color.White;
    public SpriteEffects SpriteEffect { get; set; } = SpriteEffects.None;
    public bool IsVisible { get; set; } = true;

    public Sprite()
    {
    }

    public Sprite(AssetRef<Texture2D> texture, Rectangle sourceRectangle, Vector2 origin)
    {
        TextureRef = texture;
        SourceRectangle = sourceRectangle;
        Origin = origin;
    }

    public Sprite(AssetRef<Texture2D> texture) : this(texture, texture.Value.Bounds, texture.Value.Bounds.Size.ToVector2() / 2f)
    { }

    public Sprite(AssetRef<Texture2D> texture, Vector2 origin) : this(texture, texture.Value.Bounds, origin)
    { }

    public Sprite(AssetRef<Texture2D> texture, Rectangle sourceRectangle) : this(texture, sourceRectangle, sourceRectangle.Size.ToVector2() / 2f)
    { }

    public static implicit operator Texture2D(Sprite sprite) => sprite.Texture;
}
