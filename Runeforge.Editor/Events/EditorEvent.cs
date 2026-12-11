using System;

namespace Runeforge.Editor.Events;

public abstract class EditorEvent
{
    public Guid Id { get; } = Guid.CreateVersion7();
    public abstract string Type { get; }
}

public abstract class EditorEvent<T> : EditorEvent
{
    public abstract T Data { get; }
}
