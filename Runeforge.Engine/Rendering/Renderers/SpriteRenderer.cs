using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Runeforge.Engine.Core.Components;

namespace Runeforge.Engine.Rendering.Renderers;

public sealed class SpriteRenderer : IRenderer
{
    private readonly SpriteBatch _spriteBatch;
    private readonly ContentManager _contentManager;

    public bool IsActive { get; set; } = true;
    public int Order => 100;

    public SpriteRenderer(GraphicsDevice graphicsDevice, ContentManager contentManager)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _contentManager = contentManager;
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
            if (!string.IsNullOrWhiteSpace(sprite.TextureRef.Path))
            {
                sprite.TextureRef.Resolve(_contentManager);
            }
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
    }
}
