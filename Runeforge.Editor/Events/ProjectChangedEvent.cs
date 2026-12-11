using Runeforge.Editor.Projects;

namespace Runeforge.Editor.Events;

internal sealed class ProjectChangedEvent : EditorEvent<GameProject>
{
    public override string Type => nameof(ProjectChangedEvent);
    public override GameProject Data { get; }

    public ProjectChangedEvent(GameProject newProject)
    {
        Data = newProject;
    }
}
