using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using Runeforge.Engine.Rendering;

namespace Runeforge.Editor.Rendering.Renderers;

internal sealed class EntityNameRenderer : IRenderer
{
    private readonly SpriteBatch _spriteBatch;
    private readonly SpriteFont _font;

    public bool IsActive { get; set; } = true;
    public int Order => 900;

    public EntityNameRenderer(GraphicsDevice graphicsDevice, ContentManager content)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _font = content.Load<SpriteFont>("Fonts/DefaultFont");
    }

    public void Draw(in RenderContext context)
    {
        _spriteBatch.Begin(transformMatrix: context.ViewMatrix);

        foreach (var entity in context.Scene.Entities)
        {
            var origin = GetNameOrigin(_font, entity);

            _spriteBatch.DrawString(
                _font
                , entity.Name
                , entity.Transform.Position
                , Color.White
                , 0f
                , origin
                , 1f
                , SpriteEffects.None
                , 0f);
        }

        _spriteBatch.End();
    }

    private static Vector2 GetNameOrigin(SpriteFont font, Entity entity)
    {
        var nameMeasure = font.MeasureString(entity.Name);
        var xOrigin = nameMeasure.X / 2f;
        if (!entity.TryGetComponent<Sprite>(out var sprite))
        {
            return new Vector2(xOrigin, nameMeasure.Y / 2f);
        }

        var yOrigin = sprite.Origin.Y - sprite.Height / 2 - nameMeasure.Y;
        return new Vector2(xOrigin, yOrigin);
    }

    public void Dispose()
    {
    }
}
