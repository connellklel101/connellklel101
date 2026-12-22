using System;
using UnityEngine.UIElements;

namespace Wolf.UI
{
    /// <summary>One navigable line of the settings screen or its dialog: left/right is <see cref="Step"/>, Submit or a
    /// click is <see cref="Press"/>, and <see cref="Refresh"/> redraws it from the draft settings.</summary>
    sealed class SettingRow
    {
        public readonly VisualElement Root;
        public string Name = "", Hint;
        public Action<int> Step;
        public Action Press;
        public Action Refresh;
        public bool Warn; // the hint is a warning (a binding clash)

        public SettingRow(VisualElement root, string hint)
        {
            Root = root;
            Hint = hint;
        }
    }
}
