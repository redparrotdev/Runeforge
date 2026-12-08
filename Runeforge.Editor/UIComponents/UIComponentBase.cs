using ImGuiNET;
using Microsoft.Xna.Framework;
using System;

namespace Runeforge.Editor.UIComponents;

internal abstract class UIComponentBase
{
    public readonly string Id = Guid.CreateVersion7().ToString();

    public virtual void Update(GameTime gameTime)
    { }

    public void Draw(GameTime gameTime)
    {
        ImGui.PushID(Id);
        DrawUI(gameTime);
        ImGui.PopID();
    }

    protected abstract void DrawUI(GameTime gameTime);
}
