using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Runeforge.Engine.Core;

namespace Runeforge.Engine.Rendering;

public readonly record struct RenderContext(
    GraphicsDevice GraphicsDevice
    , Scene Scene
    , GameTime GameTime
    , Matrix? ViewMatrix);
