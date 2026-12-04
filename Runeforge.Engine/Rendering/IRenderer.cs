using System;

namespace Runeforge.Engine.Rendering;

public interface IRenderer : IDisposable
{
    bool IsActive { get; set; }
    int Order { get; }

    void Draw(in RenderContext context);
}
