using Runeforge.Editor.Events;
using Runeforge.Editor.Projects;
using System.IO;

namespace Runeforge.Editor.Services;

public interface IBuildService
{
    void BuildAssets(GameProject project);
    void BuildScripts(GameProject project);
}

internal sealed class BuildService : IBuildService
{
    private readonly IEventsService _eventsService;

    public BuildService(IEventsService eventsService)
    {
        _eventsService = eventsService;
    }

    public void BuildAssets(GameProject project)
    {
        EnsureBuildFolderExists(project);
        CliHelper.RunDotNetCommand($"run --project {project.ContentProjectName} -- build -s {project.AssetsFolder} -o {project.BuildFolder}", project.ProjectFolder);
        _eventsService.PushEvent(new AssetsBuildFinishedEvent());
    }

    public void BuildScripts(GameProject project)
    {
        EnsureBuildFolderExists(project);
        CliHelper.RunDotNetCommand($"build {project.ScriptsProjectName} -c Release -o {project.BuildFolder}", project.ProjectFolder);
        _eventsService.PushEvent(new ScriptsBuildFinishedEvent());
    }

    private static void EnsureBuildFolderExists(GameProject project)
    {
        if (!Directory.Exists(project.BuildFolder))
        {
            Directory.CreateDirectory(project.BuildFolder);
        }
    }
}