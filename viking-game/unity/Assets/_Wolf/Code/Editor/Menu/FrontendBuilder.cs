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
            Backdrop();
            var title = Document(null, "FrontendScreen", panel, "Frontend/Frontend.uxml", 0, typeof(FrontendScreen)).GetComponent<FrontendScreen>();
            title.Controls = controls;
            title.ConfirmDialogTree = dialog;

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

        // ---- the moody backdrop behind the title (the title's own picture covers it while it loads) ----

        static void Backdrop()
        {
            var fog = new Color(0.07f, 0.08f, 0.1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.045f;
            RenderSettings.fogColor = fog;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.1f, 0.11f, 0.14f);

            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cam.tag = "MainCamera";
            cam.transform.SetPositionAndRotation(new Vector3(0f, 1.7f, -8f), Quaternion.Euler(4f, 0f, 0f));
            var c = cam.GetComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = fog;

            var moon = new GameObject("Moon", typeof(Light), typeof(SlowTurn));
            var light = moon.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.62f, 0.7f, 0.86f);
            light.intensity = 0.55f;
            light.shadows = LightShadows.Soft;
            moon.transform.rotation = Quaternion.Euler(16f, -55f, 0f);

            var stone = Mat("M_FrontendStone", new Color(0.17f, 0.17f, 0.18f));
            var wood = Mat("M_FrontendWood", new Color(0.12f, 0.08f, 0.05f));
            var set = new GameObject("Backdrop").transform;
            Prim(PrimitiveType.Plane, "Ground", set, new Vector3(0f, 0f, 12f), Vector3.zero, new Vector3(10f, 1f, 10f), Mat("M_FrontendGround", new Color(0.06f, 0.07f, 0.06f)));

            // A broken ring of standing stones, open toward the camera.
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Deg2Rad * (-150f + i * 50f);
                float h = 2.4f + 0.9f * Mathf.Abs(Mathf.Sin(i * 2.1f));
                var at = new Vector3(Mathf.Sin(a) * 5f, h * 0.5f - 0.15f, 8f + Mathf.Cos(a) * 5f);
                Prim(PrimitiveType.Cube, "Stone" + i, set, at, new Vector3(0f, -a * Mathf.Rad2Deg, (i % 3 - 1) * 4f), new Vector3(0.9f, h, 0.5f), stone);
            }

            // A longship drawn up on the far shore: hull, raised prow and stern, mast and sail.
            var ship = new GameObject("Longship").transform;
            ship.SetParent(set, false);
            ship.SetPositionAndRotation(new Vector3(9f, 0.4f, 20f), Quaternion.Euler(0f, -20f, 0f));
            Prim(PrimitiveType.Capsule, "Hull", ship, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(1.4f, 5f, 1.8f), wood);
            Prim(PrimitiveType.Cube, "Prow", ship, new Vector3(5.2f, 1.2f, 0f), new Vector3(0f, 0f, -30f), new Vector3(0.25f, 2.4f, 0.25f), wood);
            Prim(PrimitiveType.Cube, "Stern", ship, new Vector3(-5.2f, 1.2f, 0f), new Vector3(0f, 0f, 30f), new Vector3(0.25f, 2.4f, 0.25f), wood);
            Prim(PrimitiveType.Cylinder, "Mast", ship, new Vector3(0f, 3.2f, 0f), Vector3.zero, new Vector3(0.15f, 3f, 0.15f), wood);
            Prim(PrimitiveType.Cube, "Sail", ship, new Vector3(0.2f, 3.6f, 0f), new Vector3(0f, 90f, 0f), new Vector3(3.2f, 2.4f, 0.05f), stone);
        }

        static void Prim(PrimitiveType type, string name, Transform parent, Vector3 at, Vector3 euler, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>()); // scenery only: nothing walks here
        }

        static Material Mat(string name, Color color)
        {
            string path = Art + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new Exception("URP's Lit shader is missing");
                m = new Material(shader);
                Directory.CreateDirectory(Art);
                AssetDatabase.CreateAsset(m, path);
            }
            m.color = color; // URP Lit's _BaseColor is its main colour
            EditorUtility.SetDirty(m);
            return m;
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
