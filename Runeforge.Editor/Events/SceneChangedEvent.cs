using Runeforge.Engine.Core;

namespace Runeforge.Editor.Events;

internal sealed class SceneChangedEvent : EditorEvent<Scene>
{
    public override string Type => nameof(SceneChangedEvent);
    public override Scene Data { get; }

    public SceneChangedEvent(Scene newScene)
    {
        Data = newScene;
    }
}
