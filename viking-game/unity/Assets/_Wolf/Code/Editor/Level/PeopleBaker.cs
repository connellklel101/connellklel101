using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Puts every person in the built levels on Wolf/Person, and works out where each one's texture is skin: triangles
    /// that move with the head, the neck or a hand, and whose colour is skin and not hair, hem or strap.
    /// </summary>
    public static class PeopleBaker
    {
        const string Folder = "Assets/_Wolf/Art/People/";
        const int Size = 512;
        static readonly Regex Bare = new("head|neck|jaw|face|hand|thumb|index|middle|ring|pinky|little|finger", RegexOptions.IgnoreCase);

        [MenuItem("Wolf/Art/Give everyone skin")]
        public static void Batch()
        {
            Directory.CreateDirectory(Folder);
            var wearing = new Dictionary<Material, SkinnedMeshRenderer>();
            var masks = new Dictionary<Texture, Texture2D>();
            foreach (string path in EditorBuildSettings.scenes.Select(s => s.path).Where(File.Exists))
            {
                EditorSceneManager.OpenScene(path);
                foreach (var skin in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include))
                {
                    if (!skin.sharedMesh || !skin.bones.Any(b => b && Regex.IsMatch(b.name, "hand", RegexOptions.IgnoreCase))) continue;
                    foreach (var m in skin.sharedMaterials)
                    {
                        if (!m || !AssetDatabase.Contains(m) || m.shader.name is not ("Universal Render Pipeline/Lit" or "Wolf/Person")) continue;
                        if (!wearing.TryAdd(m, skin)) continue;
                        var map = m.GetTexture("_BaseMap");
                        if (!map) continue;
                        if (!masks.TryGetValue(map, out var mask)) masks[map] = mask = Mask(skin, map);
                        m.shader = Shader.Find("Wolf/Person");
                        m.SetTexture("_SkinMask", mask);
                        EditorUtility.SetDirty(m);
                    }
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[People] {wearing.Count} materials, {masks.Count} masks, {masks.Values.Count(x => !x)} with no skin found");
        }

        /// <summary>Every head of hair and beard on Wolf/Hair. Safe to run again.</summary>
        public static void Hair()
        {
            int n = 0;
            foreach (string path in AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Wolf/Art" }).Select(AssetDatabase.GUIDToAssetPath))
            {
                if (!Regex.IsMatch(Path.GetFileNameWithoutExtension(path), "^(hair|beards)|(Locks|Beard|Hair)$|^Hair$")) continue;
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m.shader.name is not ("Universal Render Pipeline/Lit" or "Wolf/Hair")) continue;
                m.shader = Shader.Find("Wolf/Hair");
                EditorUtility.SetDirty(m);
                n++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[People] {n} heads of hair");
        }

        static Texture2D Mask(SkinnedMeshRenderer skin, Texture map)
        {
            var albedo = new Texture2D(2, 2);
            albedo.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(map)));
            var mesh = skin.sharedMesh;
            var uv = mesh.uv;
            var weights = mesh.boneWeights;
            var bare = skin.bones.Select(b => b && Bare.IsMatch(b.name)).ToArray();
            float Own(BoneWeight w) => (bare[w.boneIndex0] ? w.weight0 : 0) + (bare[w.boneIndex1] ? w.weight1 : 0) + (bare[w.boneIndex2] ? w.weight2 : 0) + (bare[w.boneIndex3] ? w.weight3 : 0);
            var cover = new bool[Size * Size];
            var tris = mesh.triangles;
            for (int t = 0; t < tris.Length; t += 3)
            {
                if (Own(weights[tris[t]]) + Own(weights[tris[t + 1]]) + Own(weights[tris[t + 2]]) < 1.5f) continue;
                Vector2 a = uv[tris[t]] * Size, b = uv[tris[t + 1]] * Size, c = uv[tris[t + 2]] * Size;
                float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                if (Mathf.Abs(area) < 1e-6f) continue;
                for (int y = Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y)); y <= Mathf.Max(a.y, b.y, c.y); y++)
                    for (int x = Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x)); x <= Mathf.Max(a.x, b.x, c.x); x++)
                    {
                        float px = x + .5f, py = y + .5f, u = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area, v = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area;
                        if (u < -.6f / Size || v < -.6f / Size || u + v > 1 + .6f / Size) continue;
                        cover[(x % Size + Size) % Size + (y % Size + Size) % Size * Size] = true;
                    }
            }
            // Measured over the whole cast: skin holds .42 to .53 of its light in red and is bright; hair is darker, fur,
            // leather and iron are greyer, dyed wool is redder.
            var pixels = new Color[cover.Length];
            bool any = false;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!cover[i]) continue;
                var c = albedo.GetPixelBilinear((i % Size + .5f) / Size, (i / Size + .5f) / Size);
                float sum = c.r + c.g + c.b, red = c.r / Mathf.Max(sum, .01f);
                float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.40f, .43f, red)) * Mathf.SmoothStep(1, 0, Mathf.InverseLerp(.53f, .58f, red)) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1.05f, sum));
                any |= k > .5f;
                pixels[i] = new Color(k, k, k);
            }
            Object.DestroyImmediate(albedo);
            if (!any) return null;
            // Stubble, brows and freckles are skin too: spread it a little so that they do not turn grey beside it.
            for (int pass = 0; pass < 3; pass++)
            {
                var was = (Color[])pixels.Clone();
                for (int y = 1; y < Size - 1; y++)
                    for (int x = 1; x < Size - 1; x++)
                    {
                        float sum = 0;
                        for (int v = -1; v < 2; v++) for (int u = -1; u < 2; u++) sum += was[x + u + (y + v) * Size].r;
                        float k = Mathf.Clamp01(sum / 9 * 1.12f);
                        pixels[x + y * Size] = new Color(k, k, k);
                    }
            }
            var image = new Texture2D(Size, Size, TextureFormat.RGB24, false);
            image.SetPixels(pixels);
            string file = Folder + map.name + "_skin.png";
            File.WriteAllBytes(file, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(file);
            var import = (TextureImporter)AssetImporter.GetAtPath(file);
            if (import.sRGBTexture)
            {
                import.sRGBTexture = false;
                import.textureType = TextureImporterType.SingleChannel;
                var s = new TextureImporterSettings();
                import.ReadTextureSettings(s);
                s.singleChannelComponent = TextureImporterSingleChannelComponent.Red;
                import.SetTextureSettings(s);
                import.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        }
    }
}
