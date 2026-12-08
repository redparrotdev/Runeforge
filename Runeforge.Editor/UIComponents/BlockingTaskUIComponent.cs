using ImGuiNET;
using Microsoft.Xna.Framework;
using System;
using System.Threading.Tasks;

namespace Runeforge.Editor.UIComponents;

internal sealed class BlockingTaskUIComponent : UIComponentBase
{
    private readonly string _popupId = Guid.CreateVersion7().ToString();

    private bool _showPopup;
    private Task _backgroundJob;
    private string _message;
    private bool _isFinished;

    public void StartTask(string message, Action action)
    {
        _message = message;
        _isFinished = false;
        _backgroundJob = Task.Run(action);
        _showPopup = true;
    }

    public override void Update(GameTime gameTime)
    {
        if (_backgroundJob?.IsCompleted == true || _backgroundJob?.IsCanceled == true || _backgroundJob?.IsFaulted == true)
        {
            _isFinished = true;
        }
    }

    protected override void DrawUI(GameTime gameTime)
    {
        if (_showPopup)
        {
            ImGui.OpenPopup(_popupId);
            _showPopup = false;
        }

        var open = true;
        if (ImGui.BeginPopupModal(_popupId, ref open, ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text(_message);
            if (_isFinished)
            {
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
        }
    }
}
