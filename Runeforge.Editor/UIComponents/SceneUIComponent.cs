using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.Events;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.Rendering;
using Runeforge.Editor.Rendering.Renderers;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;
using Runeforge.Engine.Rendering;
using Runeforge.Engine.Rendering.Renderers;
using System;
using System.IO;

namespace Runeforge.Editor.UIComponents;

internal sealed class SceneUIComponent : UIComponentBase
{
    private readonly RuneforgeEditor _editor;
    private readonly EditorState _editorState;
    private readonly ImGuiRenderer _imGui;
    private readonly IEventsService _eventsService;
    private readonly GraphicsDevice _graphicsDevice;
    private readonly ContentManager _sceneContentManager;
    private readonly SceneCamera2D _sceneCamera;
    private readonly RenderingPipeline _renderingPipeline;

    private readonly float _cameraMoveSpeed = 500f;

    private RenderTarget2D _sceneRenderTarget;
    private IntPtr _sceneTextureId;
    private bool _scenePreviewHovered;

    private Entity _selectedEntity;

    public SceneUIComponent(
        RuneforgeEditor editor
        , EditorState editorState
        , ImGuiRenderer imGui
        , IEventsService eventsService
        , GraphicsDevice graphicsDevice)
    {
        _editor = editor;
        _editorState = editorState;
        _imGui = imGui;

        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;

        _graphicsDevice = graphicsDevice;

        _sceneContentManager = new ContentManager(_editor.Services);

        _sceneCamera = new SceneCamera2D();
        _renderingPipeline = new RenderingPipeline();
        _renderingPipeline.AddRenderer(new SpriteRenderer(_graphicsDevice, _sceneContentManager));
        _renderingPipeline.AddRenderer(new EntityDebugRenderer(_graphicsDevice, _editor.Content));
    }

    public override void Update(GameTime gameTime)
    {
        if (_scenePreviewHovered)
        {
            HandleScenePreviewInput(gameTime);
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

    protected override void DrawUI(GameTime gameTime)
    {
        ImGui.Begin("Scene");
        
        Action<int, int> drawAction = null;
        if (_editorState.Scene is { } scene)
        {
            drawAction = (width, height) =>
            {
                var viewMatrix = _sceneCamera.GetViewMatrix(width, height);
                var renderContext = new RenderContext
                {
                    GameTime = gameTime,
                    Scene = scene,
                    ViewMatrix = viewMatrix,
                    GraphicsDevice = _graphicsDevice
                };

                _renderingPipeline.Draw(in renderContext);
            };
        }

        DrawScene(drawAction);

        ImGui.End();
    }

    private void DrawScene(Action<int, int> drawAction)
    {
        var availableSize = ImGui.GetContentRegionAvail();
        var width = Math.Max(1, (int)availableSize.X);
        var height = Math.Max(1, (int)availableSize.Y);

        EnsureRenderTarget(width, height);

        _editor.GraphicsDevice.SetRenderTarget(_sceneRenderTarget);
        _editor.GraphicsDevice.Clear(new Color(37, 40, 48));
        drawAction?.Invoke(width, height);
        _editor.GraphicsDevice.SetRenderTarget(null);

        ImGui.Image(
            _sceneTextureId
            , availableSize
            , System.Numerics.Vector2.Zero
            , System.Numerics.Vector2.One
            , System.Numerics.Vector4.One
            , System.Numerics.Vector4.Zero);

        _scenePreviewHovered = ImGui.IsItemHovered();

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

    private void OnEvent(EditorEvent e)
    {
        switch (e)
        {
            case ProjectChangedEvent projectChangedEvent:
            {
                var newProject = projectChangedEvent.Data;
                var assetsPath = Path.Combine(newProject.BuildFolder, "Content");
                _sceneContentManager.RootDirectory = assetsPath;
                break;
            }
            case EntitySelectedEvent entitySelectedEvent:
                _selectedEntity = entitySelectedEvent.Data;
                break;
        }
    }
}
