using System.Text.RegularExpressions;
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
            if (more > 0) all = all.Substring(0, more);
            return all.StartsWith("Up Arrow/", System.StringComparison.Ordinal) ? "Arrows" : all == "W/A/S/D" ? "WASD" : all;
        }

        // "{Block}" in a line stands for the key bound to that action; scenes saved with the bare word "Interact" mean the same.
        static readonly Regex Named = new Regex(@"\{(\w+)\}|\bInteract\b", RegexOptions.Compiled);

        static string Key(Match m, InputActionAsset controls, bool pad)
        {
            string name = m.Groups[1].Success ? m.Groups[1].Value : m.Value;
            string key = controls ? Of(controls.FindAction(name), pad) : "";
            return key.Length > 0 ? key : name;
        }

        /// <summary>A line of play with its keys named for the device in use: "Hold {Block}" reads "Hold RMB".</summary>
        public static string Plain(string text, InputActionAsset controls, bool pad)
            => string.IsNullOrEmpty(text) || !Named.IsMatch(text) ? text ?? "" : Named.Replace(text, m => Key(m, controls, pad));

        /// <summary>
        /// Puts a line of play on a label. With keys in it the label keeps the plain words but stands aside for a row
        /// beside it (<see cref="Line"/>) of words and drawn keys, wrapped as the text would be.
        /// </summary>
        public static void Write(Label label, string text, InputActionAsset controls, bool pad)
        {
            string plain = Plain(text, controls, pad);
            if (label.text != plain) label.text = plain;
            var line = Line(label);
            bool keys = !string.IsNullOrEmpty(text) && Named.IsMatch(text);
            label.style.display = keys ? DisplayStyle.None : StyleKeyword.Null;
            if (line != null) line.style.display = keys ? StyleKeyword.Null : DisplayStyle.None;
            if (!keys) return;
            if (line == null)
            {
                line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList("wolf-line");
                label.userData = line;
                label.parent.Insert(label.parent.IndexOf(label) + 1, line);
            }
            int row = 0;
            foreach (var said in text.Split('\n'))
            {
                if (row == line.childCount)
                {
                    var made = new VisualElement { pickingMode = PickingMode.Ignore };
                    made.AddToClassList("wolf-line__row");
                    line.Add(made);
                }
                var cells = line[row++];
                int used = 0, from = 0;
                for (var m = Named.Match(said); m.Success; m = m.NextMatch())
                {
                    Words(cells, ref used, said.Substring(from, m.Index - from), label);
                    var cell = Cell(cells, ref used, label, true);
                    Put(cell, Key(m, controls, pad), pad);
                    from = m.Index + m.Length;
                    cell.style.marginRight = Gap(said, from, label);
                }
                Words(cells, ref used, said.Substring(from), label);
                while (cells.childCount > used) cells.RemoveAt(used);
            }
            while (line.childCount > row) line.RemoveAt(row);
        }

        /// <summary>The row that stands in for a label with keys in its text; null when it has never had any.</summary>
        public static VisualElement Line(Label label) => label.userData as VisualElement;

        static float Gap(string text, int at, Label like)
        {
            int n = 0;
            while (at + n < text.Length && text[at + n] == ' ') n++;
            float size = like.resolvedStyle.fontSize;
            return n * (size > 13f ? size * .27f : 7f); // a space of the body face; not yet laid out, at the HUD's size
        }

        static void Words(VisualElement cells, ref int used, string text, Label like)
        {
            for (int i = 0; i < text.Length;)
            {
                if (text[i] == ' ') { i++; continue; }
                int end = text.IndexOf(' ', i);
                if (end < 0) end = text.Length;
                var cell = Cell(cells, ref used, like, false);
                string word = text.Substring(i, end - i);
                if (cell.text != word) cell.text = word;
                cell.style.marginRight = Gap(text, end, like);
                i = end;
            }
        }

        /// <summary>The next label of a row, dressed as a key cap or like the label it stands in for.</summary>
        static Label Cell(VisualElement cells, ref int used, Label like, bool key)
        {
            if (used == cells.childCount) cells.Add(new Label { pickingMode = PickingMode.Ignore });
            var cell = (Label)cells[used++];
            if (cell.ClassListContains("wolf-key") != key || cell.name != (key ? "key" : "word"))
            {
                cell.name = key ? "key" : "word";
                foreach (var style in like.GetClasses())
                    if (style != "wolf-hidden" && !style.StartsWith("unity-", System.StringComparison.Ordinal)) cell.EnableInClassList(style, !key);
                if (!key)
                {
                    if (cell.userData is string art) cell.RemoveFromClassList(art);
                    cell.RemoveFromClassList("wolf-key");
                    cell.userData = null;
                }
            }
            return cell;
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
                host.Add(keys[i].key);
                if (items[i].label.Length == 0) { keys[i].key.style.marginRight = 8; continue; } // it shares the next key's words
                var label = new Label(items[i].label) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("wolf-keys__label");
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
