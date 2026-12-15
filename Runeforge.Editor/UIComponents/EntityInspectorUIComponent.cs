using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.Events;
using Runeforge.Editor.Helpers;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using System;
using System.IO;
using System.Linq;

namespace Runeforge.Editor.UIComponents;

internal sealed class EntityInspectorUIComponent : UIComponentBase
{
    private readonly IEventsService _eventsService;

    private Entity _entity;

    public EntityInspectorUIComponent(IEventsService eventsService)
    {
        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;
    }

    protected override void DrawUI(GameTime gameTime)
    {
        ImGui.Begin("Inspector");
        DrawInspector();
        ImGui.End();
    }

    private void DrawInspector()
    {
        if (_entity is null)
        {
            ImGui.Text("No entity selected.");
            return;
        }

        ImGui.PushID($"#INSPECTOR_{_entity.Id}");

        var entityNameRef = _entity.Name;
        if (ImGui.InputText("Name", ref entityNameRef, 64))
        {
            _entity.Name = entityNameRef;
        }

        if (_entity.Transform is not null)
        {
            DrawComponent(nameof(Transform2D), DrawTransform2D, ImGuiTreeNodeFlags.SpanFullWidth | ImGuiTreeNodeFlags.DefaultOpen);
        }

        var flags = ImGuiTreeNodeFlags.SpanFullWidth;
        for (int i = 0; i < _entity.Components.Count; i++)
        {
            var entityComponent = _entity.Components.ElementAt(i);
            switch (entityComponent)
            {
                case Sprite sprite:
                    DrawComponent(nameof(Sprite), () => DrawSprite(sprite), flags);
                    continue;
                default:
                    DrawComponent($"Component: {entityComponent.GetType().Name}", null, flags);
                    continue;
            }
        }

        ImGui.PopID();
    }

    private void DrawTransform2D()
    {
        var positionRef = _entity.Transform.Position.ToNumerics();
        if (ImGui.InputFloat2("Position", ref positionRef))
        {
            _entity.Transform.Position = new Vector2(positionRef.X, positionRef.Y);
        }

        var rotationRef = _entity.Transform.Rotation;
        if (ImGui.InputFloat("Rotation", ref rotationRef))
        {
            _entity.Transform.Rotation = rotationRef;
        }

        var scaleRef = _entity.Transform.Scale.ToNumerics();
        if (ImGui.InputFloat2("Scale", ref scaleRef))
        {
            _entity.Transform.Scale = new Vector2(scaleRef.X, scaleRef.Y);
        }
    }

    private void DrawSprite(Sprite sprite)
    {
        ImGui.PushID(sprite.GetHashCode());

        var isVisibleRef = sprite.IsVisible;
        if (ImGui.Checkbox("Is visible", ref isVisibleRef))
        {
            sprite.IsVisible = isVisibleRef;
        }

        ImGui.Text($"Texture: {sprite.Texture.Path ?? "N/A"}");
        if (ImGui.BeginDragDropTarget())
        {
            unsafe
            {
                var payload = ImGui.AcceptDragDropPayload(DragAndDropPayload.ASSET_PAYLOAD_TYPE);
                if (payload.NativePtr != null && DragAndDropPayload.Payload is { } spriteNode)
                {
                    var assetPath = Path.ChangeExtension(spriteNode.FullPath, null);
                    sprite.Texture = assetPath;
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

    private void OnEvent(EditorEvent e)
    {
        if (e is EntitySelectedEvent entitySelectedEvent)
        {
            _entity = entitySelectedEvent.Data;
        }
    }

    private static void DrawComponent(string name, Action drawAction, ImGuiTreeNodeFlags flags)
    {
        if (ImGui.TreeNodeEx(name, flags, name))
        {
            drawAction?.Invoke();
            ImGui.TreePop();
        }
    }
}
