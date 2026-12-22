using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Wolf.Player;

namespace Wolf.Tests
{
    /// <summary>
    /// Tech 5.1's speeds through the real controller: a player rig spawned on a flat floor, driven forward through
    /// <see cref="PlayerInputReader.MoveOverride"/> for 2 s (0.5 s to reach speed, 1.5 s measured). Walk is a light
    /// stick tilt; sprint holds the gamepad's left stick press, which WolfControls binds to Sprint.
    /// </summary>
    public sealed class TraversalSpeedTests
    {
        const string ControlsPath = "Assets/_Wolf/Settings/Input/WolfControls.inputactions";

        GameObject _floor, _view, _player;
        Gamepad _pad;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = PlayWait.Frame;
            _floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _floor.name = "TestFloor";
            _floor.transform.position = new Vector3(0f, -0.5f, 40f);
            _floor.transform.localScale = new Vector3(20f, 1f, 120f);
            _view = new GameObject("TestView"); // looks along +z, so the stick's forward is +z
        }

        [TearDown]
        public void TearDown()
        {
            if (_pad != null) InputSystem.RemoveDevice(_pad);
            _pad = null;
            Object.Destroy(_player);
            Object.Destroy(_view);
            Object.Destroy(_floor);
            Time.captureDeltaTime = 0f;
        }

        [UnityTest]
        public IEnumerator JogIsThreeAndAHalfMetresASecond() => Run(new Vector2(0f, 1f), false, 3.5f, Gait.Jog);

        [UnityTest]
        public IEnumerator WalkIsOneAndAHalfMetresASecond() => Run(new Vector2(0f, 0.3f), false, 1.5f, Gait.Walk);

        [UnityTest]
        public IEnumerator SprintIsSixMetresASecond() => Run(new Vector2(0f, 1f), true, 6f, Gait.Sprint);

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator ChildShiftDrainsStaminaAndReleasesToJog()
        {
            _player=Spawn(Vector3.zero,_view.transform,UnityEditor.AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath));
            var travel=_player.GetComponent<TraversalController>();
            travel.Def=UnityEditor.AssetDatabase.LoadAssetAtPath<LocomotionDef>("Assets/_Wolf/Content/Player/LocomotionDef_Child.asset");
            var keys=InputSystem.AddDevice<Keyboard>();
            try
            {
                _player.GetComponent<PlayerInputReader>().MoveOverride=Vector2.up;
                yield return PlayWait.Frames(30);
                Assert.That(travel.Speed,Is.EqualTo(2.5f).Within(.1f));
                // Change the virtual device directly without requiring Game view focus.
                InputSystem.EnableDevice(keys);
                Assert.IsTrue(keys.enabled,"Keyboard disabled");
                void Shift(float value)
                {
                    using (StateEvent.From(keys,out var press))
                    {
                        keys.leftShiftKey.WriteValueIntoEvent(value,press);
                        InputState.Change(keys,press,InputUpdateType.Dynamic);
                    }
                }
                Shift(1f);
                Assert.IsTrue(keys.leftShiftKey.isPressed);
                Assert.IsTrue(travel.Input.SprintHeld,"Shift binding");
                yield return PlayWait.Frames(45);
                Assert.AreEqual(Gait.Sprint,travel.Gait);
                Assert.That(travel.Speed,Is.GreaterThan(3.9f));
                float share=travel.SprintShare;
                Assert.That(share,Is.InRange(.88f,.95f));
                Shift(0f);
                Assert.IsFalse(travel.Input.SprintHeld);
                yield return PlayWait.Frames(90);
                Assert.AreEqual(Gait.Jog,travel.Gait);
                Assert.AreEqual(share,travel.SprintShare,.01f);
                yield return PlayWait.Frames(60);
                Assert.Greater(travel.SprintShare,share);
            }
            finally
            {
                InputSystem.RemoveDevice(keys);
            }
        }
#endif

        IEnumerator Run(Vector2 stick, bool sprint, float expected, Gait gait)
        {
            InputActionAsset actions = null;
#if UNITY_EDITOR
            if (sprint) actions = UnityEditor.AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
#endif
            if (sprint && actions == null) Assert.Ignore("WolfControls.inputactions is only loadable in the editor");

            _player = Spawn(Vector3.zero, _view.transform, actions);
            var input = _player.GetComponent<PlayerInputReader>();
            var traversal = _player.GetComponent<TraversalController>();
            yield return PlayWait.Frames(10); // settles onto the floor

            if (sprint)
            {
                _pad = InputSystem.AddDevice<Gamepad>(); // added after the map is on, so the press is a change it sees
                InputSystem.QueueStateEvent(_pad, new GamepadState(GamepadButton.LeftStick));
                yield return PlayWait.Until(() => input.SprintHeld, 10);
                Assert.IsTrue(input.SprintHeld, "the gamepad's stick press never reached the Sprint action");
            }

            input.MoveOverride = stick;
            yield return PlayWait.Frames(30); // reach speed (jog takes 0.15 s, sprint about 0.26 s)
            Vector3 from = _player.transform.position;
            float t0 = Time.time;
            yield return PlayWait.Frames(90);
            float speed = PlayWait.Flat(_player.transform.position - from).magnitude / (Time.time - t0);

            if (sprint)
            {
                float spent=traversal.SprintShare;
                Assert.That(spent,Is.InRange(.69f,.8f));
                input.MoveOverride=Vector2.zero;
                yield return PlayWait.Frames(90);
                Assert.AreEqual(spent,traversal.SprintShare,.01f);
                yield return PlayWait.Frames(60);
                Assert.Greater(traversal.SprintShare,spent);
            }
            else Assert.AreEqual(gait, traversal.Gait);
            Assert.That(speed, Is.EqualTo(expected).Within(expected * 0.1f), gait + " speed");
        }

        /// <summary>The traversal half of the player rig (SandboxKit builds the full one), on design defaults.</summary>
        public static GameObject Spawn(Vector3 at, Transform view, InputActionAsset actions)
        {
            var go = new GameObject("TestPlayer");
            go.SetActive(false); // fields first, then Awake
            go.transform.position = at;
            go.AddComponent<CharacterController>();
            go.AddComponent<LocomotionMotor>();
            var input = go.AddComponent<PlayerInputReader>();
            input.Actions = actions;
            var traversal = go.AddComponent<TraversalController>();
            traversal.Def = ScriptableObject.CreateInstance<LocomotionDef>();
            traversal.Input = input;
            traversal.CameraView = view;
            go.SetActive(true);
            return go;
        }
    }
}
