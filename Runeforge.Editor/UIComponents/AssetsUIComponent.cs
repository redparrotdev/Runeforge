using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.Events;
using Runeforge.Editor.Helpers;
using Runeforge.Editor.Models;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace Runeforge.Editor.UIComponents;

internal sealed class AssetsUIComponent : UIComponentBase
{
    private static readonly HashSet<string> _excludeFolders = ["Scenes"];

    private AssetTreeNode _assetsTree;
    private AssetTreeNode _selectedAssetNode;

    private readonly EditorState _editorState;
    private readonly IEventsService _eventsService;

    public AssetsUIComponent(EditorState editorState, IEventsService eventsService)
    {
        _editorState = editorState;
        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;
    }

    private void Refresh()
    {
        if (_editorState.Project is not { } project) return;

        var contentFolder = Path.Combine(project.BuildFolder, "Content");
        _assetsTree = AssetTreeNode.BuildTree(contentFolder, string.Empty);
    }
    
    protected override void DrawUI(GameTime gameTime)
    {
        ImGui.Begin("Asset");
        DrawSpritesTree();
        ImGui.End();
    }

    private void DrawSpritesTree()
    {
        if (_assetsTree is null) return;

        foreach (var child in _assetsTree.Children)
        {
            if (_excludeFolders.Contains(child.Name)) continue;

            DrawTreeNode(child);
        }
    }

    private void DrawTreeNode(AssetTreeNode node)
    {
        ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.SpanFullWidth;

        if (node.IsDirectory)
        {
            flags |= ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.OpenOnDoubleClick;

            var opened = ImGui.TreeNodeEx(node.FullPath, flags, node.Name);
            if (opened)
            {
                foreach (var child in node.Children)
                {
                    DrawTreeNode(child);
                }
                ImGui.TreePop();
            }
        }
        else
        {
            if (_selectedAssetNode == node)
            {
                flags |= ImGuiTreeNodeFlags.Selected;
            }

            flags |= ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;
            ImGui.TreeNodeEx(node.FullPath, flags, $"{node.Name} ({node.FullPath})");

            if (ImGui.IsItemClicked() && !ImGui.IsItemToggledOpen())
            {
                _selectedAssetNode = node;
            }

            if (ImGui.BeginDragDropSource())
            {
                DragAndDropPayload.Payload = node;
                ImGui.SetDragDropPayload(DragAndDropPayload.ASSET_PAYLOAD_TYPE, IntPtr.Zero, 0);
                ImGui.Text($"{node.Name} ({node.FullPath})");
                ImGui.EndDragDropSource();
            }
        }
    }

    private void OnEvent(EditorEvent e)
    {
        if (e is ProjectChangedEvent)
        {
            Refresh();
        }
    }
}
