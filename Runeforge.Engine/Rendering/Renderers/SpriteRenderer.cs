using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Runeforge.Engine.Core.Components;

namespace Runeforge.Engine.Rendering.Renderers;

public sealed class SpriteRenderer : IRenderer
{
    private readonly SpriteBatch _spriteBatch;
    private readonly Texture2D _whitePixel;

    public bool IsActive { get; set; } = true;
    public int Order => 100;

    public SpriteRenderer(GraphicsDevice graphicsDevice)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _whitePixel = new Texture2D(graphicsDevice, 1, 1);
        _whitePixel.SetData([Color.White]);
    }

    public void Draw(in RenderContext context)
    {
        _spriteBatch.Begin(
            SpriteSortMode.Deferred
            , BlendState.AlphaBlend
            , SamplerState.PointClamp
            , DepthStencilState.None
            , RasterizerState.CullNone
            , null
            , context.ViewMatrix);

        foreach (var entity in context.Scene.Entities)
        {
            if (!entity.IsActive) continue;
            if (!entity.TryGetComponent<Sprite>(out var sprite)) continue;
            if (!sprite.IsVisible) continue;
            if (!sprite.TextureRef.IsValid()) continue;

            DrawSprite(sprite, entity.Transform);
        }

        _spriteBatch.End();
    }

    private void DrawSprite(Sprite sprite, Transform2D transform)
    {
        _spriteBatch.Draw(
            sprite
            , transform.Position
            , sprite.SourceRectangle
            , sprite.Color
            , transform.Rotation
            , sprite.Origin
            , transform.Scale
            , sprite.SpriteEffect
            , 0f);
    }

    public void Dispose()
    {
        _spriteBatch.Dispose();
        _whitePixel.Dispose();
    }
}
