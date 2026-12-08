using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Runeforge.Editor.Models;

internal sealed class AssetTreeNode : IEnumerable<AssetTreeNode>
{
    public string Name { get; set; }
    public string FullPath { get; set; }
    public bool IsDirectory { get; set; }
    public List<AssetTreeNode> Children { get; set; } = [];

    public static AssetTreeNode BuildTree(string root, string folder)
    {
        var rootDirPath = Path.Combine(root, folder);
        var rootDirInfo = new DirectoryInfo(rootDirPath);

        var node = new AssetTreeNode
        {
            Name = rootDirInfo.Name,
            FullPath = rootDirInfo.FullName,
            IsDirectory = true
        };

        if (!rootDirInfo.Exists) return node;

        foreach (var dir in rootDirInfo.GetDirectories().OrderBy(d => d.Name))
        {
            var relativeDirPath = Path.GetRelativePath(root, dir.FullName);
            node.Children.Add(BuildTree(root, relativeDirPath));
        }

        foreach (var file in rootDirInfo.GetFiles().OrderBy(f => f.Name))
        {
            var relativePath = Path.GetRelativePath(root, file.FullName);

            node.Children.Add(new AssetTreeNode
            {
                Name = Path.GetFileNameWithoutExtension(file.Name),
                FullPath = relativePath,
                IsDirectory = false
            });
        }

        return node;
    }

    public IEnumerator<AssetTreeNode> GetEnumerator()
    {
        return Children.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
