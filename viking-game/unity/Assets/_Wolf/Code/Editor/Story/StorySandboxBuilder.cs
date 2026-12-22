using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Wolf.Cinematics;
using Wolf.Save;
using Wolf.Shell;
using Wolf.Story.Unity;
using Wolf.UI;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Builds S_story: the Prologue and Chapter 1 played from their Saga files through the dialogue screen, with the
    /// ported cutscene stubs as placeholder cutscenes. Batch: -executeMethod Wolf.EditorTools.StorySandboxBuilder.BuildBatch
    /// </summary>
    public static class StorySandboxBuilder
    {
        const string SagaDir = "Assets/_Wolf/Content/Saga/act1";
        const string CutsceneDir = "Assets/_Wolf/Content/Cutscenes/act1";
        const string PanelPath = "Assets/_Wolf/UI/Shared/PanelSettings_Main.asset";
        const string ScenePath = "Assets/_Wolf/Scenes/Sandboxes/S_story.unity";

        [MenuItem("Wolf/Sandboxes/Build Story Sandbox")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Load after NewScene: a new scene unloads unused assets, and a reference held across it saves as null.
            var panel = PanelSettingsAsset();
            var cutscenes = ImportCutscenes();
            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cam.tag = "MainCamera";
            cam.transform.SetPositionAndRotation(new Vector3(0f, 2f, -6f), Quaternion.Euler(8f, 0f, 0f));
            var c = cam.GetComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.05f, 0.06f, 0.08f);

            var light = new GameObject("Moon", typeof(Light));
            light.GetComponent<Light>().type = LightType.Directional;
            light.GetComponent<Light>().intensity = 0.6f;
            light.transform.rotation = Quaternion.Euler(40f, -30f, 0f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(4f, 1f, 4f);

            StoryRig(panel, cutscenes, cam.transform);

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild(ScenePath);
            Debug.Log("[Story] built " + ScenePath + " with " + cutscenes.Count + " cutscene(s)");
        }

        /// <summary>The story's machinery for a scene (S_story and every level): the dialogue screen, the cutscene
        /// player, and the Saga runner with the Prologue and Ch 1 and checkpoint saves. <paramref name="placeholderCamera"/>
        /// is moved by placeholder cutscene shots; null in a level, whose Cinemachine brain owns the camera.</summary>
        public static DialogueRunner StoryRig(PanelSettings panel, List<CutsceneDef> cutscenes, Transform placeholderCamera)
        {
            var ui = new GameObject("DialogueScreen", typeof(UIDocument), typeof(DialogueScreen));
            var doc = ui.GetComponent<UIDocument>();
            doc.panelSettings = panel;
            doc.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Wolf/UI/Dialogue/Dialogue.uxml");

            var director = new GameObject("Cutscenes", typeof(PlayableDirector), typeof(TimelineDirector));
            var timeline = director.GetComponent<TimelineDirector>();
            director.GetComponent<PlayableDirector>().playOnAwake = false;
            timeline.PlaceholderCamera = placeholderCamera;

            var saga = new GameObject("Saga", typeof(DialogueRunner), typeof(DirectPlayStart), typeof(Wolf.Session.CheckpointService));
            var runner = saga.GetComponent<DialogueRunner>();
            runner.Scripts = new[]
            {
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/prologue.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch01.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch02.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch03.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch04.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch05.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch06.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch07.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch08.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch09.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch10.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch11.saga"),
                AssetDatabase.LoadAssetAtPath<SagaScriptAsset>(SagaDir + "/ch12.saga"),
            };
            runner.External = new[] { AssetDatabase.LoadAssetAtPath<TextAsset>(SagaDir + "/external.txt") };
            runner.Cutscenes = cutscenes.ToArray();
            runner.Timeline = timeline;
            runner.View = ui.GetComponent<DialogueScreen>();
            runner.Actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Wolf/Settings/Input/WolfControls.inputactions");
            runner.StartSequence = ""; // SessionFlow names it; DirectPlayStart (dlg_pro_start) when the scene is played on its own
            foreach (var s in runner.Scripts) if (s == null) throw new Exception("a Saga asset is missing under " + SagaDir);
            if (runner.Actions == null) throw new Exception("WolfControls.inputactions is missing");

            return runner;
        }

        public static void BuildBatch()
        {
            try
            {
                Build();
                AssetDatabase.SaveAssets();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        /// <summary>The one PanelSettings asset (tech 5.15): scale with screen size, 1920 x 1080, match 0.5.</summary>
        public static PanelSettings PanelSettingsAsset()
        {
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (panel != null) return panel;
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0.5f;
            Directory.CreateDirectory(Path.GetDirectoryName(PanelPath));
            AssetDatabase.CreateAsset(panel, PanelPath);
            return panel;
        }

        /// <summary>One CutsceneDef per ported stub (tech 6.3), its shots kept for the layout artist and the placeholder player.</summary>
        public static List<CutsceneDef> ImportCutscenes()
        {
            var list = new List<CutsceneDef>();
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>(SagaDir + "/cutscene_stubs.json");
            if (json == null) return list;
            Directory.CreateDirectory(CutsceneDir);
            foreach (var o in (List<object>)Json.Read(json.text))
            {
                var stub = (JsonObject)o;
                string id = stub.Str("id");
                string path = CutsceneDir + "/" + id + ".asset";
                var def = AssetDatabase.LoadAssetAtPath<CutsceneDef>(path);
                bool fresh = def == null;
                if (fresh) def = ScriptableObject.CreateInstance<CutsceneDef>();
                def.Id = id;
                def.Sequence = stub.Str("sequence");
                def.Shots.Clear();
                foreach (var so in stub.List("shots"))
                {
                    var s = (JsonObject)so;
                    string caption = s.Str("caption");
                    if (caption.Length == 0 && s.Str("text").Length > 0) caption = s.Str("text"); // a spoken shot
                    def.Shots.Add(new CutsceneDef.Shot
                    {
                        Caption = caption, Speaker = s.Str("who"), MinimumSeconds = s.Int("duration") * .001f, Backdrop = s.Str("bg"), Camera = s.Str("camera", "drift"),
                        Ambient = s.Str("ambient"), Sfx = s.Str("sfx"), Fx = s.Str("fx"), Fade = s.Str("fade"),
                    });
                }
                if (fresh) AssetDatabase.CreateAsset(def, path);
                else EditorUtility.SetDirty(def);
                list.Add(def);
            }
            return list;
        }

        static void AddToBuild(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
