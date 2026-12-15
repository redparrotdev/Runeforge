using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.UIComponents;
using System.Collections.Generic;

namespace Runeforge.Editor;

internal sealed class EditorUI
{
    private readonly ImGuiRenderer _imGui;

    private readonly List<UIComponentBase> _uiComponents;

    public EditorUI(
        ImGuiRenderer imGui
        , IEnumerable<UIComponentBase> uiComponents)
    {
        _imGui = imGui;
        _uiComponents = [.. uiComponents];
    }

    public void Initialize()
    {
        var io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
        io.FontGlobalScale = 1.25f;
    }

    public void Update(GameTime gameTime)
    {
        foreach (var component in _uiComponents)
        {
            component.Update(gameTime);
        }
    }

    public void Draw(GameTime gameTime)
    {
        _imGui.BeforeLayout(gameTime);
        ImGui.DockSpaceOverViewport();

        foreach (var component in _uiComponents)
        {
            component.Draw(gameTime);
        }

        _imGui.AfterLayout();
    }
}
