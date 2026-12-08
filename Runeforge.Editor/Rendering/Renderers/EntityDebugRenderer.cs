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
    private readonly Dictionary<(int, int), Texture2D> _boundRectsCache = [];
    private readonly Texture2D _entityPoint;

    private readonly GraphicsDevice _graphicsDevice;
    private readonly SpriteBatch _spriteBatch;
    private readonly SpriteFont _font;

    public bool IsActive { get; set; } = true;
    public int Order => 900;

    public EntityDebugRenderer(GraphicsDevice graphicsDevice, ContentManager content)
    {
        _graphicsDevice = graphicsDevice;
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _font = content.Load<SpriteFont>("Fonts/DefaultFont");
        _entityPoint = new Texture2D(_graphicsDevice, 9, 9);
        _entityPoint.SetData([.. Enumerable.Repeat(Color.White, 9 * 9)]);
    }

    public void Draw(in RenderContext context)
    {
        _spriteBatch.Begin(transformMatrix: context.ViewMatrix);

        foreach (var entity in context.Scene.Entities)
        {
            var origin = GetNameOrigin(_font, entity);

            var color = entity.IsActive ? Color.White : Color.Gray;

            DebugDrawBounds(entity);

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

    private void DebugDrawBounds(Entity entity)
    {
        Texture2D boundsTexture;
        Vector2 origin;

        if (!entity.TryGetComponent<Sprite>(out var sprite) || (sprite.Width == 0 || sprite.Height == 0))
        {
            boundsTexture = _entityPoint;
            origin = new Vector2(boundsTexture.Width / 2f, boundsTexture.Height / 2f);
        }
        else
        {
            var width = sprite.Width;
            var height = sprite.Height;

            boundsTexture = GetBoundsTexture(width, height);
            origin = sprite.Origin;
        }

        _spriteBatch.Draw(
            boundsTexture
            , entity.Transform.Position
            , null
            , Color.White
            , entity.Transform.Rotation
            , origin
            , entity.Transform.Scale
            , SpriteEffects.None
            , 0f);
    }

    private Texture2D GetBoundsTexture(int width, int height)
    {
        if (_boundRectsCache.TryGetValue((width, height), out var texture))
        {
            return texture;
        }

        var boundsTexture = TextureShapesHelper.OutlinedRectangle(_graphicsDevice, width, height, 1, Color.White);
        _boundRectsCache[(width, height)] = boundsTexture;

        return boundsTexture;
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
    }
}
