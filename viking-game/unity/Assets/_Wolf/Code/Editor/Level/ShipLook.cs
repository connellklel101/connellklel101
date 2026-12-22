using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>Stills of every ship in every level, to judge a refit without playing to each one: Logs/ShipLook.</summary>
    static class ShipLook
    {
        [MenuItem("Wolf/Art/Picture every ship")]
        public static void Batch()
        {
            Directory.CreateDirectory("Logs/ShipLook");
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(p => !p.Contains("/Frontend/")))
            {
                if (!File.ReadAllText(path).Contains("m_Name: Clinker")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                int n = 0;
                foreach (var hull in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true)).Where(f => f.name == "Clinker").Select(f => f.transform.parent).ToArray())
                {
                    for (var t = hull; t; t = t.parent) t.gameObject.SetActive(true);
                    var lens = new GameObject("Look", typeof(Camera)).GetComponent<Camera>();
                    lens.fieldOfView = 42;
                    lens.farClipPlane = 400;
                    for (int side = 0; side < 2; side++)
                    {
                        lens.transform.position = hull.TransformPoint(side == 0 ? new Vector3(8.5f, 3.4f, 11f) : new Vector3(-9f, 4f, -10f));
                        lens.transform.LookAt(hull.TransformPoint(0, 1.6f, side == 0 ? 1f : -1f));
                        var rt = new RenderTexture(1280, 720, 24);
                        lens.targetTexture = rt;
                        lens.Render();
                        RenderTexture.active = rt;
                        var shot = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                        shot.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                        File.WriteAllBytes($"Logs/ShipLook/{scene.name}_{n}_{side}.png", shot.EncodeToPNG());
                        RenderTexture.active = null;
                    }
                    Object.DestroyImmediate(lens.gameObject);
                    n++;
                }
            }
        }
    }
}
