using System;
using UnityEngine.UIElements;
using Wolf.Core;

namespace Wolf.UI
{
    /// <summary>
    /// What every menu screen does the same way. Moving focus and Submit are UI Toolkit's own navigation events (fed
    /// by the keyboard and the gamepad); a screen reads only the Menu map's Cancel and Pause itself.
    /// </summary>
    public static class MenuKit
    {
        public static void Sound(UiSound s)
        {
            if (Services.TryGet(out UiSounds sounds)) sounds.Play(s);
        }

        /// <summary>A press (click or Submit) plays <paramref name="sound"/> (null: the press makes its own) then runs
        /// <paramref name="press"/>; a pointer over it plays Hover.</summary>
        public static void Wire(Button b, Action press, UiSound? sound = UiSound.Select)
        {
            b.clicked += () => { if (sound.HasValue) Sound(sound.Value); press(); };
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledInHierarchy) Sound(UiSound.Hover); });
        }

        /// <summary>Plays Move whenever a navigation move reaches <paramref name="root"/> (only player moves, never a focus set in code).</summary>
        public static void MoveSounds(VisualElement root) => root.RegisterCallback<NavigationMoveEvent>(_ => Sound(UiSound.Move));

        /// <summary>Focuses next frame: an element just shown has no layout yet and can't take focus.</summary>
        public static void FocusSoon(VisualElement e) => e?.schedule.Execute(() => e.Focus());

        public static void Show(VisualElement e, bool on) => e.EnableInClassList("wolf-hidden", !on);
    }
}
