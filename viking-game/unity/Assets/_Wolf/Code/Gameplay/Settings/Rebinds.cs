using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace Wolf.Settings.Unity
{
    /// <summary>
    /// Interactive rebinding for the controls screen (tech 5.17). The screen saves the result with
    /// <see cref="Save"/> into <c>GameSettings.Controls.Bindings</c> and applies the settings.
    /// </summary>
    public static class Rebinds
    {
        /// <summary>Waits for the next press for binding <paramref name="index"/> of <paramref name="action"/>, on the
        /// binding's own device kind; Escape cancels. <paramref name="done"/> gets true when a binding was taken.</summary>
        public static InputActionRebindingExtensions.RebindingOperation Start(InputAction action, int index, Action<bool> done)
        {
            bool wasOn = action.enabled;
            action.Disable(); // an enabled action can't be rebound
            bool pad = action.bindings[index].groups != null && action.bindings[index].groups.Contains("Gamepad");
            var op = action.PerformInteractiveRebinding(index)
                .WithControlsExcluding("<Pointer>/position")
                .WithControlsExcluding("<Pointer>/delta")
                .WithControlsExcluding("<Gamepad>/start") // Start stays the pause button
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(0.1f);
            if (pad) op.WithControlsHavingToMatchPath("<Gamepad>");
            else op.WithControlsHavingToMatchPath("<Keyboard>").WithControlsHavingToMatchPath("<Mouse>");
            op.OnComplete(o => Finish(o, true)).OnCancel(o => Finish(o, false));
            return op.Start();

            void Finish(InputActionRebindingExtensions.RebindingOperation o, bool taken)
            {
                o.Dispose();
                if (wasOn) action.Enable();
                done?.Invoke(taken);
            }
        }

        /// <summary>Other actions in the same map bound to the same control for the same scheme: the screen warns.
        /// Maps are never on together, so a key shared across maps is fine.</summary>
        public static List<InputAction> Conflicts(InputAction action, int index)
        {
            var found = new List<InputAction>();
            var mine = action.bindings[index];
            if (mine.isComposite || string.IsNullOrEmpty(mine.effectivePath)) return found;
            foreach (var other in action.actionMap.actions)
            {
                var bindings = other.bindings;
                for (int i = 0; i < bindings.Count; i++)
                {
                    var b = bindings[i];
                    if ((other == action && i == index) || b.isComposite || found.Contains(other)) continue;
                    if (b.effectivePath == mine.effectivePath && SharesScheme(b.groups, mine.groups)) found.Add(other);
                }
            }
            return found;
        }

        static bool SharesScheme(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return true;
            foreach (var g in a.Split(';')) if (Array.IndexOf(b.Split(';'), g) >= 0) return true;
            return false;
        }

        public static void Reset(InputAction action, int index) => action.RemoveBindingOverride(index);
        public static void ResetAll(InputActionAsset asset) => asset.RemoveAllBindingOverrides();
        public static string Save(InputActionAsset asset) => asset.SaveBindingOverridesAsJson();
    }
}
