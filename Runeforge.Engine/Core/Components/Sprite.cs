using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Text.Json.Serialization;

namespace Runeforge.Engine.Core.Components;

public class Sprite : IComponent
{
    public AssetRef<Texture2D> Texture { get; set; }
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
        Texture = texture;
        SourceRectangle = sourceRectangle;
        Origin = origin;
    }
}
