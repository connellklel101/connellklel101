using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.AI;
using Wolf.Combat;
using Wolf.Core;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Builds the greybox sandboxes (tech 5.1-5.4): Boot.unity, S_combat_arena (a 30 m walled arena, the player and
    /// camera rigs, three raider waves run by a CombatDirector) and S_traversal (slopes, steps, a crouch ceiling and a
    /// 50 m straight marked every 5 m). Batch:
    /// <c>-executeMethod Wolf.EditorTools.SandboxBuilder.BuildAllBatch</c>.
    /// </summary>
    public static class SandboxBuilder
    {
        public const string BootScene = "Assets/_Wolf/Scenes/Boot.unity";
        public const string ArenaScene = "Assets/_Wolf/Scenes/Sandboxes/S_combat_arena.unity";
        public const string TraversalScene = "Assets/_Wolf/Scenes/Sandboxes/S_traversal.unity";
        const string EncounterPath = "Assets/_Wolf/Content/Encounters/enc_sandbox_arena.asset";
        const string EnemyDir = "Assets/_Wolf/Content/Enemies";

        [MenuItem("Wolf/Sandboxes/Build Boot, Combat Arena and Traversal")]
        public static void BuildAll()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var kit = new SandboxKit();
            BuildBoot();
            BuildArena(kit);
            BuildTraversal(kit);
            // shortcut: Boot loads nothing yet, so a built player opens the arena (EnsureBooted boots any scene);
            // put Boot first once it loads the main menu.
            SetBuildScenes(ArenaScene, TraversalScene, BootScene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Sandbox] built " + BootScene + ", " + ArenaScene + " and " + TraversalScene);
        }

        public static void BuildAllBatch()
        {
            try
            {
                BuildAll();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[Sandbox] build failed: " + e);
                EditorApplication.Exit(1);
            }
        }

        public static void BuildBoot()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Boot").AddComponent<GameBootstrap>();
            Save(scene, BootScene);
        }

        // ---- Combat arena ----

        public static void BuildArena(SandboxKit kit)
        {
            var encounter = ArenaEncounter();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SandboxKit.Sun();

            var level = SandboxKit.Group("Arena");
            SandboxKit.Block(PrimitiveType.Cube, "Ground", level, new Vector3(0f, -0.1f, 0f), new Vector3(32f, 0.2f, 32f), kit.Ground);
            const float half = 15f, wallHeight = 1f, thick = 0.4f;
            SandboxKit.Block(PrimitiveType.Cube, "Wall N", level, new Vector3(0f, wallHeight / 2f, half), new Vector3(2f * half + thick, wallHeight, thick), kit.Wall);
            SandboxKit.Block(PrimitiveType.Cube, "Wall S", level, new Vector3(0f, wallHeight / 2f, -half), new Vector3(2f * half + thick, wallHeight, thick), kit.Wall);
            SandboxKit.Block(PrimitiveType.Cube, "Wall E", level, new Vector3(half, wallHeight / 2f, 0f), new Vector3(thick, wallHeight, 2f * half + thick), kit.Wall);
            SandboxKit.Block(PrimitiveType.Cube, "Wall W", level, new Vector3(-half, wallHeight / 2f, 0f), new Vector3(thick, wallHeight, 2f * half + thick), kit.Wall);
            foreach (var p in new[] { new Vector3(-7f, 0f, -4f), new Vector3(7f, 0f, -4f), new Vector3(-7f, 0f, 5f), new Vector3(7f, 0f, 5f) })
                SandboxKit.Block(PrimitiveType.Cylinder, "Pillar", level, p + Vector3.up * 1.5f, new Vector3(1.2f, 1.5f, 1.2f), kit.Pillar);
            SandboxKit.Block(PrimitiveType.Cube, "Crate", level, new Vector3(-3f, 0.4f, 1f), new Vector3(0.8f, 0.8f, 0.8f), kit.Wood);
            SandboxKit.Block(PrimitiveType.Cube, "Crate", level, new Vector3(3.5f, 0.4f, -1.5f), Quaternion.Euler(0f, 25f, 0f), new Vector3(0.8f, 0.8f, 0.8f), kit.Wood);

            // Spawn points along the far side, 18-20 m from the player: the raiders take a few seconds to close in.
            var spawns = SandboxKit.Group("SpawnPoints");
            Spawn(spawns, "Spawn_A", new Vector3(-6f, 0f, 11f));
            Spawn(spawns, "Spawn_B", new Vector3(6f, 0f, 11f));
            Spawn(spawns, "Spawn_C", new Vector3(0f, 0f, 12.5f));
            Spawn(spawns, "Spawn_D", new Vector3(-11.5f, 0f, 8f));
            Spawn(spawns, "Spawn_E", new Vector3(11.5f, 0f, 8f));

            PlayerAndCameras(kit, new Vector3(0f, 0f, -9f), Quaternion.identity, out var player);

            var director = new GameObject("CombatDirector").AddComponent<CombatDirector>();
            director.Encounter = encounter;
            director.BeginOnStart = true;
            director.Player = player.GetComponent<Combatant>();
            director.SpawnRoot = spawns;

            Save(scene, ArenaScene);
        }

        static void Spawn(Transform parent, string name, Vector3 at)
        {
            var t = SandboxKit.Group(name, parent);
            t.localPosition = at;
            t.localRotation = Quaternion.LookRotation(-at.normalized); // faces the middle
        }

        /// <summary>Three waves: two raiders, three raiders, then two raiders and their leader with a Dane axe.</summary>
        static EncounterDef ArenaEncounter()
        {
            var raider = Archetype("arch_raider", a =>
            {
                a.Id = "raider";
                a.Weapon = WeaponKind.Sword;
                a.Armour = ArmourKind.Wool;
                a.Helmet = HelmetKind.None;
                a.HasShield = true;
                a.Leader = false;
                a.Aggression = 0.5f;
                a.MoraleThreshold = 0.4f;
                a.Colour = new Color(0.55f, 0.25f, 0.2f);
            });
            var leader = Archetype("arch_raider_leader", a =>
            {
                a.Id = "raider_leader";
                a.Weapon = WeaponKind.DaneAxe;
                a.Armour = ArmourKind.Mail;
                a.Helmet = HelmetKind.OpenFaced;
                a.HasShield = false; // two hands on the axe
                a.Leader = true;
                a.Aggression = 0.7f;
                a.MoraleThreshold = 1f;
                a.Colour = new Color(0.3f, 0.08f, 0.08f);
            });

            var def = LoadOrCreate<EncounterDef>(EncounterPath);
            def.Id = "sandbox_arena";
            def.Kind = EncounterKind.Combat;
            def.Win = WinRule.AllDead;
            def.WaveDelay = 3f;
            def.Morale = true;
            def.Waves = new[]
            {
                new EncounterWave { Enemies = new[] { raider, raider }, SpawnPoints = new[] { "Spawn_A", "Spawn_B" } },
                new EncounterWave { Enemies = new[] { raider, raider, raider }, SpawnPoints = new[] { "Spawn_D", "Spawn_C", "Spawn_E" } },
                new EncounterWave { Enemies = new[] { raider, raider, leader }, SpawnPoints = new[] { "Spawn_A", "Spawn_B", "Spawn_C" } },
            };
            EditorUtility.SetDirty(def);
            return def;
        }

        internal static EnemyArchetype Archetype(string file, Action<EnemyArchetype> set)
        {
            var a = LoadOrCreate<EnemyArchetype>(EnemyDir + "/" + file + ".asset");
            set(a);
            EditorUtility.SetDirty(a);
            return a;
        }

        internal static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(path.Substring(0, path.LastIndexOf('/')));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        // ---- Traversal ----

        public static void BuildTraversal(SandboxKit kit)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SandboxKit.Sun();
            var level = SandboxKit.Group("Traversal");
            SandboxKit.Block(PrimitiveType.Cube, "Ground", level, new Vector3(0f, -0.1f, 20f), new Vector3(90f, 0.2f, 90f), kit.Ground);

            // The 50 m straight: a strip from z 0 to 50, a marker each side every 5 m (taller every 10 m).
            var straight = SandboxKit.Group("Straight50", level);
            SandboxKit.Block(PrimitiveType.Cube, "Strip", straight, new Vector3(0f, 0.005f, 25f), new Vector3(2f, 0.01f, 50f), kit.Path, false);
            for (int i = 0; i <= 10; i++)
            {
                bool major = i % 2 == 0;
                float h = major ? 1f : 0.5f;
                var size = new Vector3(0.3f, h, 0.3f);
                var m = major ? kit.MarkerMajor : kit.Marker;
                SandboxKit.Block(PrimitiveType.Cube, "Marker " + i * 5, straight, new Vector3(1.4f, h / 2f, i * 5f), size, m, false);
                SandboxKit.Block(PrimitiveType.Cube, "Marker " + i * 5, straight, new Vector3(-1.4f, h / 2f, i * 5f), size, m, false);
            }

            // Slopes of 15, 30 and 45 degrees, each 8 m long and 4 m wide, a block at the top to stand on.
            var slopes = SandboxKit.Group("Slopes", level);
            float[] angles = { 15f, 30f, 45f };
            for (int i = 0; i < angles.Length; i++)
                Slope(kit, slopes, new Vector3(-8f - i * 6f, 0f, 2f), angles[i], 8f, 4f);

            // Steps of 0.2, 0.35 and 0.5 m: three rises each, 1 m treads.
            var steps = SandboxKit.Group("Steps", level);
            float[] rises = { 0.2f, 0.35f, 0.5f };
            for (int i = 0; i < rises.Length; i++)
            {
                float x = 8f + i * 6f, h = rises[i];
                for (int k = 1; k <= 3; k++)
                    SandboxKit.Block(PrimitiveType.Cube, "Step " + h + " #" + k, steps, new Vector3(x, k * h / 2f, 2f + k - 0.5f), new Vector3(4f, k * h, 1f), kit.Step);
            }

            // A low ceiling: 1.4 m clear, above the 1.2 m crouch and below the 1.8 m stand.
            var crouch = SandboxKit.Group("CrouchTunnel", level);
            const float tunnelX = 30f, clear = 1.4f;
            SandboxKit.Block(PrimitiveType.Cube, "Side", crouch, new Vector3(tunnelX - 1.7f, 1.1f, 5f), new Vector3(0.4f, 2.2f, 6f), kit.Wall);
            SandboxKit.Block(PrimitiveType.Cube, "Side", crouch, new Vector3(tunnelX + 1.7f, 1.1f, 5f), new Vector3(0.4f, 2.2f, 6f), kit.Wall);
            SandboxKit.Block(PrimitiveType.Cube, "Ceiling", crouch, new Vector3(tunnelX, clear + 0.4f, 5f), new Vector3(3.8f, 0.8f, 6f), kit.Pillar);

            PlayerAndCameras(kit, new Vector3(0f, 0f, -4f), Quaternion.identity, out _);
            Save(scene, TraversalScene);
        }

        static void Slope(SandboxKit kit, Transform parent, Vector3 foot, float degrees, float length, float width)
        {
            const float thick = 0.4f;
            var rot = Quaternion.Euler(-degrees, 0f, 0f); // the far end rises
            float rad = degrees * Mathf.Deg2Rad, rise = length * Mathf.Sin(rad), run = length * Mathf.Cos(rad);
            Vector3 topCentre = foot + new Vector3(0f, rise / 2f, run / 2f);
            SandboxKit.Block(PrimitiveType.Cube, "Slope " + degrees, parent, topCentre - rot * Vector3.up * (thick / 2f), rot, new Vector3(width, thick, length), kit.Ramp);
            SandboxKit.Block(PrimitiveType.Cube, "Top " + degrees, parent, foot + new Vector3(0f, rise / 2f, run + 2f), new Vector3(width, rise, 4f), kit.Ramp);
        }

        // ---- Shared ----

        static void PlayerAndCameras(SandboxKit kit, Vector3 at, Quaternion facing, out GameObject player)
        {
            var cam = SandboxKit.MainCamera(at + facing * new Vector3(0f, 2f, -4.5f), facing * Quaternion.Euler(12f, 0f, 0f));
            player = kit.Player(at, facing, cam.transform);
            SandboxKit.CameraRig(player);
        }

        static void Save(UnityEngine.SceneManagement.Scene scene, string path)
        {
            EnsureFolder(path.Substring(0, path.LastIndexOf('/')));
            if (!EditorSceneManager.SaveScene(scene, path)) throw new Exception("could not save " + path);
        }

        /// <summary>These first, in order, then whatever else was listed (each once).</summary>
        static void SetBuildScenes(params string[] first)
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (var p in first) list.Add(new EditorBuildSettingsScene(p, true));
            foreach (var s in EditorBuildSettings.scenes)
                if (Array.IndexOf(first, s.path) < 0) list.Add(s);
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// <summary>Creates an Assets/... folder and its parents through the AssetDatabase.</summary>
        public static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            int slash = folder.LastIndexOf('/');
            string parent = folder.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder.Substring(slash + 1));
        }
    }
}
