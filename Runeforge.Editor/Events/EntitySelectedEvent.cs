using Runeforge.Engine.Core;

namespace Runeforge.Editor.Events;

internal sealed class EntitySelectedEvent : EditorEvent<Entity>
{
    public override string Type => nameof(EntitySelectedEvent);
    public override Entity Data { get; }

    public EntitySelectedEvent(Entity data)
    {
        Data = data;
    }
}
