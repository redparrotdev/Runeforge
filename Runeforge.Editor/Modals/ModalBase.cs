using ImGuiNET;
using System;

namespace Runeforge.Editor.Modals;

public abstract class ModalBase<T>
{
    public virtual string Id { get; } = Guid.NewGuid().ToString();
    public virtual ImGuiWindowFlags Flags { get; } = ImGuiWindowFlags.AlwaysAutoResize;

    public bool IsCompleted { get; protected set; } = false;
    public bool IsClosed { get; protected set; } = false;
    public T Result { get; protected set; }

    public void Complete(T result)
    {
        Result = result;
        IsCompleted = true;
        IsClosed = true;
    }
    public void Close() => IsClosed = true;

    public abstract void Draw();
}
