using ImGuiNET;

namespace Runeforge.Editor.Modals;

public sealed class GetStringModal : ModalBase<string>
{
    public override ImGuiWindowFlags Flags => ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoResize;
    private string _value = string.Empty;

    private readonly string _label;

    public GetStringModal(string label, string initialValue = null)
    {
        _label = label;
        _value = initialValue ?? string.Empty;
    }

    public override void Draw()
    {
        ImGui.Text(_label);
        ImGui.SameLine();
        var confirmed = ImGui.InputText("", ref _value, 64, ImGuiInputTextFlags.EnterReturnsTrue);
        if (ImGui.Button("Ok") || confirmed)
        {
            Complete(_value);
        }
        ImGui.SameLine();
        if (ImGui.Button("Cancel"))
        {
            Close();
        }
    }
}
