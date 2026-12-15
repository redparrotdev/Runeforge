using Runeforge.Editor.Events;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;

namespace Runeforge.Editor;

public sealed class EditorState
{
    public GameProject Project { get; private set; }
    public Scene Scene { get; private set; }

    private readonly IEventsService _eventService;

    public EditorState(IEventsService eventService)
    {
        _eventService = eventService;
    }

    public void SetProject(GameProject project)
    {
        Project = project;
        SetScene(null);
        _eventService.PushEvent(new ProjectChangedEvent(project));
    }

    public void SetScene(Scene scene)
    {
        Scene = scene;
        _eventService.PushEvent(new SceneChangedEvent(scene));
        _eventService.PushEvent(new EntitySelectedEvent(null));
    }
}
