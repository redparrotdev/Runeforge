namespace Runeforge.Editor.Events;

public class BuildFinishedEvent : EditorEvent
{
    public override string Type => nameof(BuildFinishedEvent);
}

public class AssetsBuildFinishedEvent : BuildFinishedEvent
{
    public override string Type => nameof(AssetsBuildFinishedEvent);
}

public class ScriptsBuildFinishedEvent : BuildFinishedEvent
{
    public override string Type => nameof(ScriptsBuildFinishedEvent);
}
