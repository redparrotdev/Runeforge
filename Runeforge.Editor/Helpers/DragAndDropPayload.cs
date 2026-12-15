using Runeforge.Editor.Models;

namespace Runeforge.Editor.Helpers;

internal static class DragAndDropPayload
{
    public const string ASSET_PAYLOAD_TYPE = "ASSET";

    public static AssetTreeNode Payload { get; set; }
}
