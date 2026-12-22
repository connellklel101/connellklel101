using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Wolf.UI
{
    /// <summary>
    /// Key caps, mouse buttons and pad buttons drawn as pictures (.wolf-key in Controls.uss), from the binding the
    /// player really has. The last device touched decides which of the two is shown.
    /// </summary>
    public static class Glyphs
    {
        public static bool UsingPad => Gamepad.current != null
            && (Keyboard.current == null || Gamepad.current.lastUpdateTime > Keyboard.current.lastUpdateTime);

        /// <summary>The first key bound to an action, as the Input System shows it ("E", "LMB", "D-Pad/Up"); "" for none.</summary>
        public static string Of(InputAction action, bool pad)
        {
            string all = action?.GetBindingDisplayString(InputBinding.MaskByGroup(pad ? "Gamepad" : "Keyboard&Mouse")) ?? "";
            int more = all.IndexOf(" | ", System.StringComparison.Ordinal);
            return more > 0 ? all.Substring(0, more) : all;
        }

        /// <summary>A line that names both of an action's bindings ("E | X  Wax tablet") with only the one in use.</summary>
        public static string Plain(string text, InputActionAsset controls, bool pad)
        {
            if (string.IsNullOrEmpty(text) || controls == null || text.IndexOf(" | ", System.StringComparison.Ordinal) < 0) return text ?? "";
            foreach (var map in controls.actionMaps)
                foreach (var action in map.actions)
                {
                    string both = action.GetBindingDisplayString(), one = Of(action, pad);
                    if (one.Length > 0 && both.IndexOf(" | ", System.StringComparison.Ordinal) > 0) text = text.Replace(both, one);
                }
            return text;
        }

        /// <summary>Draws one binding on a label: a picture for the mouse, stick and pad cross, else a cap with its name.</summary>
        public static void Put(Label key, string binding, bool pad)
        {
            binding ??= "";
            string art = Art(binding, pad, out string text);
            if (key.text == text && key.userData as string == art) return;
            if (key.userData is string old) key.RemoveFromClassList(old);
            key.AddToClassList("wolf-key");
            if (art != null) key.AddToClassList(art);
            key.userData = art;
            key.text = text;
        }

        internal static string Art(string binding, bool pad, out string text)
        {
            text = "";
            switch (binding)
            {
                case "LMB": case "Left Button": return "wolf-key--mouse_l";
                case "RMB": case "Right Button": return "wolf-key--mouse_r";
                case "MMB": case "Middle Button": case "Scroll": case "Scroll/Y": case "Mouse wheel": return "wolf-key--mouse_m";
                case "D-Pad/Up": return "wolf-key--dpad_u";
                case "D-Pad/Down": return "wolf-key--dpad_d";
                case "D-Pad/Left": return "wolf-key--dpad_l";
                case "D-Pad/Right": return "wolf-key--dpad_r";
                case "LS": case "Left Stick Press": text = "L"; return "wolf-key--stick";
                case "RS": case "Right Stick Press": text = "R"; return "wolf-key--stick";
                case "Escape": text = "Esc"; return null;
            }
            text = binding;
            return pad && binding.Length == 1 ? "wolf-key--round" : null;
        }

        /// <summary>Fills <paramref name="host"/> with "key: what it does" pairs and keeps them right for the device in use.</summary>
        internal static void Legend(VisualElement host, InputActionAsset controls, params (string action, string label)[] items)
        {
            host.Clear();
            if (controls == null) return;
            var keys = new (Label key, string mouse, string pad)[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                var action = controls.FindAction(items[i].action);
                keys[i] = (new Label { pickingMode = PickingMode.Ignore }, Of(action, false), Of(action, true));
                var label = new Label(items[i].label) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("wolf-keys__label");
                host.Add(keys[i].key);
                host.Add(label);
            }
            void Refresh()
            {
                bool pad = UsingPad;
                foreach (var k in keys) Put(k.key, pad ? k.pad : k.mouse, pad);
            }
            Refresh();
            host.schedule.Execute(Refresh).Every(300);
        }
    }
}
