using Microsoft.Xna.Framework;

namespace Runeforge.Editor.Rendering;

internal sealed class SceneCamera2D
{
    public Vector2 Position { get; set; } = Vector2.Zero;
    public float Rotation { get; set; } = 0f;
    public float Zoom { get; set; } = 1f;
    public float ZoomSpeed { get; set; } = 0.1f;

    public float MinZoom { get; set; } = 0.1f;
    public float MaxZoom { get; set; } = 10f;

    public Matrix GetViewMatrix(int viewportWidth, int viewportHeight)
    {
        var translation = Matrix.CreateTranslation(-Position.X, -Position.Y, 0f);
        var rotation = Matrix.CreateRotationZ(Rotation);
        var scale = Matrix.CreateScale(Zoom, Zoom, 1f);
        var origin = Matrix.CreateTranslation(viewportWidth / 2f, viewportHeight / 2f, 0f);
        return translation * rotation * scale * origin;
    }

    public Vector2 WorldToScreen(Vector2 worldPosition, int viewportWidth, int viewportHeight)
    {
        var viewMatrix = GetViewMatrix(viewportWidth, viewportHeight);
        return Vector2.Transform(worldPosition, viewMatrix);
    }

    public Vector2 ScreenToWorld(Vector2 screenPosition, int viewportWidth, int viewportHeight)
    {
        var viewMatrix = GetViewMatrix(viewportWidth, viewportHeight);
        var inverseViewMatrix = Matrix.Invert(viewMatrix);
        return Vector2.Transform(screenPosition, inverseViewMatrix);
    }

    public void SetTo(Vector2 target)
    {
        Position = target;
    }

    public void ZoomIn()
    {
        Zoom += ZoomSpeed;
        if (Zoom > MaxZoom)
        {
            Zoom = MaxZoom;
        }
    }

    public void ZoomOut()
    {
        Zoom -= ZoomSpeed;
        if (Zoom < MinZoom)
        {
            Zoom = MinZoom;
        }
    }

    public void Reset()
    {
        Position = Vector2.Zero;
        Rotation = 0f;
        Zoom = 1f;
    }
}
