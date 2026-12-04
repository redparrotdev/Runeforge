using System;
using System.Collections.Generic;

namespace Runeforge.Engine.Rendering;

public sealed class RenderingPipeline : IDisposable
{
    private readonly List<IRenderer> _renderers = [];

    public RenderingPipeline(params IRenderer[] renderers)
    {
        foreach (var renderer in renderers)
        {
            AddRenderer(renderer);
        }
    }

    public void AddRenderer(IRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        ThrowIfRendererAlreadyExists(renderer);
        _renderers.Add(renderer);
        _renderers.Sort((a, b) => a.Order.CompareTo(b.Order));
    }

    public bool RemoveRenderer(IRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        return _renderers.Remove(renderer);
    }

    public void Draw(in RenderContext context)
    {
        foreach (var renderer in _renderers)
        {
            if (!renderer.IsActive) continue;
            renderer.Draw(context);
        }
    }

    public void Dispose()
    {
        foreach (var renderer in _renderers)
        {
            renderer.Dispose();
        }
    }

    private void ThrowIfRendererAlreadyExists(IRenderer renderer)
    {
        if (_renderers.Contains(renderer))
        {
            throw new InvalidOperationException($"Renderer of type {renderer.GetType().Name} already exists in the rendering pipeline.");
        }
    }
}
