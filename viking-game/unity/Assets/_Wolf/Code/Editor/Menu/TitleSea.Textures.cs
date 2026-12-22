using System;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    // Clouds, ripples, foam and spray for the title sea: worked out here, so they are ours and tile exactly.
    static partial class TitleSea
    {
        const int N = 1024;

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffffff) / 16777215f;
            }
        }

        static float Value(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            float f = x - i, g = y - j;
            f = f * f * f * (f * (f * 6 - 15) + 10);
            g = g * g * g * (g * (g * 6 - 15) + 10);
            int W(int k) => ((k % cells) + cells) % cells;
            return Mathf.Lerp(Mathf.Lerp(Hash(W(i), W(j), seed), Hash(W(i + 1), W(j), seed), f), Mathf.Lerp(Hash(W(i), W(j + 1), seed), Hash(W(i + 1), W(j + 1), seed), f), g);
        }

        static float Fbm(float u, float v, int cells, int octaves, int seed)
        {
            float sum = 0, gain = .5f, all = 0;
            for (int o = 0; o < octaves; o++) { sum += gain * Value(u, v, cells << o, seed + o * 17); all += gain; gain *= .53f; }
            return sum / all;
        }

        /// <summary>Distance to the border between the two nearest cells: the web that foam breaks into.</summary>
        static float Web(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            float a = 9, b = 9;
            int W(int k) => ((k % cells) + cells) % cells;
            for (int p = -1; p <= 1; p++)
            for (int q = -1; q <= 1; q++)
            {
                int c = i + p, d = j + q;
                float dx = c + Hash(W(c), W(d), seed) - x, dy = d + Hash(W(c), W(d), seed + 5) - y;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r < a) { b = a; a = r; } else if (r < b) b = r;
            }
            return b - a;
        }

        static Texture2D Paint(string name, int w, int h, bool normal, bool colour, bool repeat, Func<float, float, Color> at)
        {
            string path = Folder + name + ".png";
            if (!File.Exists(path))
            {
                var px = new Color[w * h];
                Parallel.For(0, h, y => { for (int x = 0; x < w; x++) px[y * w + x] = at((x + .5f) / w, (y + .5f) / h); });
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
                t.SetPixels(px);
                File.WriteAllBytes(path, t.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(path);
                var im = (TextureImporter)AssetImporter.GetAtPath(path);
                im.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                im.sRGBTexture = colour;
                im.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                im.anisoLevel = repeat ? 8 : 1;
                im.maxTextureSize = 2048;
                im.textureCompression = TextureImporterCompression.CompressedHQ;
                im.SaveAndReimport();
            }
            return Load<Texture2D>(path);
        }

        static Texture2D CloudMap() => Paint("SeaClouds", N, N, false, false, true, (u, v) =>
        {
            float wu = u + .05f * (Fbm(u, v, 4, 4, 91) - .5f), wv = v + .05f * (Fbm(u, v, 4, 4, 57) - .5f);
            float body = Fbm(wu, wv, 5, 7, 3);
            float puff = 1 - Mathf.Clamp01(Web(wu, wv, 14, 23) * .9f);
            return new Color(Mathf.Clamp01((body - .5f) * 1.9f + .5f + (puff - .5f) * .10f), Mathf.Clamp01((Fbm(u, v, 12, 6, 41) - .5f) * 1.7f + .5f), 0, 1);
        });

        static Texture2D FoamMap() => Paint("SeaFoam", N, N, false, false, true, (u, v) =>
        {
            float wu = u + .035f * (Fbm(u, v, 6, 4, 11) - .5f), wv = v + .035f * (Fbm(u, v, 6, 4, 29) - .5f);
            float big = 1 - Mathf.Clamp01(Web(wu, wv, 11, 7) * 2.3f), small = 1 - Mathf.Clamp01(Web(wu, wv, 31, 19) * 2.0f);
            float body = Fbm(u, v, 5, 6, 73);
            float lace = Mathf.Clamp01(big * .52f + small * .30f + (body - .5f) * 1.15f + .08f);
            float bubbles = 1 - Mathf.Clamp01(Web(u, v, 90, 37) * 1.5f);
            return new Color(lace, Mathf.Clamp01(bubbles * .55f + body * .5f), Mathf.Clamp01(Fbm(u, v, 24, 4, 87)), 1);
        });

        static Texture2D RippleMap()
        {
            // Wind waves of whole periods across the tile, shorter ones lower: steep faces, no repeats inside it.
            const int count = 84;
            var wave = new Vector4[count];
            var dice = new System.Random(415);
            for (int i = 0; i < count; i++)
            {
                float k = Mathf.Pow(2, 1.6f + 4.6f * i / count), a = (float)(dice.NextDouble() - .5) * 2.7f + 1.2f;
                int kx = Mathf.RoundToInt(k * Mathf.Cos(a)), ky = Mathf.RoundToInt(k * Mathf.Sin(a));
                if (kx == 0 && ky == 0) kx = 1;
                wave[i] = new Vector4(kx, ky, (float)dice.NextDouble() * 6.283f, .72f / Mathf.Pow(kx * kx + ky * ky, .56f) * (.6f + .8f * (float)dice.NextDouble()));
            }
            return Paint("SeaRipples", N, N, true, false, true, (u, v) =>
            {
                float dx = 0, dy = 0;
                foreach (var w in wave)
                {
                    float p = 6.2831853f * (w.x * u + w.y * v) + w.z, c = Mathf.Cos(p), s = Mathf.Sin(p);
                    float slope = w.w * c * (1 + .55f * s); // crests sharper than troughs
                    dx += w.x * slope; dy += w.y * slope;
                }
                var n = new Vector3(-dx * .11f, -dy * .11f, 1).normalized;
                return new Color(n.x * .5f + .5f, n.y * .5f + .5f, n.z * .5f + .5f, 1);
            });
        }

        // Four different throws to a sheet: grains flung from the middle, thinning outward.
        static Texture2D DropMap()
        {
            var dice = new System.Random(77);
            var drop = new Vector4[4][];
            for (int f = 0; f < 4; f++)
            {
                drop[f] = new Vector4[130];
                for (int i = 0; i < 130; i++)
                {
                    float a = (float)dice.NextDouble() * 6.283f, r = .43f * Mathf.Pow((float)dice.NextDouble(), .72f);
                    drop[f][i] = new Vector4(.5f + r * Mathf.Cos(a), .5f + r * Mathf.Sin(a), .0035f + .021f * Mathf.Pow((float)dice.NextDouble(), 4.2f), .45f + .55f * (float)dice.NextDouble());
                }
            }
            return Paint("SprayDrops", 512, 512, false, false, false, (u, v) =>
            {
                int f = (u >= .5f ? 1 : 0) + (v >= .5f ? 2 : 0);
                float x = u * 2 % 1, y = v * 2 % 1, a = 0;
                foreach (var d in drop[f])
                {
                    float r = Mathf.Sqrt((x - d.x) * (x - d.x) + (y - d.y) * (y - d.y));
                    a = Mathf.Max(a, d.w * Mathf.Clamp01((d.z + .004f - r) / .0055f));
                }
                return new Color(a, a, a, 1);
            });
        }

        static Texture2D SheetMap() => Paint("SpraySheet", N, N, false, false, false, (u, v) =>
        {
            int f = (u >= .5f ? 1 : 0) + (v >= .5f ? 2 : 0);
            float x = u * 2 % 1, y = v * 2 % 1, dx = x - .5f, dy = y - .5f, r = Mathf.Sqrt(dx * dx + dy * dy) * 2;
            float torn = Fbm(x, y, 5, 6, 200 + f * 31), streak = Fbm(x, y, 22, 4, 300 + f * 13), grain = Hash((int)(x * 150), (int)(y * 150), 400 + f) * .5f + Fbm(x, y, 60, 2, 410 + f) * .5f;
            float body = Mathf.Clamp01(1.18f - r * (1.05f + .9f * (torn - .5f)));
            float a = Mathf.Clamp01((torn * 1.1f + streak * .7f + grain * .55f - 1.02f) * 2.9f) * Mathf.SmoothStep(0, 1, body * 1.7f) * Mathf.Clamp01((1 - r) * 5);
            return new Color(a, a, a, 1);
        });

        static Texture2D MistMap() => Paint("SprayMist", 512, 512, false, false, false, (u, v) =>
        {
            int f = (u >= .5f ? 1 : 0) + (v >= .5f ? 2 : 0);
            float x = u * 2 % 1, y = v * 2 % 1, r = Mathf.Sqrt((x - .5f) * (x - .5f) + (y - .5f) * (y - .5f)) * 2;
            float n = Fbm(x, y, 4, 6, 500 + f * 41);
            float a = Mathf.SmoothStep(0, 1, Mathf.Clamp01((1 - r) * 1.5f)) * Mathf.Clamp01((n - .30f) * 1.9f);
            return new Color(a, a, a, 1);
        });
    }
}
