using UnityEngine;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Stealth;
using Wolf.World;

namespace Wolf.UI
{
    /// <summary>How-to cards: each shows once for a player, the first time its moment comes (Settings, Tutorials).</summary>
    public sealed partial class HudScreen
    {
        const float LessonSeconds = 9f, LessonGap = 4f;
        static readonly (string id, string title, string text)[] Lessons =
        {
            ("tut_fight", "Fighting", "{Attack} to strike. {Block} to guard. {LockOn} keeps your eyes on one foe."),
            ("tut_parry", "Parrying", "Raise {Block} just before the blow lands, then {Attack} while he is open."),
            ("tut_dodge", "Dodging", "A shield won’t stop every blow. When the warning says so, {Dodge} aside."),
            ("tut_winded", "Out of breath", "Stand off until your breath comes back. Winded, you can’t guard or dodge."),
            ("tut_hide", "Staying hidden", "{Crouch} to crouch. The eye opens as the watch grows suspicious."),
            ("tut_map", "The map", "{Map} opens the map. Follow a task, or set a waypoint of your own."),
            ("tut_journal", "The journal", "{Journal} opens your journal: tasks, companions and travel."),
        };

        VisualElement _lesson;
        Label _lessonTitle, _lessonText;
        float _lessonLeft;
        int _lessonShown = -1;

        void SetupLessons()
        {
            _lesson = _root.Q("lesson"); _lessonTitle = _root.Q<Label>("lesson-title"); _lessonText = _root.Q<Label>("lesson-text");
            _lessonLeft = 0;
            _lessonShown = -1;
        }

        /// <summary>The first lesson whose moment this is and that the player hasn't had; -1 for none.</summary>
        int Due(SettingsService settings, GameModeService modes, StealthDirector watch)
        {
            for (int i = 0; i < Lessons.Length; i++)
            {
                if (settings.Profile.TutorialSeen(Lessons[i].id)) continue;
                bool now = i switch
                {
                    0 => modes.Current == GameMode.Combat,
                    1 => _cued == "Block" && !opts.HoldToParry && !opts.SimpleCombat,
                    2 => _cued == "Dodge",
                    3 => modes.Current == GameMode.Combat && _fighter && _fighter.Stamina.Winded,
                    4 => watch && watch.ShowsMeter,
                    5 => Director.Current && Director.Current.Play is WinterRoads,
                    _ => Director.Current && Wolf.Session.SessionFlow.IsHub(Director.Current.BeatId),
                };
                if (now) return i;
            }
            return -1;
        }

        void Teach(SettingsService settings, GameModeService modes, StealthDirector watch)
        {
            if (guideLive) _lessonLeft -= Time.unscaledDeltaTime;
            if (guideLive && opts.Tutorials && _lessonLeft < -LessonGap && settings.Profile.TutorialsSeen.Count < Lessons.Length)
            {
                int due = Due(settings, modes, watch);
                if (due >= 0)
                {
                    settings.Profile.MarkTutorialSeen(Lessons[due].id);
                    settings.SaveSoon();
                    _lessonShown = due;
                    _lessonLeft = LessonSeconds;
                    Set(_lessonTitle, Lessons[due].title);
                    Glyphs.Write(_lessonText, Lessons[due].text, Actions, Glyphs.UsingPad);
                }
            }
            bool up = guideLive && opts.Tutorials && _lessonLeft > 0;
            Show(_lesson, up);
            if (up) _lesson.EnableInClassList("hud-lesson--away", !MenuKit.ReducedMotion && (_lessonLeft < .3f || _lessonLeft > LessonSeconds - .05f));
        }
    }
}
