using Runeforge.Editor.Projects;
using System;
using System.IO;
using System.Text.Json;

namespace Runeforge.Editor.Services;

public interface IProjectService
{
    GameProject CreateProject(string name, string folderPath);
    GameProject OpenProject(string projectFilePath);
}

internal sealed class ProjectService : IProjectService
{
    public GameProject CreateProject(string name, string folderPath)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(folderPath);

        var pathToProjectFile = Path.Combine(folderPath, $"{name}.runeforge");
        if (File.Exists(pathToProjectFile))
        {
            throw new InvalidOperationException($"A project with the name '{name}' already exists in the specified folder.");
        }
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var project = new GameProject
        {
            Name = name,
            ProjectFolder = folderPath
        };

        var json = JsonSerializer.Serialize(project, RuneforgeEditor.SerializerOptions);
        File.WriteAllText(pathToProjectFile, json);

        CreateNewProjectSolution(project);

        return project;
    }

    public GameProject OpenProject(string projectFilePath)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(projectFilePath);
        if (!File.Exists(projectFilePath))
        {
            throw new FileNotFoundException($"The project file '{projectFilePath}' does not exist.");
        }

        var json = File.ReadAllText(projectFilePath);
        var project = JsonSerializer.Deserialize<GameProject>(json, RuneforgeEditor.SerializerOptions)
            ?? throw new InvalidOperationException("Failed to deserialize the project file.");
        project.ProjectFolder = Path.GetDirectoryName(projectFilePath) ?? throw new InvalidOperationException("Failed to determine the project folder.");
        return project;
    }

    private static void CreateNewProjectSolution(GameProject project)
    {
        var solutionFolder = project.ProjectFolder;
        CliHelper.RunDotNetCommand($"new sln -n {project.Name}", solutionFolder);
        CliHelper.RunDotNetCommand($"new classlib -n {project.ScriptsProjectName}", solutionFolder);
        CliHelper.RunDotNetCommand($"new mgcb -n {project.ContentProjectName}", solutionFolder);

        var scriptProjectPath = Path.Combine(project.ScriptsProjectName, $"{project.ScriptsProjectName}.csproj");
        CliHelper.RunDotNetCommand($"sln add {scriptProjectPath}", solutionFolder);
        
        var contentProjectPath = Path.Combine(project.ContentProjectName, $"{project.ContentProjectName}.csproj");
        CliHelper.RunDotNetCommand($"sln add {contentProjectPath}", solutionFolder);

        var scriptsProjectFullPath = Path.Combine(solutionFolder, scriptProjectPath);
        CliHelper.RunDotNetCommand("package add MonoGame.Framework.DesktopGL", scriptsProjectFullPath);
    }
}
