using Microsoft.Xna.Framework;

namespace Runeforge.Engine.Core.Components;

public class Transform2D : IComponent
{
    public Vector2 Position { get; set; } = Vector2.Zero;
    public float Rotation { get; set; } = 0f;
    public Vector2 Scale { get; set; } = Vector2.One;
}
