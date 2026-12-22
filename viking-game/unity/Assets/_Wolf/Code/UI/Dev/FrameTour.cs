#if WOLF_DEV
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wolf.UI
{
    /// <summary>
    /// Dev builds only: `-wolfframes DIR [-only part,part]` loads each level, turns its camera through four headings with
    /// the frame cap off, and logs "[Frames] scene heading median p95 ms", with grass and without. A picture of each.
    /// </summary>
    public sealed class FrameTour : MonoBehaviour
    {
        string _dir;
        string[] _only;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arm()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-wolfframes"), o = System.Array.IndexOf(args, "-only");
            if (i < 0 || i + 1 >= args.Length) return;
            var tour = new GameObject("FrameTour").AddComponent<FrameTour>();
            DontDestroyOnLoad(tour.gameObject);
            tour._dir = args[i + 1];
            tour._only = o > 0 ? args[o + 1].Split(',') : new string[0];
        }

        void Update() => AudioListener.volume = 0f;

        IEnumerator Start()
        {
            Directory.CreateDirectory(_dir);
            ShotTour.Windowed();
            yield return new WaitForSecondsRealtime(3);
            for (int n = 0; n < SceneManager.sceneCountInBuildSettings; n++)
            {
                string scene = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(n));
                if (!(scene.StartsWith("L_") || scene == Session.SessionFlow.TitleScene) || _only.Length > 0 && !_only.Any(scene.Contains)) continue;
                float began = Time.realtimeSinceStartup;
                yield return SceneManager.LoadSceneAsync(n);
                float load = Time.realtimeSinceStartup - began;
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                yield return new WaitForSecondsRealtime(3);
                var eye = Camera.main;
                if (!eye) { Debug.Log($"[Frames] {scene}: no camera"); continue; }
                bool title = scene == Session.SessionFlow.TitleScene;
                var lens = eye;
                if (!title)
                {
                    lens = Instantiate(eye.gameObject).GetComponent<Camera>();
                    foreach (var part in lens.GetComponents<MonoBehaviour>())
                        if (part.GetType().Name is "CinemachineBrain" or "PlayerCamera") part.enabled = false;
                    eye.enabled = false;
                }
                float grass = World.Meadow.Density;
                for (int turn = 0; turn < (title ? 1 : 4); turn++)
                {
                    if (!title) lens.transform.rotation = Quaternion.Euler(6, eye.transform.eulerAngles.y + turn * 90, 0);
                    string line = $"[Frames] {scene} {turn * 90}: ";
                    foreach (float density in title ? new[] { grass } : new[] { grass, 0 })
                    {
                        World.Meadow.Density = density;
                        for (int i = 0; i < 20; i++) yield return null;
                        var took = new List<float>();
                        for (float s = Time.realtimeSinceStartup; Time.realtimeSinceStartup - s < 1.2f;) { yield return null; took.Add(Time.unscaledDeltaTime * 1000); }
                        took.Sort();
                        line += $"{(density > 0 || title ? "" : " | no grass ")}{took[took.Count / 2]:0.0} ms, p95 {took[took.Count * 95 / 100]:0.0}";
                        if (density <= 0) continue;
                        yield return new WaitForEndOfFrame();
                        var picture = ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(_dir, $"{scene}_{turn}.png"), picture.EncodeToPNG());
                        Destroy(picture);
                    }
                    Debug.Log(line + (turn == 0 ? $" (loaded in {load:0.0} s, {Screen.width}x{Screen.height})" : ""));
                }
                World.Meadow.Density = grass;
            }
            Debug.Log("[Frames] done");
            Application.Quit(0);
        }
    }
}
#endif
