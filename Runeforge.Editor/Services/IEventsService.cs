using Runeforge.Editor.Events;
using System;

namespace Runeforge.Editor.Services;

public interface IEventsService
{
    event Action<EditorEvent> OnEvent;

    void PushEvent(EditorEvent engineEvent);
}
