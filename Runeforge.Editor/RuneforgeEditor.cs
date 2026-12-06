using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Rendering;
using Runeforge.Editor.Rendering.Renderers;
using Runeforge.Engine.Core;
using Runeforge.Engine.Core.Components;
using Runeforge.Engine.Helpers;
using Runeforge.Engine.Rendering;
using Runeforge.Engine.Rendering.Renderers;
using System;
using System.IO;

namespace Runeforge.Editor;

public class RuneforgeEditor : Game
{
    private static readonly string NewProjectsFolder = Path.Combine(AppContext.BaseDirectory, "Projects");

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private RenderingPipeline _renderingPipeline;

    private GameProject _project;

    private ImGuiRenderer _imGui;
    private RenderTarget2D _sceneRenderTarget;
    private IntPtr _sceneTextureId;
    private bool _scenePreviewHovered;

    private SceneCamera2D _sceneCamera;
    private readonly float _cameraMoveSpeed = 500f;
    private Scene _currentScene;

    private Entity _selectedEntity;

    private bool _showNewProjectPopup = false;
    private const string _newProjectPopupId = "###NewProject";
    private string _newProjectNameRef = string.Empty;

    public RuneforgeEditor()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720
        };

        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        Window.Title = "Runeforge Editor";
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        var spriteRenderer = new SpriteRenderer(GraphicsDevice);
        var entityNameRenderer = new EntityNameRenderer(GraphicsDevice, Content);
        _renderingPipeline = new RenderingPipeline(spriteRenderer, entityNameRenderer);

        _imGui = new ImGuiRenderer(this);
        _imGui.RebuildFontAtlas();

        var io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
        io.FontGlobalScale = 1.25f;

        _sceneCamera = new SceneCamera2D();
        _currentScene = new Scene("Sample scene");
        var sampleCircle = TextureShapesHelper.Circle(GraphicsDevice, 24, Color.Red);
        var sampleSprite = new Sprite(sampleCircle);
        _currentScene.CreateEntity("Sample")
            .AddComponent(sampleSprite);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        var kbState = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || kbState.IsKeyDown(Keys.Escape))
            Exit();

        if (_scenePreviewHovered)
        {
            HandleScenePreviewInput(gameTime);
        }

        base.Update(gameTime);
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
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _imGui.BeforeLayout(gameTime);

        ImGui.DockSpaceOverViewport();
        DrawMenu();
        DrawNewProjectPopup();
        DrawHierarchy();
        DrawInspector();
        DrawScene((width, height) =>
        {
            if (_currentScene is null) return;

            var viewMatrix = _sceneCamera.GetViewMatrix(width, height);

            var renderContext = new RenderContext(GraphicsDevice, _currentScene, gameTime, viewMatrix);
            _renderingPipeline.Draw(in renderContext);
        });

        _imGui.AfterLayout();

        base.Draw(gameTime);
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
            ImGui.MenuItem("Open Project");

            ImGui.EndMenu();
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
            ImGui.InputText("Project name", ref _newProjectNameRef, 64);

            if (ImGui.Button("Create"))
            {
                var projectFolderPath = Path.Combine(NewProjectsFolder, _newProjectNameRef);
                _project = GameProject.Create(_newProjectNameRef, projectFolderPath);
                Window.Title = _project.Name;
                _newProjectNameRef = string.Empty;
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

        GraphicsDevice.SetRenderTarget(_sceneRenderTarget);
        GraphicsDevice.Clear(new Color(37, 40, 48));
        renderAction?.Invoke(width, height);
        GraphicsDevice.SetRenderTarget(null);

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

            _sceneRenderTarget = new RenderTarget2D(GraphicsDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None);
            _sceneTextureId = _imGui.BindTexture(_sceneRenderTarget);
        }
    }

    private void DrawHierarchy()
    {
        ImGui.Begin("Hierarchy");
        ImGui.TextDisabled("Scene");
        ImGui.Separator();

        // TODO: Refactor all this mess
        var scene = _currentScene;
        if (scene is null)
        {
            ImGui.End();
            return;
        }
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

    private static void DrawInspector()
    {
        ImGui.Begin("Inspector");

        ImGui.TextDisabled("Nothing selected.");

        ImGui.End();
    }
}
