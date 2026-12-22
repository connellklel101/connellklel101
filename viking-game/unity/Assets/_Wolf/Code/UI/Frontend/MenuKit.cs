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
        /// <paramref name="press"/>; a pointer over it takes the focus, so
        /// only ever one thing is lit, and plays Hover.</summary>
        public static void Wire(Button b, Action press, UiSound? sound = UiSound.Select)
        {
            b.clicked += () => { if (sound.HasValue) Sound(sound.Value); press(); };
            b.RegisterCallback<PointerEnterEvent>(_ => 
            {
                if (!b.enabledInHierarchy || b.focusController?.focusedElement == b) return;
                b.Focus();
                Sound(UiSound.Hover);
            });
        }

        /// <summary>Plays Move whenever a navigation move reaches <paramref name="root"/> (only player moves, never a focus set in code).</summary>
        public static void MoveSounds(VisualElement root) => root.RegisterCallback<NavigationMoveEvent>(_ => Sound(UiSound.Move));

        /// <summary>Focuses next frame: an element just shown has no layout yet and can't take focus.</summary>
        public static void FocusSoon(VisualElement e)
        {
            if (e == null) return;
            // Retried for up to a second: on a scene's first frames the panel isn't ready and Focus() does nothing.
            int tries = 0;
            e.schedule.Execute(() => { tries++; e.Focus(); })
                .Every(50).Until(() => tries >= 20 || (tries > 0 && e.focusController?.focusedElement == e));
        }

        internal static bool ReducedMotion => Services.TryGet(out SettingsService s) && s.Current.Accessibility.ReduceMenuMotion;

        // Schedule against panel time so opening a paused menu never depends on the simulation clock.
        internal static void Enter(VisualElement panel, VisualElement rows = null)
        {
            bool still = ReducedMotion;
            panel.EnableInClassList("wolf-still", still);
            void Reveal(VisualElement item, int delay)
            {
                item.EnableInClassList("wolf-enter", !still);
                if (!still) item.schedule.Execute(() => item.RemoveFromClassList("wolf-enter")).StartingIn(delay);
            }
            Reveal(panel, 36);
            if (rows == null) return;
            int ms = 52;
            foreach (var row in rows.Children())
            {
                if (row.ClassListContains("wolf-hidden")) continue;
                Reveal(row, ms);
                ms += 26;
            }
        }

        /// <summary>Accessibility's wider letters and words, on a screen's root.</summary>
        internal static void Spacing(VisualElement root)
            => root.EnableInClassList("wolf-spaced", Services.TryGet(out SettingsService s) && s.Current.Accessibility.DyslexiaFont);

        public static void Show(VisualElement e, bool on) => e.EnableInClassList("wolf-hidden", !on);
    }
}
