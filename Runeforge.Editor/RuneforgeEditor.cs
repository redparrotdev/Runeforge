using ImGuiNET;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Runeforge.Editor.ImGuiIntegration;
using Runeforge.Editor.Modals;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Services;
using Runeforge.Editor.UIComponents;
using Runeforge.Engine.Helpers;
using Runeforge.Engine.Services;
using System.Linq;
using System.Text.Json;

namespace Runeforge.Editor;

public class RuneforgeEditor : Game
{
    public static JsonSerializerOptions SerializerOptions => SceneLoader.SerializerOptions;

    public EditorState EditorState { get; private set; }

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private EditorUI _ui;
    private EventService _eventService;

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
        var services = new ServiceCollection();

        var imGui = new ImGuiRenderer(this);
        imGui.RebuildFontAtlas();

        services.AddSingleton<RuneforgeEditor>(this);
        services.AddSingleton<ImGuiRenderer>(imGui);
        services.AddSingleton<GraphicsDeviceManager>(_graphics);
        services.AddSingleton<GraphicsDevice>(GraphicsDevice);
        services.AddSingleton<EditorState>();
        services.AddSingleton<EditorUI>();
        services.AddSingleton<IEventsService, EventService>();
        services.AddSingleton<IProjectService, ProjectService>();
        services.AddSingleton<IBuildService, BuildService>();
        services.AddUIComponents();

        // TODO: refactor this one too
        var modalServiceDescriptor = services.Single(d => d.ServiceType == typeof(UIComponentBase) && d.ImplementationType == typeof(ModalUIComponent));
        services.Remove(modalServiceDescriptor);
        services.AddSingleton<ModalUIComponent>();
        services.AddSingleton<UIComponentBase>(sp => sp.GetRequiredService<ModalUIComponent>());
        services.AddSingleton<IModalService>(sp => sp.GetRequiredService<ModalUIComponent>());

        // TODO: Refactor this one
        var componentsDb = new ComponentsDatabase();
        componentsDb.Initialize();
        var sceneLoader = new SceneLoader(componentsDb);
        services.AddSingleton<SceneLoader>(sceneLoader);

        var serviceProvider = services.BuildServiceProvider();
        
        EditorState = serviceProvider.GetRequiredService<EditorState>();
        _eventService = serviceProvider.GetRequiredService<IEventsService>() as EventService;
        _ui = serviceProvider.GetRequiredService<EditorUI>();
        _ui.Initialize();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        _eventService.ProcessEngineEvents();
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
