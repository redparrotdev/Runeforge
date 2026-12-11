using Runeforge.Editor.Events;
using System;
using System.Collections.Generic;

namespace Runeforge.Editor.Services;

internal sealed class EventService : IEventsService
{
    private bool _isProcessingEvents = false;

    private readonly Queue<EditorEvent> _eventQueue = [];

    public event Action<EditorEvent> OnEvent;

    public void PushEvent(EditorEvent engineEvent)
    {
        if (_isProcessingEvents)
        {
            throw new InvalidOperationException("Cannot push events while processing events.");
        }

        _eventQueue.Enqueue(engineEvent);
    }

    internal void ProcessEngineEvents()
    {
        _isProcessingEvents = true;

        while (_eventQueue.Count > 0)
        {
            var engineEvent = _eventQueue.Dequeue();
            OnEvent?.Invoke(engineEvent);
        }

        _isProcessingEvents = false;
    }
}
