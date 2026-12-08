using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Runeforge.Editor.Projects;

internal sealed class GameProject
{
    public int Version { get; set; } = 1;
    public string Name { get; set; } = string.Empty;
    [JsonIgnore] public string ProjectFolder { get; private set; } = string.Empty;

    [JsonIgnore] public string ContentProjectName => $"{Name}.Content";
    [JsonIgnore] public string ScriptsProjectName => $"{Name}.Scripts";
    [JsonIgnore] public string BuildFolder => Path.Combine(ProjectFolder, "Build");
    [JsonIgnore] public string AssetsFolder => Path.Combine(ProjectFolder, ContentProjectName, "Assets");
    [JsonIgnore] public string ScenesFolder => Path.Combine(AssetsFolder, "Scenes");

    public static GameProject Create(string name, string projectFolder)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(projectFolder);

        var pathToProjectFile = Path.Combine(projectFolder, $"{name}.runeforge");
        if (File.Exists(pathToProjectFile))
        {
            throw new InvalidOperationException($"A project with the name '{name}' already exists in the specified folder.");
        }
        if (!Directory.Exists(projectFolder))
        {
            Directory.CreateDirectory(projectFolder);
        }


        var project = new GameProject
        {
            Name = name,
            ProjectFolder = projectFolder
        };

        var json = JsonSerializer.Serialize(project, RuneforgeEditor.SerializerOptions);
        File.WriteAllText(pathToProjectFile, json);

        CreateNewProjectSolution(project);

        return project;
    }

    public static GameProject Open(string projectFilePath)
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

    public static void Build(GameProject project)
    {
        if (!Directory.Exists(project.BuildFolder))
        {
            Directory.CreateDirectory(project.BuildFolder);
        }

        const string dotnetExecutable = "dotnet";
        RunCLICommand(dotnetExecutable, $"build {project.ScriptsProjectName} -o {project.BuildFolder}", project.ProjectFolder);
        RunCLICommand(dotnetExecutable, $"run --project {project.ContentProjectName} -- build -s {project.AssetsFolder} -o {project.BuildFolder}", project.ProjectFolder);
    }

    private static void CreateNewProjectSolution(GameProject project)
    {
        const string dotnetExecutable = "dotnet";
        var solutionFolder = project.ProjectFolder;

        RunCLICommand(dotnetExecutable, $"new sln -n {project.Name}", solutionFolder);
        RunCLICommand(dotnetExecutable, $"new classlib -n {project.ScriptsProjectName}", solutionFolder);
        RunCLICommand(dotnetExecutable, $"new mgcb -n {project.ContentProjectName}", solutionFolder);
        RunCLICommand(dotnetExecutable, $"sln add {project.ScriptsProjectName}/{project.ScriptsProjectName}.csproj", solutionFolder);
        RunCLICommand(dotnetExecutable, $"sln add {project.ContentProjectName}/{project.ContentProjectName}.csproj", solutionFolder);

        var scriptsProjectPath = Path.Combine(solutionFolder, project.ScriptsProjectName);
        RunCLICommand(dotnetExecutable, $"package add MonoGame.Framework.DesktopGL", scriptsProjectPath);
    }

    private static void RunCLICommand(string command, string arguments, string workDir)
    {
        var processInfo = new ProcessStartInfo
        {
            FileName = command,
            Arguments = arguments,
            WorkingDirectory = workDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(processInfo);
        if (process is null)
        {
            throw new InvalidOperationException($"Failed to start the process for command '{command} {arguments}' in directory '{workDir}'.");
        }
        
        process.OutputDataReceived += (s, args) => { Debug.WriteLine(args.Data); };
        process.ErrorDataReceived += (s, args) => { Debug.WriteLine(args.Data); };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            var errorOutput = process.StandardError.ReadToEnd();
            throw new InvalidOperationException($"Command '{command} {arguments}' failed with exit code {process.ExitCode}. Error output: {errorOutput}");
        }
    }
}
