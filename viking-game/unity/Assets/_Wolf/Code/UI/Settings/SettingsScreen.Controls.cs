using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Settings.Unity;

namespace Wolf.UI
{
    // The Controls tab (tech 5.17): a row per action and binding slot, a keyboard-and-mouse cell, a gamepad cell and a
    // reset cell. Overrides go into the draft as the Input System's JSON and apply live like any other setting.
    public sealed partial class SettingsScreen
    {
        const string BindHint = "Select a binding and press the new key or button. Reset puts this line back.";

        InputActionRebindingExtensions.RebindingOperation _rebind;

        void BuildControls()
        {
            if (Controls == null)
            {
                Heading("No input asset is linked to the settings screen.");
                return;
            }
            foreach (var map in Controls.actionMaps)
            {
                Heading(Spaced(map.name));
                var heads = new VisualElement();
                heads.AddToClassList("set-bind-heads");
                heads.Add(Head("Keyboard and mouse", false));
                heads.Add(Head("Gamepad", false));
                heads.Add(Head("", true));
                _body.Add(heads);
                foreach (var action in map.actions)
                    // Pointer plumbing (Point, Click, ScrollWheel) can't be usefully rebound: not listed.
                    if (action.name is not ("Point" or "Click" or "ScrollWheel")) AddBindingRows(action);
            }
        }

        static Label Head(string text, bool reset)
        {
            var l = new Label(text);
            l.AddToClassList("wolf-bind-head");
            if (reset) l.AddToClassList("wolf-bind--reset");
            return l;
        }

        /// <summary>A row per binding slot: whole bindings pair the n-th keyboard-and-mouse one with the n-th gamepad
        /// one ("Move" is the stick); a composite's parts get a row each ("Move up"), with no gamepad cell.</summary>
        void AddBindingRows(InputAction action)
        {
            var kbm = new List<int>();
            var pad = new List<int>();
            var parts = new List<int>();
            int composites = 0;
            var bindings = action.bindings;
            for (int i = 0; i < bindings.Count; i++)
            {
                if (bindings[i].isComposite) composites++;
                else if (bindings[i].isPartOfComposite) parts.Add(i);
                else (IsPad(bindings[i]) ? pad : kbm).Add(i);
            }
            string name = Named(action.name);
            for (int k = 0; k < Math.Max(kbm.Count, pad.Count); k++)
                AddBindingRow(action, k < kbm.Count ? kbm[k] : -1, k < pad.Count ? pad[k] : -1, k == 0 ? name : name + " (" + (k + 1) + ")");
            foreach (int i in parts)
            {
                // Only when two composites share the action (arrows and WASD) does the label need the composite's name.
                string label = name + " " + bindings[i].name + (composites > 1 ? " (" + CompositeOf(action, i) + ")" : "");
                if (IsPad(bindings[i])) AddBindingRow(action, -1, i, label);
                else AddBindingRow(action, i, -1, label);
            }
        }

        void AddBindingRow(InputAction action, int kbm, int pad, string label)
        {
            var root = new VisualElement();
            root.AddToClassList("wolf-row");
            var name = new Label(label);
            name.AddToClassList("wolf-row__label");
            root.Add(name);
            var cells = new List<VisualElement>();
            for (int c = 0; c < 3; c++)
            {
                var cell = c == 2 ? new Label("Reset") : new VisualElement();
                if (c < 2) cell.Add(new Label());
                cell.AddToClassList("wolf-bind");
                if (c == 2) cell.AddToClassList("wolf-bind--reset");
                cells.Add(cell);
                root.Add(cell);
            }

            int[] index = { kbm, pad };
            bool Usable(int c) => c < 2
                ? index[c] >= 0 && !Locked(action.bindings[index[c]])
                : Overridden(action, kbm) || Overridden(action, pad);
            var row = Cells(root, BindHint, cells, new Action[]
            {
                () => StartRebind(action, kbm, label), () => StartRebind(action, pad, label), () => ResetBinding(action, kbm, pad),
            }, Usable);
            row.Name = label;

            var cellsRefresh = row.Refresh;
            row.Refresh = () =>
            {
                row.Hint = BindHint;
                row.Warn = false;
                for (int c = 0; c < 2; c++)
                {
                    var cell = cells[c];
                    int i = index[c];
                    cell.EnableInClassList("wolf-bind--none", i < 0);
                    MenuKit.Show(cell[0], i >= 0);
                    if (i >= 0) Glyphs.Put((Label)cell[0], Shown(action, i), c == 1);
                    // Only a player's own change is checked: the authored maps share keys on purpose (Look and
                    // SwitchTarget on the right stick, Cancel and Pause on Escape).
                    var clash = i >= 0 && Overridden(action, i) ? Rebinds.Conflicts(action, i) : null;
                    bool warn = clash != null && clash.Count > 0;
                    cell.EnableInClassList("wolf-bind--conflict", warn);
                    if (!warn) continue;
                    row.Warn = true;
                    row.Hint = "Also used by " + NamesOf(clash) + " (" + Spaced(action.actionMap.name) + "): change one of them.";
                }
                cellsRefresh();
            };
            AddRow(row);
        }

        void StartRebind(InputAction action, int index, string label)
        {
            if (index < 0) return;
            Cue(UiSound.Select);
            bool pad = IsPad(action.bindings[index]);
            // shortcut: only Escape cancels (Rebinds.Start); a gamepad-only player binds whatever is pressed, and Reset
            // undoes it. Add a pad cancel (hold East) if testers trip on it.
            OpenDialog(label, pad ? "Press a gamepad button or move a stick. Escape cancels." : "Press a key or a mouse button. Escape cancels.", null);
            _rebind = Rebinds.Start(action, index, taken =>
            {
                _rebind = null;
                HideDialog();
                _waitRelease = true; // the key just bound, or Escape, must not also act on this screen
                if (taken) SaveBindings();
                else RefreshAll();
                Cue(taken ? UiSound.Confirm : UiSound.Back);
            });
        }

        void ResetBinding(InputAction action, int kbm, int pad)
        {
            if (kbm >= 0) Rebinds.Reset(action, kbm);
            if (pad >= 0) Rebinds.Reset(action, pad);
            SaveBindings();
            Cue(UiSound.Confirm);
        }

        void SaveBindings()
        {
            _draft.Controls.Bindings = Rebinds.Save(Controls);
            Changed();
        }

        static bool IsPad(InputBinding b) =>
            (b.groups != null && b.groups.Contains("Gamepad")) || (b.path != null && b.path.StartsWith("<Gamepad>"));

        /// <summary>Pointer movement and the wheel can't be taken from a press: shown, never rebound.</summary>
        static bool Locked(InputBinding b) =>
            b.path != null && (b.path.Contains("/delta") || b.path.StartsWith("<Pointer>") || b.path.EndsWith("/scroll"));

        static bool Overridden(InputAction action, int index) => index >= 0 && !string.IsNullOrEmpty(action.bindings[index].overridePath);

        static string Shown(InputAction action, int index)
        {
            string path = action.bindings[index].effectivePath ?? "";
            if (path.EndsWith("/delta")) return "Mouse";
            if (path.EndsWith("/scroll")) return "Mouse wheel";
            string s = action.GetBindingDisplayString(index);
            return string.IsNullOrEmpty(s) ? "-" : s;
        }

        static string CompositeOf(InputAction action, int part)
        {
            for (int i = part; i >= 0; i--) if (action.bindings[i].isComposite) return action.bindings[i].name;
            return "";
        }

        static string NamesOf(List<InputAction> actions)
        {
            var names = new string[actions.Count];
            for (int i = 0; i < names.Length; i++) names[i] = Named(actions[i].name);
            return string.Join(", ", names);
        }

        /// <summary>An action's name for players: a few by hand, the rest spaced ("HeavyAttack" as "Heavy attack").</summary>
        static string Named(string action) => action switch
        {
            "TabPrev" => "Previous tab",
            "TabNext" => "Next tab",
            "LockOn" => "Lock on",
            "SwitchTarget" => "Switch target",
            "HeavyAttack" => "Heavy attack",
            _ when action.StartsWith("Option") && action.Length > 6 => "Choice " + action.Substring(6),
            _ => Spaced(action),
        };

        /// <summary>"HeavyAttack" as "Heavy Attack".</summary>
        static string Spaced(string name)
        {
            var sb = new StringBuilder(name.Length + 4);
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1])) sb.Append(' ');
                sb.Append(name[i]);
            }
            return sb.ToString();
        }
    }
}
