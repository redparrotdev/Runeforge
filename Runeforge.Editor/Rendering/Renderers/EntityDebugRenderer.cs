using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using Runeforge.Engine.Helpers;
using Runeforge.Engine.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Runeforge.Editor.Rendering.Renderers;

internal sealed class EntityDebugRenderer : IRenderer
{
    private readonly SpriteBatch _spriteBatch;
    private readonly SpriteFont _font;
    private readonly Texture2D _pixel;

    public bool IsActive { get; set; } = true;
    public int Order => 900;

    public EntityDebugRenderer(GraphicsDevice graphicsDevice, ContentManager content)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _font = content.Load<SpriteFont>("Fonts/DefaultFont");
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public void Draw(in RenderContext context)
    {
        _spriteBatch.Begin(transformMatrix: context.ViewMatrix);

        foreach (var entity in context.Scene.Entities)
        {
            var origin = GetNameOrigin(_font, entity);

            var color = entity.IsActive ? Color.White : Color.Gray;

            DebugDrawBounds(entity, 1, Color.White);

            _spriteBatch.DrawString(
                _font
                , entity.Name
                , entity.Transform.Position
                , color
                , 0f
                , origin
                , 1f
                , SpriteEffects.None
                , 0f);
        }

        _spriteBatch.End();
    }

    private void DebugDrawBounds(Entity entity, int thickness, Color color)
    {
        Rectangle bounds;
        Vector2 origin;
        if (!entity.TryGetComponent<Sprite>(out var sprite) || (sprite.Width == 0 || sprite.Height == 0))
        {
            bounds = new Rectangle(entity.Transform.Position.ToPoint(), new Point(12, 12));
            origin = new Vector2(6, 6);
        }
        else
        {
            bounds = new Rectangle(entity.Transform.Position.ToPoint(), sprite.SourceRectangle.Size);
            origin = sprite.Origin;
        }

        Vector2 pos = new Vector2(bounds.X, bounds.Y);
        Vector2 size = new Vector2(bounds.Width, bounds.Height);
        Matrix rot = Matrix.CreateRotationZ(entity.Transform.Rotation);

        Vector2 topLeft = pos + Vector2.Transform(-origin, rot);
        Vector2 topRight = pos + Vector2.Transform(new Vector2(size.X - origin.X, -origin.Y), rot);
        Vector2 bottomLeft = pos + Vector2.Transform(new Vector2(-origin.X, size.Y - origin.Y), rot);

        // Top
        _spriteBatch.Draw(
            _pixel
            , topLeft
            , null
            , color
            , entity.Transform.Rotation
            , Vector2.Zero
            , new Vector2(size.X, thickness)
            , SpriteEffects.None
            , 0f);

        // Bottom
        _spriteBatch.Draw(
            _pixel
            , bottomLeft
            , null
            , color
            , entity.Transform.Rotation
            , Vector2.Zero
            , new Vector2(size.X, thickness)
            , SpriteEffects.None
            , 0f);

        // Left
        _spriteBatch.Draw(
            _pixel
            , topLeft
            , null
            , color
            , entity.Transform.Rotation
            , Vector2.Zero
            , new Vector2(thickness, size.Y)
            , SpriteEffects.None
            , 0f);

        // Right
        _spriteBatch.Draw(
            _pixel
            , topRight
            , null
            , color
            , entity.Transform.Rotation
            , Vector2.Zero
            , new Vector2(thickness, size.Y)
            , SpriteEffects.None
            , 0f);
    }

    private static Vector2 GetNameOrigin(SpriteFont font, Entity entity)
    {
        var nameMeasure = font.MeasureString(entity.Name);
        var xOrigin = nameMeasure.X / 2f;
        if (!entity.TryGetComponent<Sprite>(out var sprite))
        {
            return new Vector2(xOrigin, nameMeasure.Y / 2f);
        }

        var yOrigin = sprite.Origin.Y - sprite.Height - nameMeasure.Y / 2;
        return new Vector2(xOrigin, yOrigin);
    }

    public void Dispose()
    {
        _pixel.Dispose();
    }
}
