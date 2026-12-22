using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Wolf.Core;
using Wolf.Player;
using Wolf.Session;
using Wolf.Story.Unity;
using Wolf.World;
using Object = UnityEngine.Object;

namespace Wolf.Tests
{
    /// <summary>
    /// The court's cutscenes at the speed they play in the game: a row for each shot, six moments across it.
    /// Set WOLF_FILM_REEL to a folder; WOLF_FILM_ONLY picks scenes ("cs_ch07_lookback,cs_ch10_gates:4").
    /// WOLF_FILM_BODY names a person to follow from the side in a second row.
    /// </summary>
    public sealed class FilmReelTests
    {
        const int Cells = 6, W = 480, H = 270;
        SaveService _was;
        string _root;

        [UnityTest, Timeout(1800000)]
        public IEnumerator Film()
        {
            string folder = Environment.GetEnvironmentVariable("WOLF_FILM_REEL");
            if (string.IsNullOrEmpty(folder)) Assert.Ignore("Set WOLF_FILM_REEL to a folder.");
            Directory.CreateDirectory(folder);
            Time.captureDeltaTime = 1f / 40;
            Services.TryGet(out _was);
            _root = Path.Combine(Path.GetTempPath(), "wolf-film-" + Guid.NewGuid().ToString("N"));
            Services.Register(new SaveService(_root));
            Services.Get<StoryService>().Replace(new Wolf.Story.StoryState());
            SessionFlow.Travel(SessionFlow.CourtLevel, "dlg_ch06_roam");
            DialogueRunner Runner() => Object.FindAnyObjectByType<DialogueRunner>();
            yield return PlayWait.Until(() => SceneManager.GetActiveScene().name == SessionFlow.CourtLevel && Runner(), 900);
            var runner = Runner();
            runner.AutoAdvance = true;
            runner.MinLineSeconds = .01f;
            runner.ReadingWpm = 1e6f;
            yield return PlayWait.Until(() => runner.WaitingBeat == "ch06_roam", 900);
            if (Environment.GetEnvironmentVariable("WOLF_FILM_WALK") is { Length: > 0 } walkers) yield return Walks(folder, walkers.Split(','));
            if (Environment.GetEnvironmentVariable("WOLF_FILM_TALK") is { Length: > 0 } talkers) yield return Talk(folder, talkers.Split(','));

            var only = (Environment.GetEnvironmentVariable("WOLF_FILM_ONLY") ?? "cs_ch07_lookback").Split(',');
            string follow = Environment.GetEnvironmentVariable("WOLF_FILM_BODY");
            var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 };
            var side = new GameObject("Side view").AddComponent<Camera>();
            side.enabled = false;
            side.targetTexture = rt;
            side.fieldOfView = 40;
            foreach (string wanted in only)
            {
                var part = wanted.Split(':');
                var def = runner.Cutscenes.FirstOrDefault(d => d.Id == part[0]);
                if (!def) { Debug.Log("[Film] no " + part[0]); continue; }
                int single = part.Length > 1 ? int.Parse(part[1]) : -1;
                int first = Mathf.Max(0, single), shots = single < 0 ? def.Shots.Count : 1;
                var actor = follow == null ? null : Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include)
                    .FirstOrDefault(p => p.transform.parent && p.transform.parent.name == follow);
                int rows = actor ? 2 : 1;
                var sheet = new Texture2D(W * Cells, H * shots * rows, TextureFormat.RGB24, false);
                Services.Events.Raise(new SequenceStarted(def.Sequence));
                yield return PlayWait.Frames(30);
                var film = runner.Timeline;
                film.SkipHeld = () => false;
                film.Play(def, null, false, () => { });
                while (film.Playing && film.ShotIndex < first) film.Advance(.2f);
                var hook = runner.gameObject.AddComponent<AfterPose>();
                int cell = 0;
                void Shoot(Camera c, int row)
                {
                    var target = c.targetTexture;
                    c.targetTexture = rt;
                    c.Render();
                    var old = RenderTexture.active;
                    RenderTexture.active = rt;
                    int x = cell % Cells, y = sheet.height - H * (row + 1);
                    sheet.ReadPixels(new Rect(0, 0, W, H), x * W, y, false);
                    RenderTexture.active = old;
                    c.targetTexture = target;
                }
                hook.Late = () =>
                {
                    if (!film.Playing || cell >= Cells * shots) return;
                    int shot = film.ShotIndex - first, want = cell / Cells;
                    if (shot > want) { cell = shot * Cells; return; }
                    if (film.ShotElapsed / film.ShotDuration < (cell % Cells + .5f) / Cells) return;
                    if (cell / Cells >= shots) return;
                    Shoot(Camera.main, cell / Cells * rows);
                    if (actor)
                    {
                        var at = actor.transform.position + Vector3.up * .95f;
                        var from = Quaternion.Euler(6, actor.transform.eulerAngles.y + 100, 0) * Vector3.back;
                        side.transform.SetPositionAndRotation(at + from * 3.4f, Quaternion.LookRotation(-from));
                        Shoot(side, cell / Cells * rows + 1);
                    }
                    cell++;
                };
                while (film.Playing && cell < Cells * shots) yield return null;
                hook.Late = null;
                Object.Destroy(hook);
                if (film.Playing) film.Advance(9999);
                while (film.Playing) film.Advance(9999);
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(folder, wanted.Replace(':', '-') + ".jpg"), sheet.EncodeToJPG(86));
                if (part[0].Contains("birthday"))
                    foreach (var p in Object.FindObjectsByType<UlfrPose>())
                        if (p.transform.position.x > 8 && p.transform.position.x < 32 && p.transform.position.z < -30 && p.transform.position.z > -62)
                            Debug.Log($"[Film] by the river: {p.transform.parent.name} at {p.transform.position}");
                Object.Destroy(sheet);
            }
            Object.Destroy(side.gameObject);
            Object.Destroy(rt);
        }

        /// <summary>One person at a time in the open: stand, set off, walk, hurry, stop, turn and go back, from the side and the front.</summary>
        static IEnumerator Walks(string folder, string[] names)
        {
            const int count = 12, w = 220, h = 330;
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            var view = new GameObject("Walk view").AddComponent<Camera>();
            view.enabled = false;
            view.targetTexture = rt;
            view.fieldOfView = 30;
            var main = Camera.main;
            foreach (string name in names)
            {
                var actor = Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include).FirstOrDefault(p => p.transform.parent && (p.transform.parent.name == name || p.Groom && p.Groom.name == name + "Hair"));
                if (!actor) { Debug.Log("[Film] nobody called " + name); continue; }
                var who = Object.Instantiate(actor.transform.parent.gameObject).transform;
                who.gameObject.SetActive(true);
                Vector3 at = new Vector3(0, .03f, -112);
                float yaw = 0, time = 0, pace = 0;
                who.SetPositionAndRotation(at, Quaternion.identity);
                var sheet = new Texture2D(w * count, h * 3, TextureFormat.RGB24, false);
                int cell = 0;
                var hook = who.gameObject.AddComponent<AfterPose>();
                hook.Late = () =>
                {
                    if (cell >= count || time < .5f + cell * .37f) return;
                    for (int row = 0; row < 3; row++)
                    {
                        // From the side, from ahead, and the back and hair from close behind.
                        var focus = who.position + Vector3.up * (row == 2 ? 1.4f : .92f);
                        var from = Quaternion.Euler(4, yaw + (row == 0 ? 90 : row == 1 ? 155 : 40), 0) * Vector3.back;
                        view.transform.SetPositionAndRotation(focus + from * (row == 2 ? 1.9f : 3.9f), Quaternion.LookRotation(-from));
                        view.Render();
                        var old = RenderTexture.active;
                        RenderTexture.active = rt;
                        sheet.ReadPixels(new Rect(0, 0, w, h), cell * w, (2 - row) * h, false);
                        RenderTexture.active = old;
                    }
                    cell++;
                };
                while (cell < count)
                {
                    yield return null;
                    time += Time.deltaTime;
                    float want = time < .8f ? 0 : time < 2.1f ? 1.35f : time < 3.2f ? 3 : time < 3.9f ? 0 : 1.35f;
                    pace = Mathf.MoveTowards(pace, want, Time.deltaTime * 6);
                    if (time > 3.6f) yaw = Mathf.MoveTowards(yaw, 170, Time.deltaTime * 320);
                    at += Quaternion.Euler(0, yaw, 0) * Vector3.forward * (pace * Time.deltaTime);
                    who.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
                    if (main) main.transform.SetPositionAndRotation(at + new Vector3(4, 2, -4), Quaternion.LookRotation(new Vector3(-4, -1, 4)));
                }
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(folder, "walk_" + name + ".jpg"), sheet.EncodeToJPG(88));
                Object.Destroy(who.gameObject);
                Object.Destroy(sheet);
            }
            Object.Destroy(view.gameObject);
            Object.Destroy(rt);
        }

        /// <summary>The first two named face each other, the third stands at a fire: what they do left to themselves for 18 s.</summary>
        static IEnumerator Talk(string folder, string[] names)
        {
            const int count = 9, w = 640, h = 440;
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            var view = new GameObject("Talk view").AddComponent<Camera>();
            view.enabled = false;
            view.targetTexture = rt;
            view.fieldOfView = 32;
            Vector3 at = new Vector3(0, .03f, -112);
            var fire = new GameObject("Fire").AddComponent<Light>();
            fire.transform.position = at + new Vector3(1.9f, .4f, 1.3f);
            fire.color = new Color(1, .6f, .3f);
            fire.intensity = 3;
            fire.gameObject.SetActive(false);
            fire.gameObject.AddComponent<Wolf.World.Firelight>().Fires = new[] { fire };
            fire.gameObject.SetActive(true);
            var made = new System.Collections.Generic.List<GameObject> { fire.gameObject, view.gameObject };
            for (int i = 0; i < names.Length; i++)
            {
                var actor = Object.FindObjectsByType<UlfrPose>(FindObjectsInactive.Include).First(p => p.transform.parent && p.transform.parent.name == names[i]);
                var who = Object.Instantiate(actor.transform.parent.gameObject);
                who.SetActive(true);
                who.transform.SetPositionAndRotation(at + new Vector3(i == 0 ? -1.3f : i == 1 ? 0 : 1.9f, 0, 0), Quaternion.Euler(0, i == 0 ? 90 : i == 1 ? -90 : 0, 0));
                made.Add(who);
            }
            var sheet = new Texture2D(w * 3, h * 3, TextureFormat.RGB24, false);
            float time = 0;
            int cell = 0;
            made[^1].AddComponent<AfterPose>().Late = () =>
            {
                if (cell >= count || time < 4 + cell * 1.7f) return;
                view.transform.SetPositionAndRotation(at + new Vector3(.4f, 1.5f, 5.6f), Quaternion.Euler(6, 180, 0));
                view.Render();
                var old = RenderTexture.active;
                RenderTexture.active = rt;
                sheet.ReadPixels(new Rect(0, 0, w, h), cell % 3 * w, (2 - cell / 3) * h, false);
                RenderTexture.active = old;
                cell++;
            };
            var main = Camera.main;
            while (cell < count)
            {
                if (main) main.transform.SetPositionAndRotation(at + new Vector3(1, 1.5f, 5), Quaternion.Euler(0, 180, 0));
                yield return null;
                time += Time.deltaTime;
            }
            sheet.Apply();
            File.WriteAllBytes(Path.Combine(folder, "talk.jpg"), sheet.EncodeToJPG(90));
            foreach (var thing in made) Object.Destroy(thing);
            Object.Destroy(sheet);
            Object.Destroy(rt);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.captureDeltaTime = 0;
            if (_was == null) yield break;
            var empty = SceneManager.CreateScene("Empty_" + Guid.NewGuid().ToString("N"));
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
                if (SceneManager.GetSceneAt(i) != empty) yield return SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(i));
            Services.Get<GameModeService>().Reset(GameMode.Explore);
            Services.Register(_was);
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }
    }
}
