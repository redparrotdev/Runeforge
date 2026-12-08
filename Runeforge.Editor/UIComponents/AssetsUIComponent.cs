using ImGuiNET;
using Microsoft.Xna.Framework;
using Runeforge.Editor.Helpers;
using Runeforge.Editor.Models;
using Runeforge.Editor.Projects;
using System;
using System.IO;

namespace Runeforge.Editor.UIComponents;

internal sealed class AssetsUIComponent : UIComponentBase
{
    private readonly string TabsId = Guid.CreateVersion7().ToString();
    private AssetTreeNode _spritesTree;
    private AssetTreeNode _selectedSpriteNode;

    public void Refresh(GameProject project)
    {
        var contentFolder = Path.Combine(project.BuildFolder, "Content");
        _spritesTree = AssetTreeNode.BuildTree(contentFolder, "Sprites");
    }

    protected override void DrawUI(GameTime gameTime)
    {
        ImGui.Begin("Asset");

        if (ImGui.BeginTabBar(TabsId))
        {
            if (ImGui.BeginTabItem("Sprites"))
            {
                DrawSpritesTree();
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem("Scripts"))
            {
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }

        ImGui.End();
    }

    private void DrawSpritesTree()
    {
        if (_spritesTree is null) return;

        foreach (var child in _spritesTree.Children)
        {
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
            if (_selectedSpriteNode == node)
            {
                flags |= ImGuiTreeNodeFlags.Selected;
            }

            flags |= ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;
            ImGui.TreeNodeEx(node.FullPath, flags, $"{node.Name} ({node.FullPath})");

            if (ImGui.IsItemClicked() && !ImGui.IsItemToggledOpen())
            {
                _selectedSpriteNode = node;
            }

            if (ImGui.BeginDragDropSource())
            {
                DragAndDropPayload.Payload = node;
                ImGui.SetDragDropPayload("ASSET_SPRITE", IntPtr.Zero, 0);
                ImGui.Text($"{node.Name} ({node.FullPath})");
                ImGui.EndDragDropSource();
            }
        }
    }
}
