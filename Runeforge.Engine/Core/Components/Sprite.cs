using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Runeforge.Engine.Core.Components;

public class Sprite : IComponent
{
    public Texture2D Texture { get; init; }
    public Rectangle SourceRectangle { get; set; }
    public int Width => SourceRectangle.Width;
    public int Height => SourceRectangle.Height;
    public Vector2 Center => SourceRectangle.Size.ToVector2() / 2f;
    public Vector2 Origin { get; set; }
    public Color Color { get; set; } = Color.White;
    public SpriteEffects SpriteEffect { get; set; } = SpriteEffects.None;
    public bool IsVisible { get; set; } = true;

    public Sprite(Texture2D texture, Rectangle sourceRectangle, Vector2 origin)
    {
        Texture = texture;
        SourceRectangle = sourceRectangle;
        Origin = origin;
    }

    public Sprite(Texture2D texture) : this(texture, texture.Bounds, texture.Bounds.Size.ToVector2() / 2f)
    { }

    public Sprite(Texture2D texture, Vector2 origin) : this(texture, texture.Bounds, origin)
    { }

    public Sprite(Texture2D texture, Rectangle sourceRectangle) : this(texture, sourceRectangle, sourceRectangle.Size.ToVector2() / 2f)
    { }

    public static implicit operator Texture2D(Sprite sprite) => sprite.Texture;
}
