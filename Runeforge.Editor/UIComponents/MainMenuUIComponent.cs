using ImGuiNET;
using Microsoft.Xna.Framework;
using NativeFileDialogSharp;
using Runeforge.Editor.Events;
using Runeforge.Editor.Modals;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;
using Runeforge.Engine.Services;
using System.IO;
using System.Linq;

namespace Runeforge.Editor.UIComponents;

internal sealed class MainMenuUIComponent : UIComponentBase
{
    private const string PROJECT_FILE_FILTER = "runeforge";

    private string[] _availableScenes = [];

    private readonly EditorState _editorState;
    private readonly IEventsService _eventsService;
    private readonly ISceneLoader _sceneLoader;
    private readonly IModalService _modalService;
    private readonly IProjectService _projectService;
    private readonly IBuildService _buildService;

    public MainMenuUIComponent(
        EditorState editorState
        , ISceneLoader sceneLoader
        , IEventsService eventsService
        , IModalService modalService
        , IProjectService projectService
        , IBuildService buildService)
    {
        _editorState = editorState;
        _sceneLoader = sceneLoader;

        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;

        _modalService = modalService;
        _projectService = projectService;
        _buildService = buildService;
    }

    protected override void DrawUI(GameTime gameTime)
    {
        if (!ImGui.BeginMainMenuBar()) return;

        if (ImGui.BeginMenu("File"))
        {
            DrawFileMenu();
            ImGui.EndMenu();
        }

        if (ImGui.BeginMenu("Scenes"))
        {
            DrawScenesMenu();
            ImGui.EndMenu();
        }

        if (_editorState.Project is not null && ImGui.BeginMenu("Build"))
        {
            DrawBuildMenu();
            ImGui.EndMenu();
        }

        ImGui.EndMainMenuBar();
    }

    private void DrawFileMenu()
    {
        if (ImGui.MenuItem("New Project", "Ctrl+N"))
        {
            CreateNewProject();
        }

        if (ImGui.MenuItem("Open Project", "Ctrl+O"))
        {
            OpenProject();
        }

        if (ImGui.MenuItem("Save Project", "Ctrl+S"))
        {
            SaveProject();
        }
    }

    private void DrawScenesMenu()
    {
        if (ImGui.MenuItem("New scene"))
        {
            var sceneNameModal = new GetStringModal("Scene name:");

            _modalService.OpenModal(sceneNameModal, sceneName =>
            {
                _availableScenes = [.. _availableScenes.Append(sceneName)];
                var scene = new Scene(sceneName);

                var scenePath = Path.Combine(_editorState.Project.ScenesFolder, $"{sceneName}.scene");
                SceneSerializer.SerializeScene(scene, scenePath);
                _editorState.SetScene(scene);
            });
        }

        if (_availableScenes.Length > 0)
        {
            ImGui.Separator();
        }

        foreach (var sceneName in _availableScenes)
        {
            if (ImGui.MenuItem(sceneName))
            {
                var scenePath = Path.Combine(_editorState.Project.ScenesFolder, $"{sceneName}.scene");
                var scene = _sceneLoader.LoadScene(scenePath);
                _editorState.SetScene(scene);
            }
        }
    }

    private void DrawBuildMenu()
    {
        if (ImGui.MenuItem("Build all", "Ctrl+B"))
        {
            var buildAllModal = new BlockingTaskModal<object>("Building project...", _ =>
            {
                _buildService.BuildScripts(_editorState.Project);
                _buildService.BuildAssets(_editorState.Project);

                return null;
            });

            _modalService.OpenModal(buildAllModal, null);
        }

        if (ImGui.MenuItem("Build scripts", "Ctrl+B+S"))
        {
            var buildScriptsModal = new BlockingTaskModal<object>("Building scripts...", _ =>
            {
                _buildService.BuildScripts(_editorState.Project);
                return null;
            });

            _modalService.OpenModal(buildScriptsModal, null);
        }

        if (ImGui.MenuItem("Build assets", "Ctrl+B+A"))
        {
            var buildAssetsModal = new BlockingTaskModal<object>("Building assets...", _ =>
            {
                _buildService.BuildAssets(_editorState.Project);
                return null;
            });

            _modalService.OpenModal(buildAssetsModal, null);
        }
    }

    private void CreateNewProject()
    {
        var folderDialogResult = Dialog.FolderPicker();
        if (folderDialogResult.IsOk)
        {
            var newProjectModal = new BlockingTaskModal<GameProject>("Creating project...", _ =>
            {
                var projectFolder = folderDialogResult.Path;
                var projectName = Path.GetFileName(projectFolder);
                return _projectService.CreateProject(projectName, projectFolder);
            });

            _modalService.OpenModal(newProjectModal, newProject =>
            {
                _editorState.SetProject(newProject);
            });
        }
    }

    private void OpenProject()
    {
        var openProjectDialogResult = Dialog.FileOpen(PROJECT_FILE_FILTER);
        if (openProjectDialogResult.IsOk)
        {
            var openedProject = _projectService.OpenProject(openProjectDialogResult.Path);
            _editorState.SetProject(openedProject);
        }
    }

    private void SaveProject()
    {
        if (_editorState.Scene is not { } scene) return;

        var scenePath = Path.Combine(_editorState.Project.ScenesFolder, $"{scene.Name}.scene");
        SceneSerializer.SerializeScene(scene, scenePath);
    }

    private void OnEvent(EditorEvent e)
    {
        if (e is ProjectChangedEvent pce)
        {
            _availableScenes = [.. pce.Data.GetAllProjectScenes()];
        }
    }
}
