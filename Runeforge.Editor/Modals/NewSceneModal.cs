using ImGuiNET;

namespace Runeforge.Editor.Modals;

public sealed class NewSceneModal : ModalBase<string>
{
    public override ImGuiWindowFlags Flags => ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoResize;

    private string _sceneName = string.Empty;

    public override void Draw()
    {
        ImGui.Text("Name:");
        ImGui.SameLine();
        var confirmed = ImGui.InputText("", ref _sceneName, 64, ImGuiInputTextFlags.EnterReturnsTrue);
        ImGui.SameLine();
        if (ImGui.Button("Create") || confirmed)
        {
            Result = _sceneName;
            _sceneName = string.Empty;
            Close();
        }
    }
}
