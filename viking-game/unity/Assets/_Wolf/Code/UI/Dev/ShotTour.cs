#if WOLF_DEV
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Wolf.Core;

namespace Wolf.UI
{
    /// <summary>
    /// Dev builds only (WOLF_DEV): `-wolfshots DIR` walks the title screen, every settings tab, the story scene and the
    /// pause menu, writes a PNG of each to DIR, logs "[Shots] ..." and quits. Sound is muted for the run.
    /// </summary>
    public sealed class ShotTour : MonoBehaviour
    {
        string _dir;
        int _n;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arm()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-wolfshots");
            if (i < 0 || i + 1 >= args.Length) return;
            var go = new GameObject("ShotTour");
            DontDestroyOnLoad(go);
            go.AddComponent<ShotTour>()._dir = args[i + 1];
        }

        void Update() => AudioListener.volume = 0f;

        IEnumerator Start()
        {
            Directory.CreateDirectory(_dir);
            Windowed();
            Debug.Log("[Shots] tour starts in " + SceneManager.GetActiveScene().name);
            yield return Wait(4f);
            yield return Shot("title");

            foreach (var (open, back, name) in new[] { ("new-game", "new-back", "new_game"), ("load", "load-back", "load"), ("credits", "credits-back", "credits") })
            {
                Press(Find(open)); yield return Wait(1f);
                yield return Shot(name);
                Press(Find(back)); yield return Wait(0.6f);
            }

            yield return SettingsTour("title_settings");

            Debug.Log("[Shots] new game");
            Press(Find("new-game")); yield return Wait(0.6f);
            Press(Find("diff-warrior"));
            float until = Time.realtimeSinceStartup + 30f;
            while (SceneManager.GetActiveScene().name == Wolf.Session.SessionFlow.TitleScene && Time.realtimeSinceStartup < until) yield return null; // the first level, or S_story without it
            yield return Wait(4f);
            yield return Shot("story");
            yield return Wait(3f);
            yield return Shot("story_later");

            var pause = FindAnyObjectByType<PauseMenu>();
            if (pause != null)
            {
                pause.Open(); yield return Wait(1f);
                yield return Shot("pause");
                Press(Find("settings", pause.GetComponent<UIDocument>())); yield return Wait(1f);
                yield return Shot("pause_settings");
                PressText("Back"); yield return Wait(0.6f);
                yield return Shot("pause_after_settings");
                Press(Find("quit", pause.GetComponent<UIDocument>())); yield return Wait(0.8f);
                yield return Shot("pause_quit_confirm");
            }
            else Debug.LogWarning("[Shots] no pause menu in " + SceneManager.GetActiveScene().name);

            Debug.Log("[Shots] done: " + _n + " pictures");
            Application.Quit(0);
        }

        IEnumerator SettingsTour(string prefix)
        {
            if (!Services.TryGet(out ISettingsScreen screen)) { Debug.LogWarning("[Shots] no settings screen"); yield break; }
            Press(Find("settings")); // the title's own button, so the shots match play
            yield return Wait(1f);
            var doc = FindObjectsByType<UIDocument>(FindObjectsSortMode.None).FirstOrDefault(d => d.rootVisualElement?.Q("tabs") != null);
            var tabs = doc?.rootVisualElement.Q("tabs");
            int count = tabs?.childCount ?? 0;
            for (int t = 0; t < count; t++)
            {
                Click(tabs[t]); yield return Wait(0.6f);
                string tab = ((Label)tabs[t]).text.ToLowerInvariant();
                yield return Shot(prefix + "_" + t + "_" + tab);
                var body = doc.rootVisualElement.Q<ScrollView>("body");
                if (body != null && body.contentContainer.layout.height > body.contentViewport.layout.height + 4f)
                {
                    body.scrollOffset = new Vector2(0f, 100000f); yield return Wait(0.4f);
                    yield return Shot(prefix + "_" + t + "_" + tab + "_end");
                }
            }
            PressText("Back"); yield return Wait(0.8f);
            Debug.Log("[Shots] settings open after Back: " + ((screen as SettingsScreen)?.IsOpen ?? false));
        }

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            var path = Path.Combine(_dir, (++_n).ToString("00") + "_" + name + ".png");
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Destroy(tex);
            Debug.Log("[Shots] " + path + " (" + Screen.width + "x" + Screen.height + ", focus " + Focused() + ")");
        }

        /// <summary>`-shotsize WxH`: a window of that size (else 1920x1080), set through the settings so the applier keeps it.
        /// Run with WOLF_DATA pointing at a scratch folder: this writes profile.json.</summary>
        internal static void Windowed()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-shotsize");
            int w = 1920, h = 1080;
            if (i >= 0 && i + 1 < args.Length)
            {
                var p = args[i + 1].Split('x');
                if (p.Length == 2) { int.TryParse(p[0], out w); int.TryParse(p[1], out h); }
            }
            if (!Services.TryGet(out SettingsService settings)) { Screen.SetResolution(w, h, FullScreenMode.Windowed); return; }
            var next = settings.Current.Clone();
            next.Graphics.Display = Wolf.Settings.DisplayMode.Windowed;
            next.Graphics.Width = w; next.Graphics.Height = h;
            settings.Apply(next);
        }

        static WaitForSecondsRealtime Wait(float s) => new WaitForSecondsRealtime(s);

        static VisualElement Find(string name, UIDocument only = null)
        {
            foreach (var d in only != null ? new[] { only } : FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var e = d.rootVisualElement?.Q(name);
                if (e != null && e.resolvedStyle.display != DisplayStyle.None) return e;
            }
            Debug.LogWarning("[Shots] no element '" + name + "'");
            return null;
        }

        static void PressText(string text)
        {
            foreach (var d in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var e = d.rootVisualElement?.Query<Label>().Where(l => l.text == text && l.ClassListContains("wolf-button")).First();
                if (e != null && e.enabledInHierarchy) { Click(e); return; }
            }
            Debug.LogWarning("[Shots] no button '" + text + "'");
        }

        static void Press(VisualElement e)
        {
            if (e == null) return;
            if (e is Button)
            {
                using var ev = NavigationSubmitEvent.GetPooled();
                ev.target = e;
                e.SendEvent(ev);
            }
            else Click(e);
        }

        static void Click(VisualElement e)
        {
            using var ev = ClickEvent.GetPooled();
            ev.target = e;
            e.SendEvent(ev);
        }

        static string Focused()
        {
            foreach (var d in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                var f = d.rootVisualElement?.panel?.focusController?.focusedElement as VisualElement;
                if (f != null) return f.name + (f is Button b ? "('" + b.text + "')" : "");
            }
            return "none";
        }
    }
}
#endif
