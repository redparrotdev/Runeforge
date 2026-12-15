using ImGuiNET;
using Microsoft.Xna.Framework;
using NativeFileDialogSharp;
using Runeforge.Editor.Events;
using Runeforge.Editor.Modals;
using Runeforge.Editor.Projects;
using Runeforge.Editor.Services;
using Runeforge.Engine.Core;
using Runeforge.Engine.Helpers;
using System.IO;
using System.Linq;

namespace Runeforge.Editor.UIComponents;

internal sealed class MainMenuUIComponent : UIComponentBase
{
    private const string PROJECT_FILE_FILTER = "runeforge";

    private string[] _availableScenes = [];

    private readonly EditorState _editorState;
    private readonly IEventsService _eventsService;
    private readonly SceneLoader _sceneLoader;
    private readonly IModalService _modalService;

    public MainMenuUIComponent(
        EditorState editorState
        , SceneLoader sceneLoader
        , IEventsService eventsService
        , IModalService modalService)
    {
        _editorState = editorState;
        _sceneLoader = sceneLoader;

        _eventsService = eventsService;
        _eventsService.OnEvent += OnEvent;

        _modalService = modalService;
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

        if (ImGui.BeginMenu("Build"))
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
            var folderDialogResult = Dialog.FolderPicker();
            if (folderDialogResult.IsOk)
            {
                var projectFolder = folderDialogResult.Path;
                var projectName = Path.GetDirectoryName(projectFolder);
                var newProject = GameProject.Create(projectName, projectFolder);
                _editorState.SetProject(newProject);
            }
        }

        if (ImGui.MenuItem("Open Project", "Ctrl+O"))
        {
            var openProjectDialogResult = Dialog.FileOpen(PROJECT_FILE_FILTER);
            if (openProjectDialogResult.IsOk)
            {
                var openedProject = GameProject.Open(openProjectDialogResult.Path);
                _editorState.SetProject(openedProject);
            }
        }

        if (ImGui.MenuItem("Save Project", "Ctrl+S") && _editorState.Scene is { } scene)
        {
            var scenePath = Path.Combine(_editorState.Project.ScenesFolder, $"{scene.Name}.scene");
            SceneSerializer.SerializeScene(scene, scenePath);
        }
    }

    private void DrawScenesMenu()
    {
        if (ImGui.MenuItem("New scene"))
        {
            var sceneNameModal = new GetStringModal("Scene name:");

            _modalService.OpenModal<GetStringModal, string>(sceneNameModal, sceneName =>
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

        }

        if (ImGui.MenuItem("Build scripts", "Ctrl+B+S"))
        {

        }

        if (ImGui.MenuItem("Build assets", "Ctrl+B+A"))
        {

        }
    }

    private void OnEvent(EditorEvent e)
    {
        if (e is ProjectChangedEvent pce)
        {
            _availableScenes = [.. pce.Data.GetAllProjectScenes()];
        }
    }
}
