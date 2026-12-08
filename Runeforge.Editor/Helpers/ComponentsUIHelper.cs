using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using System;
using System.IO;

namespace Runeforge.Editor.Helpers;

internal static class ComponentsUIHelper
{
    public static void DrawComponentUI(IComponent component)
    {
        switch (component)
        {
            case Sprite sprite:
                DrawSpriteComponentUI(sprite);
                break;
            default:
                break;
        }
    }

    private static void DrawSpriteComponentUI(Sprite sprite)
    {
        ImGui.PushID(sprite.GetHashCode());

        var isVisibleRef = sprite.IsVisible;
        if (ImGui.Checkbox("Is visible", ref isVisibleRef))
        {
            sprite.IsVisible = isVisibleRef;
        }

        ImGui.Text($"Texture: {sprite.TextureRef.Path ?? "N/A"}");
        if (ImGui.BeginDragDropTarget())
        {
            unsafe
            {
                var payload = ImGui.AcceptDragDropPayload("ASSET_SPRITE");
                if (payload.NativePtr != null && DragAndDropPayload.Payload is { } spriteNode)
                {
                    var assetPath = Path.ChangeExtension(spriteNode.FullPath, null);
                    sprite.TextureRef = assetPath;
                    DragAndDropPayload.Payload = null;
                }
                ImGui.EndDragDropTarget();
            }
        }

        if (ImGui.BeginDragDropTarget())
        {
            ImGui.EndDragDropTarget();
        }
        

        var originRef = sprite.Origin.ToNumerics();
        if (ImGui.InputFloat2("Origin", ref originRef))
        {
            sprite.Origin = new Vector2(originRef.X, originRef.Y);
        }

        ImGui.Text($"Width: {sprite.Width}");
        ImGui.Text($"Height: {sprite.Height}");

        var colorRef = sprite.Color.ToVector4().ToNumerics();
        if (ImGui.ColorPicker4("Color", ref colorRef))
        {
            sprite.Color = new Color(colorRef.X, colorRef.Y, colorRef.Z, colorRef.W);
        }

        ImGui.Text("Source Rectangle");
        var sourceRectPosRef = sprite.SourceRectangle.Location.ToVector2().ToNumerics();
        if (ImGui.InputFloat2("Position", ref sourceRectPosRef))
        {
            var posVector = new Vector2(sourceRectPosRef.X, sourceRectPosRef.Y);
            sprite.SourceRectangle = new Rectangle(posVector.ToPoint(), sprite.SourceRectangle.Size);
        }

        var sourceRectSizeRef = sprite.SourceRectangle.Size.ToVector2().ToNumerics();
        if (ImGui.InputFloat2("Size", ref sourceRectSizeRef))
        {
            var sizeVector = new Vector2(sourceRectSizeRef.X, sourceRectSizeRef.Y);
            sprite.SourceRectangle = new Rectangle(sprite.SourceRectangle.Location, sizeVector.ToPoint());
        }

        ImGui.PopID();
    }
}
