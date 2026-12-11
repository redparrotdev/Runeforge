using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.UIComponents;
using System.Collections.Generic;

namespace Runeforge.Editor;

internal sealed class EditorUI
{
    private readonly RuneforgeEditor _editor;

    private readonly List<UIComponentBase> _uiComponents;
    private ImGuiRenderer _imGui;

    public EditorUI(
        RuneforgeEditor editor
        , IEnumerable<UIComponentBase> uiComponents)
    {
        _editor = editor;
        _uiComponents = [.. uiComponents];
    }

    public void Initialize()
    {
        _imGui = new ImGuiRenderer(_editor);
        _imGui.RebuildFontAtlas();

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

    /*private void HandleScenePreviewInput(GameTime gameTime)
    {
        var kbState = Keyboard.GetState();

        if (kbState.IsKeyDown(Keys.Home))
        {
            _sceneCamera.Reset();
        }

        var direction = Vector2.Zero;
        if (kbState.IsKeyDown(Keys.W)) direction.Y -= 1f;
        if (kbState.IsKeyDown(Keys.S)) direction.Y += 1f;
        if (kbState.IsKeyDown(Keys.A)) direction.X -= 1f;
        if (kbState.IsKeyDown(Keys.D)) direction.X += 1f;

        if (direction != Vector2.Zero)
        {
            direction.Normalize();
            _sceneCamera.Position += direction * _cameraMoveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        if (kbState.IsKeyDown(Keys.Q))
        {
            _sceneCamera.ZoomOut();
        }
        if (kbState.IsKeyDown(Keys.E))
        {
            _sceneCamera.ZoomIn();
        }
        if (kbState.IsKeyDown(Keys.F) && _selectedEntity is { } entity)
        {
            _sceneCamera.SetTo(entity.Transform.Position);
        }
    }*/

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

    /*private void DrawScene(Action<int, int> renderAction)
    {
        ImGui.Begin("Scene");

        var availableSize = ImGui.GetContentRegionAvail();
        var width = Math.Max(1, (int)availableSize.X);
        var height = Math.Max(1, (int)availableSize.Y);

        EnsureRenderTarget(width, height);

        _editor.GraphicsDevice.SetRenderTarget(_sceneRenderTarget);
        _editor.GraphicsDevice.Clear(new Color(37, 40, 48));
        renderAction?.Invoke(width, height);
        _editor.GraphicsDevice.SetRenderTarget(null);

        ImGui.Image(
            _sceneTextureId
            , availableSize
            , System.Numerics.Vector2.Zero
            , System.Numerics.Vector2.One
            , System.Numerics.Vector4.One
            , System.Numerics.Vector4.Zero);

        _scenePreviewHovered = ImGui.IsItemHovered();

        ImGui.End();

        void EnsureRenderTarget(int width, int height)
        {
            if (_sceneRenderTarget is { } target && target.Width == width && target.Height == height)
            {
                return;
            }

            _sceneRenderTarget?.Dispose();
            if (_sceneTextureId != IntPtr.Zero)
            {
                _imGui.UnbindTexture(_sceneTextureId);
                _sceneTextureId = IntPtr.Zero;
            }

            _sceneRenderTarget = new RenderTarget2D(_editor.GraphicsDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None);
            _sceneTextureId = _imGui.BindTexture(_sceneRenderTarget);
        }
    }

    private void DrawHierarchy()
    {
        ImGui.Begin("Hierarchy");

        var scene = _currentScene;
        if (scene is null)
        {
            ImGui.TextDisabled("No scene loaded.");
            ImGui.End();
            return;
        }

        ImGui.TextDisabled($"{scene.Name} ({scene.Entities.Count} entities)");
        ImGui.Separator();

        if (ImGui.Button("New Entity"))
        {
            var newEntity = scene.CreateEntity();
            _selectedEntity = newEntity;
        }

        if (_selectedEntity is not null)
        {
            ImGui.SameLine();
            if (ImGui.Button("Delete selected"))
            {
                _currentScene.RemoveEntity(_selectedEntity);
                _selectedEntity = null;
            }
        }

        ImGui.Separator();

        if (scene.Entities.Count == 0)
        {
            ImGui.TextDisabled("No entities yet.");
        }
        else
        {
            foreach (var entity in scene.Entities)
            {
                ImGui.PushID(entity.Id.ToString("N"));
                var isSelected = _selectedEntity?.Id == entity.Id;

                if (ImGui.Selectable(entity.Name, isSelected))
                {
                    _selectedEntity = entity;
                }
                ImGui.PopID();
            }
        }

        ImGui.End();
    }

    private void DrawInspector()
    {
        ImGui.Begin("Inspector");

        if (_selectedEntity is null)
        {
            ImGui.TextDisabled("Nothing selected.");
        }
        else
        {
            if (ImGui.BeginMenu("Add component..."))
            {
                foreach (var component in _availableComponents)
                {
                    if (ImGui.MenuItem(component))
                    {
                        var componentType = _componentsDatabase.GetComponentTypeByName(component);
                        var componentInstance = Activator.CreateInstance(componentType) as IComponent;
                        _selectedEntity.AddComponent(componentInstance);
                    }
                }

                ImGui.EndMenu();
            }
            ImGui.Separator();

            ImGui.PushID(_selectedEntity.Id.ToString("N"));

            var isActiveRef = _selectedEntity.IsActive;
            if (ImGui.Checkbox("Is Active", ref isActiveRef))
            {
                _selectedEntity.IsActive = isActiveRef;
            }

            DrawComponentUI(nameof(Transform2D), () =>
            {
                var posRef = _selectedEntity.Transform.Position.ToNumerics();
                if (ImGui.InputFloat2("Position", ref posRef))
                {
                    _selectedEntity.Transform.Position = new Vector2(posRef.X, posRef.Y);
                }

                var rotationRef = _selectedEntity.Transform.Rotation;
                if (ImGui.InputFloat("Rotation", ref rotationRef))
                {
                    _selectedEntity.Transform.Rotation = rotationRef;
                }

                var scaleRef = _selectedEntity.Transform.Scale.ToNumerics();
                if (ImGui.InputFloat2("Scale", ref scaleRef))
                {
                    _selectedEntity.Transform.Scale = new Vector2(scaleRef.X, scaleRef.Y);
                }
            }
            , ImGuiTreeNodeFlags.DefaultOpen);

            foreach (var component in _selectedEntity.Components)
            {
                var componentTypeName = component.GetType().Name;
                DrawComponentUI(componentTypeName, () => ComponentsUIHelper.DrawComponentUI(component));
            }

            ImGui.PopID();
        }

        ImGui.End();
    }*/
}
