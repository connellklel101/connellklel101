using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Settings.Unity;
using Wolf.Shell;
using Wolf.UI;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Builds S_frontend (the title, build index 0, S_story after it) and Resources/WolfShell, the prefab
    /// GameBootstrap spawns once per run so every scene has the pause menu, settings screen, menu sounds, settings
    /// applier and FPS counter. Batch: -executeMethod Wolf.EditorTools.FrontendBuilder.BuildBatch
    /// </summary>
    public static class FrontendBuilder
    {
        const string ScenePath = "Assets/_Wolf/Scenes/Frontend/S_frontend.unity";
        const string StoryPath = "Assets/_Wolf/Scenes/Sandboxes/S_story.unity";
        const string ShellPath = "Assets/_Wolf/Resources/" + GameBootstrap.ShellResource + ".prefab";
        const string ControlsPath = "Assets/_Wolf/Settings/Input/WolfControls.inputactions";
        const string Ui = "Assets/_Wolf/UI/", Audio = "Assets/_Wolf/Audio/", Art = "Assets/_Wolf/Scenes/Frontend/";
        const int PauseOrder = 5, SettingsOrder = 10, FpsOrder = 20; // settings draws over whichever menu opened it

        [MenuItem("Wolf/Frontend/Build")]
        public static void Build()
        {
            // Load after NewScene: a new scene unloads unused assets, and a reference held across it saves as null.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var controls = Load<InputActionAsset>(ControlsPath);
            var dialog = Load<VisualTreeAsset>(Ui + "Shared/ConfirmDialog.uxml");

            BuildShell(panel, controls, dialog);
            var voyage = TitleSea.Build(scene);
            var title = Document(null, "FrontendScreen", panel, "Frontend/Frontend.uxml", 0, typeof(FrontendScreen)).GetComponent<FrontendScreen>();
            title.Controls = controls;
            title.ConfirmDialogTree = dialog;
            title.Voyage = voyage;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            OrderBuild();
            Debug.Log("[Frontend] built " + ScenePath + " and " + ShellPath);
        }

        public static void BuildBatch()
        {
            try { Build(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void BuildShell(PanelSettings panel, InputActionAsset controls, VisualTreeAsset dialog)
        {
            // SettingsApplier sits on the root: it calls DontDestroyOnLoad on its own object, which needs a root.
            var root = new GameObject(GameBootstrap.ShellResource, typeof(GameShell), typeof(SettingsApplier), typeof(UiSounds));
            root.GetComponent<SettingsApplier>().Controls = controls;
            root.GetComponent<SettingsApplier>().Panel = panel;
            Sounds(root.GetComponent<UiSounds>());

            var pause = Document(root.transform, "PauseMenu", panel, "Pause/Pause.uxml", PauseOrder, typeof(PauseMenu));
            var pm = pause.GetComponent<PauseMenu>();
            pm.Controls = controls;
            pm.ConfirmDialogTree = dialog;
            pause.SetActive(false); // GameShell turns it on outside the title
            root.GetComponent<GameShell>().PlayOnly = pause;

            Document(root.transform, "SettingsScreen", panel, "Settings/Settings.uxml", SettingsOrder, typeof(SettingsScreen))
                .GetComponent<SettingsScreen>().Controls = controls;
            Document(root.transform, "FpsCounter", panel, "Shell/Fps.uxml", FpsOrder, typeof(FpsCounter));

            Directory.CreateDirectory(Path.GetDirectoryName(ShellPath));
            PrefabUtility.SaveAsPrefabAsset(root, ShellPath, out bool saved);
            UnityEngine.Object.DestroyImmediate(root);
            if (!saved) throw new Exception("could not save " + ShellPath);
        }

        static GameObject Document(Transform parent, string name, PanelSettings panel, string uxml, int order, Type screen)
        {
            var go = new GameObject(name, typeof(UIDocument), screen);
            go.transform.SetParent(parent, false);
            var doc = go.GetComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.sortingOrder = order;
            doc.visualTreeAsset = Load<VisualTreeAsset>(Ui + uxml);
            return go;
        }

        static void Sounds(UiSounds s)
        {
            s.Hover = Clip("UI/ui_hover"); s.Move = Clip("UI/ui_move"); s.Select = Clip("UI/ui_select");
            s.Back = Clip("UI/ui_back"); s.Confirm = Clip("UI/ui_confirm"); s.Tab = Clip("UI/ui_tab");
            s.SliderTick = Clip("UI/ui_slider_tick"); s.Error = Clip("UI/ui_error"); s.StartGame = Clip("UI/ui_start_game");
            s.Music = Clip("Music/mus_menu_theme");
            s.Ambience = Clip("Ambience/amb_menu_wind");
            s.MusicOnStart = false; // the title screen starts it; play scenes stay quiet
        }

        static AudioClip Clip(string name)
        {
            foreach (var ext in new[] { ".wav", ".mp3", ".ogg" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + name + ext);
                if (clip != null) return clip;
            }
            Debug.LogWarning("[Frontend] no clip " + Audio + name + ": that sound stays silent");
            return null;
        }

        static T Load<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new Exception("missing " + path);
            return asset;
        }

        /// <summary>S_frontend first, S_story next, every other listed scene after them in its old order.</summary>
        static void OrderBuild()
        {
            var rest = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            rest.RemoveAll(s => s.path == ScenePath || s.path == StoryPath);
            var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(StoryPath) != null) scenes.Add(new EditorBuildSettingsScene(StoryPath, true));
            scenes.AddRange(rest);
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
