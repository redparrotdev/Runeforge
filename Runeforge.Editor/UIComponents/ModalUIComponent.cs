using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.Modals;
using Runeforge.Editor.Services;
using System;

namespace Runeforge.Editor.UIComponents;

internal interface IModalSession
{
    string Id { get; }
    ImGuiWindowFlags Flags { get; }
    bool IsCompleted { get; }
    void Draw();
}

internal sealed class ModalSession<TModal, TResult> : IModalSession
    where TModal : ModalBase<TResult>
{
    private readonly TModal _modal;
    private readonly Action<TResult> _onCompleted;

    public string Id => _modal.Id;
    public ImGuiWindowFlags Flags => _modal.Flags;
    public bool IsCompleted => _modal.IsCompleted;
    
    public ModalSession(TModal modal, Action<TResult> onCompleted)
    {
        _modal = modal;
        _onCompleted = onCompleted;
    }
    public void Draw()
    {
        _modal.Draw();
        if (_modal.IsCompleted)
        {
            _onCompleted?.Invoke(_modal.Result);
        }
    }
}

internal sealed class ModalUIComponent : UIComponentBase, IModalService
{
    private IModalSession _currentSession;
    private bool _showModal = false;

    public void OpenModal<TModal, TResult>(Action<TResult> onCompleted) where TModal : ModalBase<TResult>, new()
    {
        var modal = new TModal();
        OpenModal(modal, onCompleted);
    }

    public void OpenModal<TModal, TResult>(TModal modal, Action<TResult> onCompleted) where TModal : ModalBase<TResult>
    {
        ArgumentNullException.ThrowIfNull(modal);
        ArgumentNullException.ThrowIfNull(onCompleted);

        _currentSession = new ModalSession<TModal, TResult>(modal, onCompleted);
        _showModal = true;
    }

    protected override void DrawUI(GameTime gameTime)
    {
        if (_currentSession is null)
        {
            return;
        }

        if (_showModal)
        {
            ImGui.OpenPopup(_currentSession.Id);
            _showModal = false;
        }

        var open = !_currentSession.IsCompleted;
        var flags = ImGuiWindowFlags.NoTitleBar | _currentSession.Flags;
        if (ImGui.BeginPopupModal(_currentSession.Id, ref open, flags))
        {
            ImGui.PushID($"#MODAL_{_currentSession.Id}");
            _currentSession.Draw();
            ImGui.PopID();
            ImGui.EndPopup();
        }

        if (!open)
        {
            ImGui.CloseCurrentPopup();
            _currentSession = null;
        }
    }
}
