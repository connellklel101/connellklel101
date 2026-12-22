using System;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using Wolf.Combat;
using Wolf.Player;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Greybox parts for the sandboxes: the palette (URP Lit materials saved as assets), primitive blocks, the light,
    /// and the player rig with its camera rigs (tech 5.1-5.3). Editor only; everything it builds is plain scene data.
    /// </summary>
    public sealed class SandboxKit
    {
        public const string MaterialDir = "Assets/_Wolf/Art/Placeholder/Materials";
        public const string LocomotionPath = "Assets/_Wolf/Content/Player/LocomotionDef.asset";
        public const string ControlsPath = "Assets/_Wolf/Settings/Input/WolfControls.inputactions";

        public readonly Material Ground, Wall, Pillar, Path, Marker, MarkerMajor, Ramp, Step, Body, Skin, Accent, Steel, Wood;
        public readonly LocomotionDef Locomotion;
        public readonly InputActionAsset Controls;

        public SandboxKit()
        {
            Ground = Mat("M_Ground", new Color(0.42f, 0.44f, 0.4f), 0.1f);
            Wall = Mat("M_Wall", new Color(0.55f, 0.52f, 0.47f), 0.1f);
            Pillar = Mat("M_Pillar", new Color(0.36f, 0.33f, 0.3f), 0.15f);
            Path = Mat("M_Path", new Color(0.62f, 0.58f, 0.45f), 0.1f);
            Marker = Mat("M_Marker", new Color(0.95f, 0.85f, 0.2f), 0.3f);
            MarkerMajor = Mat("M_MarkerMajor", new Color(0.9f, 0.35f, 0.15f), 0.3f);
            Ramp = Mat("M_Ramp", new Color(0.45f, 0.55f, 0.62f), 0.1f);
            Step = Mat("M_Step", new Color(0.5f, 0.6f, 0.45f), 0.1f);
            Body = Mat("M_PlayerBody", new Color(0.2f, 0.32f, 0.5f), 0.2f);
            Skin = Mat("M_Skin", new Color(0.85f, 0.68f, 0.55f), 0.3f);
            Accent = Mat("M_Accent", new Color(0.95f, 0.95f, 0.9f), 0.3f);
            Steel = Mat("M_Steel", new Color(0.55f, 0.57f, 0.6f), 0.7f);
            Wood = Mat("M_Wood", new Color(0.45f, 0.3f, 0.18f), 0.15f);

            Locomotion = AssetDatabase.LoadAssetAtPath<LocomotionDef>(LocomotionPath);
            if (Locomotion == null)
            {
                Locomotion = ScriptableObject.CreateInstance<LocomotionDef>(); // the class defaults are the design's numbers
                SandboxBuilder.EnsureFolder(System.IO.Path.GetDirectoryName(LocomotionPath).Replace('\\', '/'));
                AssetDatabase.CreateAsset(Locomotion, LocomotionPath);
            }
            Controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
            if (Controls == null) throw new Exception("missing " + ControlsPath);
        }

        public static Material Mat(string name, Color colour, float smoothness)
        {
            SandboxBuilder.EnsureFolder(MaterialDir);
            string path = MaterialDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool fresh = m == null;
            if (fresh)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new Exception("shader 'Universal Render Pipeline/Lit' not found");
                m = new Material(shader) { name = name };
            }
            m.SetColor("_BaseColor", colour);
            m.SetFloat("_Smoothness", smoothness);
            if (fresh) AssetDatabase.CreateAsset(m, path);
            else EditorUtility.SetDirty(m);
            return m;
        }

        // ---- Blocks ----

        /// <summary>A primitive with this material; its collider stays unless <paramref name="solid"/> is false.</summary>
        public static GameObject Block(PrimitiveType shape, string name, Transform parent, Vector3 at, Vector3 size, Material m, bool solid = true)
            => Block(shape, name, parent, at, Quaternion.identity, size, m, solid);

        public static GameObject Block(PrimitiveType shape, string name, Transform parent, Vector3 at, Quaternion rotation, Vector3 size, Material m, bool solid = true)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            if (!solid) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localRotation = rotation;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        public static Transform Group(string name, Transform parent = null)
        {
            var t = new GameObject(name).transform;
            if (parent != null) t.SetParent(parent, false);
            return t;
        }

        public static Light Sun()
        {
            var go = new GameObject("Sun");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.7f;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.shadows = LightShadows.Soft;
            light.GetUniversalAdditionalLightData();
            return light;
        }

        // ---- Player ----

        public static Camera MainCamera(Vector3 at, Quaternion facing)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetPositionAndRotation(at, facing);
            var cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 600f;
            cam.fieldOfView = 55f;
            go.AddComponent<AudioListener>();
            var brain = go.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.4f);
            cam.GetUniversalAdditionalCameraData();
            return cam;
        }

        /// <summary>
        /// The player (tech 5.1, 5.3): a 1.8 m capsule with a nose so facing reads, the controller, motor, traversal
        /// and input reader, the fighter with its hurtboxes, lock point, weapon pivot (Tip and Base) and shield, the
        /// lock-on service and the combat driver. Directions are taken from <paramref name="view"/>.
        /// </summary>
        public GameObject Player(Vector3 at, Quaternion facing, Transform view, LocomotionDef def = null)
        {
            var Locomotion = def != null ? def : this.Locomotion;
            var root = new GameObject("Player") { tag = "Player" };
            root.transform.SetPositionAndRotation(at, facing);
            var cc = root.AddComponent<CharacterController>();
            cc.height = Locomotion.Height;
            cc.radius = Locomotion.Radius;
            cc.center = new Vector3(0f, Locomotion.Height / 2f, 0f);
            cc.slopeLimit = 45f;
            cc.stepOffset = 0.3f;
            root.AddComponent<LocomotionMotor>().Gravity = Locomotion.Gravity;

            var input = root.AddComponent<PlayerInputReader>();
            input.Actions = Controls;
            var move = root.AddComponent<TraversalController>();
            move.Def = Locomotion;
            move.Input = input;
            move.CameraView = view;

            if (def == null) AddUlfr(root.transform);
            else
            {
                var visual = Group("Visual", root.transform);
                Block(PrimitiveType.Capsule, "Body", visual, new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.9f, 0.7f), Body, false);
                Block(PrimitiveType.Sphere, "Head", visual, new Vector3(0f, 1.62f, 0f), new Vector3(0.3f, 0.3f, 0.3f), Skin, false);
                Block(PrimitiveType.Cube, "Nose", visual, new Vector3(0f, 1.62f, 0.17f), new Vector3(0.08f, 0.08f, 0.14f), Accent, false);
                Block(PrimitiveType.Cube, "Belt", visual, new Vector3(0f, 0.95f, 0.3f), new Vector3(0.3f, 0.08f, 0.12f), Accent, false);
                visual.localScale = Vector3.one * (Locomotion.Height / 1.8f); // the figure above is drawn for 1.8 m
            }

            var impulse = root.AddComponent<CinemachineImpulseSource>();
            impulse.ImpulseDefinition.ImpulseChannel = 1;
            impulse.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            impulse.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            impulse.ImpulseDefinition.ImpulseDuration = 0.2f;

            var fighter = root.AddComponent<Combatant>(); // adds its HitDetector
            fighter.Team = Team.Player;
            fighter.Weapon = WeaponKind.Sword;
            fighter.HasShield = true;
            fighter.Impulse = impulse;
            fighter.LockPoint = Group("LockPoint", root.transform);
            fighter.LockPoint.localPosition = new Vector3(0f, 1.3f, 0f);
            Hurtbox.Add(fighter, HitZone.Legs, 0.45f, 0.9f, 0.3f); // the sizes Combatant would give a 1.8 m body
            Hurtbox.Add(fighter, HitZone.Body, 1.15f, 0.8f, 0.35f);
            Hurtbox.Add(fighter, HitZone.Head, 1.62f, 0.32f, 0.16f);

            // Weapon pivot at the right shoulder, the blade along +z (WeaponSwing's rest pose), sockets for the sweep.
            var pivot = Group("WeaponPivot", root.transform);
            pivot.localPosition = new Vector3(0.32f, 1.35f, 0.1f);
            pivot.localRotation = Quaternion.Euler(35f, 15f, 0f);
            float length = Mathf.Clamp(AttackDef.ReachOf(fighter.Weapon) - 0.6f, 0.35f, 1.9f);
            var blade = Block(PrimitiveType.Cube, "Blade", pivot, new Vector3(0f, 0f, 0.12f + length * 0.5f), new Vector3(0.05f, 0.08f, length), Steel, false);
            Block(PrimitiveType.Cube, "Grip", pivot, new Vector3(0f, 0f, 0.02f), new Vector3(0.04f, 0.04f, 0.22f), Wood, false);
            var bas = Group("Base", pivot);
            bas.localPosition = new Vector3(0f, 0f, 0.15f);
            var tip = Group("Tip", pivot);
            tip.localPosition = new Vector3(0f, 0f, 0.12f + length);
            var shield = Block(PrimitiveType.Cylinder, "Shield", root.transform, new Vector3(-0.38f, 1.05f, 0.18f), new Vector3(0.65f, 0.03f, 0.65f), Wood, false);

            var detector = root.GetComponent<HitDetector>();
            detector.Owner = fighter;
            detector.Tip = tip;
            detector.Base = bas;
            var swing = root.AddComponent<WeaponSwing>();
            swing.Owner = fighter;
            swing.Pivot = pivot;
            swing.Blade = blade.GetComponent<Renderer>();
            swing.Shield = shield.transform;

            var lockOn = root.AddComponent<LockOnService>();
            lockOn.Self = fighter;
            lockOn.Input = input;
            lockOn.Traversal = move;
            lockOn.View = view;
            var combat = root.AddComponent<PlayerCombat>();
            combat.Self = fighter;
            combat.Input = input;
            combat.Traversal = move;
            combat.LockOn = lockOn;
            combat.View = view;
            return root;
        }

        public static void AddUlfr(Transform player)
        {
            const string art = "Assets/_Wolf/Art/Ulfr/";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(art + "Ulfr.fbx");
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, player);
            visual.name = "Visual";
            visual.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial =
                AssetDatabase.LoadAssetAtPath<Material>(art + "Ulfr.mat");
            visual.AddComponent<UlfrPose>();
        }

        /// <summary>
        /// The camera rigs (tech 5.2): a proxy that follows the player, the exploration camera (three-ring orbit bound
        /// in world space, middle ring 4.5 m, damping 0.3, rotation composer, impulse listener) and the lock-on camera
        /// aimed at a target group holding the player. PlayerCamera feeds look input and swaps them by priority.
        /// </summary>
        public static PlayerCamera CameraRig(GameObject player)
        {
            var rig = new GameObject("CameraRig");
            var fighter = player.GetComponent<Combatant>();

            var proxy = Group("CameraTarget", rig.transform);
            proxy.SetPositionAndRotation(player.transform.position + Vector3.up * 1.55f, Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f));
            proxy.gameObject.AddComponent<Wolf.Player.CameraTarget>().Player = player.transform;

            var exploreGo = new GameObject("CM Explore");
            exploreGo.transform.SetParent(rig.transform, false);
            var explore = exploreGo.AddComponent<CinemachineCamera>();
            explore.Priority.Value = 10;
            explore.Follow = proxy;
            explore.Lens.FieldOfView = 55f;
            var orbit = exploreGo.AddComponent<CinemachineOrbitalFollow>();
            orbit.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.ThreeRing;
            orbit.Orbits = new Cinemachine3OrbitRig.Settings
            {
                SplineCurvature = 0.5f,
                Top = new Cinemachine3OrbitRig.Orbit { Height = 2.6f, Radius = 3f },
                Center = new Cinemachine3OrbitRig.Orbit { Height = 0.4f, Radius = 4.5f },
                Bottom = new Cinemachine3OrbitRig.Orbit { Height = -1f, Radius = 3f },
            };
            orbit.TrackerSettings.BindingMode = BindingMode.WorldSpace;
            orbit.TrackerSettings.PositionDamping = new Vector3(0.3f, 0.3f, 0.3f);
            orbit.HorizontalAxis.Value = player.transform.eulerAngles.y;
            exploreGo.AddComponent<CinemachineRotationComposer>();
            Listener(exploreGo);

            var group = new GameObject("LockGroup").AddComponent<CinemachineTargetGroup>();
            group.transform.SetParent(rig.transform, false);
            group.AddMember(fighter != null && fighter.LockPoint != null ? fighter.LockPoint : player.transform, 1f, 0.5f);

            var lockGo = new GameObject("CM LockOn");
            lockGo.transform.SetParent(rig.transform, false);
            var lockCam = lockGo.AddComponent<CinemachineCamera>();
            lockCam.Priority.Value = 0;
            lockCam.Follow = proxy;
            lockCam.LookAt = group.transform;
            lockCam.Lens.FieldOfView = 55f;
            var follow = lockGo.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0.7f, 0.6f, -4.5f);
            follow.TrackerSettings.BindingMode = BindingMode.LockToTargetWithWorldUp;
            follow.TrackerSettings.PositionDamping = new Vector3(0.3f, 0.3f, 0.3f);
            lockGo.AddComponent<CinemachineRotationComposer>();
            Listener(lockGo);

            var cam = rig.AddComponent<PlayerCamera>();
            cam.Input = player.GetComponent<PlayerInputReader>();
            cam.Orbit = orbit;
            cam.Explore = explore;
            cam.LockOn = lockCam;
            cam.LockGroup = group;
            cam.Player = player.transform;
            var lockOn = player.GetComponent<LockOnService>();
            if (lockOn != null) lockOn.Camera = cam;
            return cam;
        }

        static void Listener(GameObject go)
        {
            var l = go.AddComponent<CinemachineImpulseListener>();
            l.ChannelMask = 1;
            l.Gain = 1f;
            l.UseCameraSpace = true;
        }
    }
}
