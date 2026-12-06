using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.Projects;
using System.Text.Json;

namespace Runeforge.Editor;

public class RuneforgeEditor : Game
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private EditorUI _ui;

    internal GameProject Project;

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
        _ui = new EditorUI(this);
        _ui.Initialize();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        var kbState = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || kbState.IsKeyDown(Keys.Escape))
            Exit();

        _ui.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _ui.Draw(gameTime);

        base.Draw(gameTime);
    }
}
