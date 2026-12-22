using System;
using System.Collections.Generic;
using System.Reflection;
using Wolf.Combat;
using Wolf.Save;

namespace Wolf.Settings
{
    public enum DisplayMode { ExclusiveFullscreen, BorderlessFullscreen, Windowed }
    public enum QualityPreset { Low, Medium, High, Ultra, Custom }
    public enum Upscaler { Bilinear, Fsr1, Stp }
    public enum AntiAliasing { Off, Fxaa, Smaa, Msaa2, Msaa4, Msaa8, Taa }
    public enum TextureQuality { Full, Half, Quarter }
    public enum ShadowQuality { Off, Low, Medium, High, Ultra }
    public enum ViewDistance { Low, Medium, High, Ultra }
    public enum Bus { Master, Music, Effects, Voice, Ambience, UI }
    public enum PressMode { Hold, Toggle }
    public enum HintLevel { Off, Subtle, Full }
    public enum Signposting { Minimal, Standard, Guided }
    public enum SubtitleSize { Small, Medium, Large, Huge }
    public enum ColourBlind { Off, Protanopia, Deuteranopia, Tritanopia }

    /// <summary>
    /// Every player setting (tech 5.17, kept in profile.json). Plain fields only: the JSON is written and read by
    /// reflection over each section's public fields (enums by name), so a new field needs no serialiser code.
    /// Percent values are ints 0-100 (or the range noted); sensitivities are multipliers of the authored speed.
    /// </summary>
    public sealed class GameSettings
    {
        public const string GraphicsKey = "graphics", AudioKey = "audio", GameplayKey = "gameplay", ControlsKey = "controls", AccessibilityKey = "accessibility";
        public static readonly int[] FrameCaps = { 30, 60, 90, 120, 144, 165, 240, 0 }; // 0 = unlimited
        public const int DefaultFov = 65;

        public sealed class GraphicsSection
        {
            public DisplayMode Display = DisplayMode.BorderlessFullscreen;
            public int Monitor;
            public string MonitorName = "";
            public int Width, Height;          // 0 = the monitor's current size
            public float RefreshHz;            // 0 = the highest the size offers
            public bool VSync = true;
            public int FrameCap;               // one of FrameCaps
            public QualityPreset Preset = QualityPreset.High;
            public int RenderScale = 100;      // 50-200
            public Upscaler Upscaler = Upscaler.Bilinear;
            public int Sharpness = 80;
            // detail options (the preset's)
            public AntiAliasing AntiAliasing = AntiAliasing.Smaa;
            public TextureQuality Textures = TextureQuality.Full;
            public bool Anisotropic = true;
            public ShadowQuality Shadows = ShadowQuality.High;
            public ViewDistance ViewDistance = ViewDistance.High;
            public bool AmbientOcclusion = true;
            // post effects: on = the scene's authored look, off = forced off
            public bool Bloom = true, MotionBlur, DepthOfField = true, FilmGrain = true, Vignette = true;
            public int Brightness;             // -50..50, a gamma offset
            public int FieldOfView = DefaultFov; // 50-80 degrees
            public bool Hdr = true, FpsCounter;
        }

        public sealed class AudioSection
        {
            public int Master = 100, Music = 80, Effects = 100, Voice = 100, Ambience = 80, UI = 80;
            public bool Mono, MuteUnfocused = true, VisualCues;

            public int Volume(Bus bus) => bus switch
            {
                Bus.Master => Master, Bus.Music => Music, Bus.Effects => Effects, Bus.Voice => Voice, Bus.Ambience => Ambience, _ => UI,
            };

            public void SetVolume(Bus bus, int percent)
            {
                switch (bus)
                {
                    case Bus.Master: Master = percent; break;
                    case Bus.Music: Music = percent; break;
                    case Bus.Effects: Effects = percent; break;
                    case Bus.Voice: Voice = percent; break;
                    case Bus.Ambience: Ambience = percent; break;
                    default: UI = percent; break;
                }
            }
        }

        public sealed class GameplaySection
        {
            public Difficulty Difficulty = Difficulty.Warrior;
            public float MouseSensX = 1f, MouseSensY = 1f, StickSensX = 1f, StickSensY = 1f; // 0.1-5
            public bool InvertY, Recentre = true;
            public PressMode Block = PressMode.Hold, Crouch = PressMode.Toggle, Sprint = PressMode.Hold, LockOn = PressMode.Toggle;
            public bool Vibration = true;
            public int VibrationStrength = 100;
            public bool HoldToParry, AutoBandage, UntimedChoices;
            public HintLevel Hints = HintLevel.Subtle;
            public Signposting Signposting = Signposting.Standard;
            public bool Tutorials = true;
            public bool ShowHealth = true, ShowStamina = true, ShowValour = true, ShowCompass = true, ShowPrompts = true, ShowToasts = true;
            public bool Minimap = true, Highlights = true, SimpleCombat, FadeHud = true, Letterbox, SpeakerColours = true, DamageDirection = true;
            public int MapSize = 170, MapOpacity = 82;
            public int HudOpacity = 100;       // 20-100
        }

        public sealed class ControlsSection
        {
            /// <summary>The Input System's SaveBindingOverridesAsJson text; empty = the asset's bindings.</summary>
            public string Bindings = "";
        }

        public sealed class AccessibilitySection
        {
            public bool Subtitles = true, SpeakerNames = true, LanguageTags = true;
            public SubtitleSize SubtitleSize = SubtitleSize.Medium;
            public int SubtitleBackground = 60;
            public bool DyslexiaFont;
            public ColourBlind ColourBlind = ColourBlind.Off;
            public bool HighContrastPrompts, ReduceFlicker, ReduceMenuMotion;
            public bool ImpactFrames = true;
            public int CameraShake = 100;
            public int UiScale = 100;          // 80-120
        }

        public readonly GraphicsSection Graphics = new GraphicsSection();
        public readonly AudioSection Audio = new AudioSection();
        public readonly GameplaySection Gameplay = new GameplaySection();
        public readonly ControlsSection Controls = new ControlsSection();
        public readonly AccessibilitySection Accessibility = new AccessibilitySection();

        public static GameSettings Defaults() => new GameSettings();

        public GameSettings Clone()
        {
            var c = new GameSettings();
            c.Read(ToJson());
            return c;
        }

        // ---- presets ----

        public void ApplyPreset(QualityPreset preset)
        {
            var g = Graphics;
            g.Preset = preset;
            switch (preset)
            {
                case QualityPreset.Low: Detail(g, AntiAliasing.Off, TextureQuality.Half, false, ShadowQuality.Low, ViewDistance.Low, false); break;
                case QualityPreset.Medium: Detail(g, AntiAliasing.Fxaa, TextureQuality.Full, true, ShadowQuality.Medium, ViewDistance.Medium, false); break;
                case QualityPreset.High: Detail(g, AntiAliasing.Smaa, TextureQuality.Full, true, ShadowQuality.High, ViewDistance.High, true); break;
                case QualityPreset.Ultra: Detail(g, AntiAliasing.Taa, TextureQuality.Full, true, ShadowQuality.Ultra, ViewDistance.Ultra, true); break;
            }
        }

        /// <summary>True when the detail options are exactly <paramref name="preset"/>'s (Custom always matches).</summary>
        public bool IsPreset(QualityPreset preset)
        {
            if (preset == QualityPreset.Custom) return true;
            var probe = new GameSettings();
            probe.ApplyPreset(preset);
            var a = Graphics; var b = probe.Graphics;
            return a.AntiAliasing == b.AntiAliasing && a.Textures == b.Textures && a.Anisotropic == b.Anisotropic
                && a.Shadows == b.Shadows && a.ViewDistance == b.ViewDistance && a.AmbientOcclusion == b.AmbientOcclusion;
        }

        static void Detail(GraphicsSection g, AntiAliasing aa, TextureQuality tex, bool aniso, ShadowQuality shadows, ViewDistance view, bool ao)
        {
            g.AntiAliasing = aa; g.Textures = tex; g.Anisotropic = aniso; g.Shadows = shadows; g.ViewDistance = view; g.AmbientOcclusion = ao;
        }

        // ---- clamping ----

        /// <summary>Puts every value in range (and a preset whose details were changed becomes Custom). Returns this.</summary>
        public GameSettings Clamp()
        {
            var g = Graphics;
            g.Monitor = Math.Max(0, g.Monitor);
            if (g.Width <= 0 || g.Height <= 0) g.Width = g.Height = 0;
            g.RefreshHz = Range(g.RefreshHz, 0f, 1000f, 0f);
            g.FrameCap = Array.IndexOf(FrameCaps, g.FrameCap) >= 0 ? g.FrameCap : NearestCap(g.FrameCap);
            g.RenderScale = Range(g.RenderScale, 50, 200);
            g.Sharpness = Range(g.Sharpness, 0, 100);
            g.Brightness = Range(g.Brightness, -50, 50);
            g.FieldOfView = Range(g.FieldOfView, 50, 80);
            if (!IsPreset(g.Preset)) g.Preset = QualityPreset.Custom;

            var a = Audio;
            foreach (Bus bus in Enum.GetValues(typeof(Bus))) a.SetVolume(bus, Range(a.Volume(bus), 0, 100));

            var p = Gameplay;
            p.MouseSensX = Range(p.MouseSensX, 0.1f, 5f, 1f); p.MouseSensY = Range(p.MouseSensY, 0.1f, 5f, 1f);
            p.StickSensX = Range(p.StickSensX, 0.1f, 5f, 1f); p.StickSensY = Range(p.StickSensY, 0.1f, 5f, 1f);
            p.VibrationStrength = Range(p.VibrationStrength, 0, 100);
            p.MapSize = Range(p.MapSize,120,260);
            p.MapOpacity = Range(p.MapOpacity,20,100);
            p.HudOpacity = Range(p.HudOpacity, 20, 100);

            Controls.Bindings ??= "";

            var x = Accessibility;
            x.SubtitleBackground = Range(x.SubtitleBackground, 0, 100);
            x.CameraShake = Range(x.CameraShake, 0, 100);
            x.UiScale = Range(x.UiScale, 80, 120);

            foreach (var (_, section) in Sections()) FixEnums(section);
            return this;
        }

        static int Range(int v, int lo, int hi) => v < lo ? lo : v > hi ? hi : v;
        static float Range(float v, float lo, float hi, float fallback) => float.IsNaN(v) || float.IsInfinity(v) ? fallback : v < lo ? lo : v > hi ? hi : v;

        static int NearestCap(int fps)
        {
            if (fps <= 0) return 0;
            int best = FrameCaps[0];
            foreach (int c in FrameCaps) if (c > 0 && Math.Abs(c - fps) < Math.Abs(best - fps)) best = c;
            return best;
        }

        static void FixEnums(object section)
        {
            foreach (var f in section.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
                if (f.FieldType.IsEnum && !Enum.IsDefined(f.FieldType, f.GetValue(section)))
                    f.SetValue(section, Enum.ToObject(f.FieldType, 0));
        }

        // ---- JSON ----

        IEnumerable<(string key, object section)> Sections()
        {
            yield return (GraphicsKey, Graphics);
            yield return (AudioKey, Audio);
            yield return (GameplayKey, Gameplay);
            yield return (ControlsKey, Controls);
            yield return (AccessibilityKey, Accessibility);
        }

        /// <summary>Writes every section into <paramref name="into"/> (or a new object), keeping keys this build doesn't know.</summary>
        public JsonObject ToJson(JsonObject into = null)
        {
            into ??= new JsonObject();
            foreach (var (key, section) in Sections()) into[key] = WriteSection(section, into.Obj(key));
            return into;
        }

        /// <summary>Reads what <paramref name="from"/> has; missing or ill-typed values keep their current value.</summary>
        public void Read(JsonObject from)
        {
            foreach (var (key, section) in Sections()) ReadSection(section, from.Obj(key));
        }

        /// <summary>The section keys whose values differ from <paramref name="other"/>'s.</summary>
        public List<string> ChangedSections(GameSettings other)
        {
            var changed = new List<string>();
            var mine = ToJson(); var theirs = other.ToJson();
            foreach (var (key, _) in Sections())
                if (Json.Write(mine[key]) != Json.Write(theirs[key])) changed.Add(key);
            return changed;
        }

        static string KeyOf(FieldInfo f) => char.ToLowerInvariant(f.Name[0]) + f.Name.Substring(1);

        static JsonObject WriteSection(object section, JsonObject o)
        {
            foreach (var f in section.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                object v = f.GetValue(section);
                o[KeyOf(f)] = v switch
                {
                    Enum e => e.ToString(),
                    float x => Math.Round(x, 4), // so 0.12f is written 0.12, not 0.119999997
                    int n => (long)n,            // as Json.Read gives it, so Clone reads it back
                    _ => v,
                };
            }
            return o;
        }

        static void ReadSection(object section, JsonObject o)
        {
            foreach (var f in section.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                object raw = o[KeyOf(f)];
                var t = f.FieldType;
                if (t == typeof(bool) && raw is bool b) f.SetValue(section, b);
                else if (t == typeof(string) && raw is string s) f.SetValue(section, s);
                else if (t == typeof(int) && (raw is long || raw is double)) f.SetValue(section, (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, Convert.ToDouble(raw))));
                else if (t == typeof(float) && (raw is long || raw is double)) f.SetValue(section, (float)Convert.ToDouble(raw));
                else if (t.IsEnum && raw is string name && Enum.TryParse(t, name, false, out object e) && Enum.IsDefined(t, e)) f.SetValue(section, e);
            }
        }
    }
}
