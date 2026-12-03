using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.ImGuiIntegration;
using System;
using System.IO;

namespace Runeforge.Editor;

public class RuneforgeEditor : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private ImGuiRenderer _imGui;
    private RenderTarget2D? _sceneRenderTarget;
    private IntPtr _sceneTextureId;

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
    }

    protected override void Initialize()
    {
        _imGui = new ImGuiRenderer(this);
        _imGui.RebuildFontAtlas();

        var io = ImGui.GetIO();
        io.ConfigFlags |= ImGuiConfigFlags.DockingEnable;
        io.ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _imGui.BeforeLayout(gameTime);

        ImGui.DockSpaceOverViewport();
        DrawHierarchy();
        DrawInspector();
        DrawScene(null);

        _imGui.AfterLayout();

        base.Draw(gameTime);
    }

    private void DrawScene(Action renderAction)
    {
        ImGui.Begin("Scene");

        var availableSize = ImGui.GetContentRegionAvail();
        var width = Math.Max(1, (int)availableSize.X);
        var height = Math.Max(1, (int)availableSize.Y);

        EnsureRenderTarget(width, height);

        GraphicsDevice.SetRenderTarget(_sceneRenderTarget);
        GraphicsDevice.Clear(new Color(37, 40, 48));
        renderAction?.Invoke();
        GraphicsDevice.SetRenderTarget(null);

        ImGui.Image(
            _sceneTextureId
            , availableSize
            , System.Numerics.Vector2.Zero
            , System.Numerics.Vector2.One
            , System.Numerics.Vector4.One
            , System.Numerics.Vector4.Zero);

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

    private static void DrawHierarchy()
    {
        ImGui.Begin("Hierarchy");
        ImGui.TextDisabled("Scene");
        ImGui.Separator();

        ImGui.TextDisabled("No entities yet.");

        ImGui.End();
    }

    private static void DrawInspector()
    {
        ImGui.Begin("Inspector");

        ImGui.TextDisabled("Nothing selected.");

        ImGui.End();
    }
}
