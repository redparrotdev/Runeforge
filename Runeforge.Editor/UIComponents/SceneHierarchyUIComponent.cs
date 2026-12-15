using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.Events;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;
using System.Linq;

namespace Runeforge.Editor.UIComponents;

internal sealed class SceneHierarchyUIComponent : UIComponentBase
{
    private readonly EditorState _editorState;
    private readonly IEventsService _eventsService;

    private Entity _selectedEntity;

    public SceneHierarchyUIComponent(
        EditorState editorState
        , IEventsService eventsService)
    {
        _editorState = editorState;
        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;
    }

    protected override void DrawUI(GameTime gameTime)
    {
        ImGui.Begin("Scene Hierarchy");
        DrawSceneHierarchy();
        ImGui.End();
    }

    private void DrawSceneHierarchy()
    {
        if (_editorState.Scene is not { } scene)
        {
            ImGui.Text("No scene loaded.");
            return;
        }

        ImGui.Text($"Scene: {scene.Name} ({scene.Entities.Count} entities)");

        if (ImGui.Button("Add entity"))
        {
            var entity = scene.CreateEntity();
            SetSelectedEntity(entity);
        }

        if (_selectedEntity is not null)
        {
            ImGui.SameLine();
            if (ImGui.Button("Delete selected"))
            {
                scene.RemoveEntity(_selectedEntity);
                SetSelectedEntity(null);
            }
        }

        ImGui.Separator();
        if (scene.Entities.Count == 0)
        {
            ImGui.Text("No entities in the scene.");
        }
        else
        {
            for (int i = 0; i < scene.Entities.Count; i++)
            {
                var entity = scene.Entities.ElementAt(i);
                var isSelected = _selectedEntity?.Id == entity.Id;
                if (ImGui.Selectable(entity.Name, isSelected))
                {
                    SetSelectedEntity(entity);
                }
            }
        }
        
    }

    private void SetSelectedEntity(Entity entity)
    {
        _selectedEntity = entity;
        _eventsService.PushEvent(new EntitySelectedEvent(entity));
    }

    private void OnEvent(EditorEvent e)
    {
        if (e is SceneChangedEvent)
        {
            _selectedEntity = null;
        }
    }
}
