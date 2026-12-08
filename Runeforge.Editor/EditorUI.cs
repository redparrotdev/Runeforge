using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.Helpers;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Rendering;
using Runeforge.Editor.Rendering.Renderers;
using Runeforge.Editor.UIComponents;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using Runeforge.Engine.Helpers;
using Runeforge.Engine.Rendering;
using Runeforge.Engine.Rendering.Renderers;
using Runeforge.Engine.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Runeforge.Editor;

internal sealed class EditorUI
{
    private static readonly string NewProjectsFolder = Path.Combine(AppContext.BaseDirectory, "Projects");

    private readonly RuneforgeEditor _editor;
    private ContentManager _projectContentManager;

    private readonly List<UIComponentBase> _uiComponents = [];
    private BlockingTaskUIComponent _blockingTaskUI;
    private AssetsUIComponent _assetsUIComponent;

    private RenderingPipeline _renderingPipeline;
    private ComponentsDatabase _componentsDatabase;
    private SceneLoader _sceneLoader;

    private Scene _currentScene;
    private Entity _selectedEntity;
    private ImGuiRenderer _imGui;
    private RenderTarget2D _sceneRenderTarget;
    private IntPtr _sceneTextureId;
    private bool _scenePreviewHovered;

    private List<string> _projectScenesCollection = [];
    private List<string> _availableComponents = [];

    private SceneCamera2D _sceneCamera;
    private readonly float _cameraMoveSpeed = 500f;

    private bool _showNewProjectPopup = false;
    private bool _showOpenProjectPopup = false;
    private bool _showCreateNewScenePopup = false;
    private const string _newProjectPopupId = "###NewProject";
    private const string _openProjectPopupId = "###OpenProject";
    private const string _createNewScenePopupId = "###CreateNewScene";
    private string _projectNameRef = string.Empty;
    private string _sceneNameRef = string.Empty;

    public EditorUI(RuneforgeEditor editor)
    {
        _editor = editor;
    }

    public void Initialize()
    {
        _projectContentManager = new ContentManager(_editor.Services);
        var spriteRenderer = new SpriteRenderer(_editor.GraphicsDevice, _projectContentManager);
        var entityNameRenderer = new EntityDebugRenderer(_editor.GraphicsDevice, _editor.Content);
        _renderingPipeline = new RenderingPipeline(spriteRenderer, entityNameRenderer);

        _blockingTaskUI = new BlockingTaskUIComponent();
        _uiComponents.Add(_blockingTaskUI);
        _assetsUIComponent = new AssetsUIComponent();
        _uiComponents.Add(_assetsUIComponent);

        _componentsDatabase = new ComponentsDatabase();
        ReloadAvailableComponents();
        _sceneLoader = new SceneLoader(_componentsDatabase);

        _imGui = new ImGuiRenderer(_editor);
        _imGui.RebuildFontAtlas();

        var io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
        io.FontGlobalScale = 1.25f;

        _sceneCamera = new SceneCamera2D();
    }

    public void Update(GameTime gameTime)
    {
        if (_scenePreviewHovered)
        {
            HandleScenePreviewInput(gameTime);
        }

        foreach (var component in _uiComponents)
        {
            component.Update(gameTime);
        }
    }

    private void HandleScenePreviewInput(GameTime gameTime)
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
    }

    public void Draw(GameTime gameTime)
    {
        _imGui.BeforeLayout(gameTime);

        ImGui.DockSpaceOverViewport();
        DrawMenu();
        DrawNewProjectPopup();
        DrawOpenProjectPopup();
        DrawNewScenePopup();
        DrawHierarchy();
        DrawInspector();
        DrawScene((width, height) =>
        {
            if (_currentScene is null) return;

            var viewMatrix = _sceneCamera.GetViewMatrix(width, height);

            var renderContext = new RenderContext(_editor.GraphicsDevice, _currentScene, gameTime, viewMatrix);
            _renderingPipeline.Draw(in renderContext);
        });

        foreach (var component in _uiComponents)
        {
            component.Draw(gameTime);
        }

        _imGui.AfterLayout();
    }


    private void DrawMenu()
    {
        if (!ImGui.BeginMainMenuBar()) return;
        if (ImGui.BeginMenu("File"))
        {
            if (ImGui.MenuItem("New Project"))
            {
                _showNewProjectPopup = true;
            }
            if (ImGui.MenuItem("Open Project"))
            {
                _showOpenProjectPopup = true;
            }
            if (ImGui.MenuItem("Save") && _currentScene is { } scene)
            {
                var sceneFilePath = Path.Combine(_editor.Project.ScenesFolder, $"{scene.Name}.scene");
                SceneSerializer.SerializeScene(scene, sceneFilePath);
            }

            ImGui.EndMenu();
        }

        if (_editor.Project is not null && ImGui.BeginMenu("Scenes"))
        {
            if (ImGui.MenuItem("New scene"))
            {
                _showCreateNewScenePopup = true;
            }

            if (_projectScenesCollection.Count > 0)
            {
                for (int i = 0; i < _projectScenesCollection.Count; i++)
                {
                    var sceneName = _projectScenesCollection[i];
                    if (ImGui.MenuItem(sceneName))
                    {
                        var sceneFilePath = Path.Combine(_editor.Project.ScenesFolder, $"{sceneName}.scene");
                        _selectedEntity = null;
                        _currentScene = _sceneLoader.LoadScene(sceneFilePath);
                    }
                }
            }

            ImGui.EndMenu();
        }

        if (_editor.Project is not null && ImGui.MenuItem("Build project"))
        {
            _blockingTaskUI.StartTask("Building project...", () =>
            {
                GameProject.Build(_editor.Project);
                _assetsUIComponent.Refresh(_editor.Project);
            });
        }

        ImGui.EndMainMenuBar();
    }

    private void DrawNewProjectPopup()
    {
        if (_showNewProjectPopup)
        {
            ImGui.OpenPopup(_newProjectPopupId);
            _showNewProjectPopup = false;
        }

        bool opened = true;
        if (ImGui.BeginPopupModal(_newProjectPopupId, ref opened, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.InputText("Project name", ref _projectNameRef, 64);

            if (ImGui.Button("Create"))
            {
                var projectFolderPath = Path.Combine(NewProjectsFolder, _projectNameRef);
                _editor.Project = GameProject.Create(_projectNameRef, projectFolderPath);
                OnProjectChanged(_editor.Project);
                _projectNameRef = string.Empty;
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
        }
    }

    private void DrawOpenProjectPopup()
    {
        if (_showOpenProjectPopup)
        {
            ImGui.OpenPopup(_openProjectPopupId);
            _showOpenProjectPopup = false;
        }

        bool opened = true;
        if (ImGui.BeginPopupModal(_openProjectPopupId, ref opened, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.InputText("Project name", ref _projectNameRef, 64);

            if (ImGui.Button("Open"))
            {
                var path = Path.Combine(NewProjectsFolder, _projectNameRef, $"{_projectNameRef}.runeforge");
                _editor.Project = GameProject.Open(path);
                OnProjectChanged(_editor.Project);
                _projectNameRef = string.Empty;
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }
    }

    private void DrawNewScenePopup()
    {
        if (_showCreateNewScenePopup)
        {
            ImGui.OpenPopup(_createNewScenePopupId);
            _showCreateNewScenePopup = false;
        }

        bool opened = true;
        if (ImGui.BeginPopupModal(_createNewScenePopupId, ref opened, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.InputText("Scene name", ref _sceneNameRef, 64);
            if (ImGui.Button("Create"))
            {
                var scene = new Scene(_sceneNameRef);
                var sceneFilePath = Path.Combine(_editor.Project.ScenesFolder, $"{_sceneNameRef}.scene");
                SceneSerializer.SerializeScene(scene, sceneFilePath);
                _projectScenesCollection.Add(_sceneNameRef);
                _currentScene = scene;
                _sceneNameRef = string.Empty;
                ImGui.CloseCurrentPopup();
            }
            ImGui.EndPopup();
        }
    }

    private void DrawScene(Action<int, int> renderAction)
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
    }

    private void OnProjectChanged(GameProject project)
    {
        _editor.Window.Title = project.Name;
        _currentScene = null;
        _projectScenesCollection = [.. project.GetAllProjectScenes()];
        _projectContentManager.RootDirectory = Path.Combine(project.BuildFolder, "Content");
        _assetsUIComponent.Refresh(project);
    }

    private void ReloadAvailableComponents()
    {
        _componentsDatabase.Initialize();
        _availableComponents = _componentsDatabase.GetAllComponentsNames().Except([nameof(Transform2D)]).ToList();
    }

    private static void DrawComponentUI(string name, Action drawAction, ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None)
    {
        if (ImGui.CollapsingHeader(name, flags))
        {
            drawAction();
        }
    }
}
