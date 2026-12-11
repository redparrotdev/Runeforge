using ImGuiNET;
using System;

namespace Runeforge.Editor.Modals;

public abstract class ModalBase<T>
{
    public virtual string Id { get; } = Guid.NewGuid().ToString();
    public virtual ImGuiWindowFlags Flags { get; } = ImGuiWindowFlags.AlwaysAutoResize;

    public bool IsCompleted { get; protected set; } = false;
    public T Result { get; protected set; }

    public void Close() => IsCompleted = true;

    public abstract void Draw();
}
