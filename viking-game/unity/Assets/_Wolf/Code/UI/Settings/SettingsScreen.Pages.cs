using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Session;
using Wolf.Settings;
using Wolf.Settings.Unity;
using G = Wolf.Settings.GameSettings;

namespace Wolf.UI
{
    // The rows of the Graphics, Audio, Gameplay and Accessibility tabs, and the three row kinds they use.
    // shortcut: English text in code; move the labels and hints to the string tables with localization (tech 5.16).
    public sealed partial class SettingsScreen
    {
        static readonly string[] Levels = { "Low", "Medium", "High", "Ultra" };
        static readonly string[] OffLevels = { "Off", "Low", "Medium", "High", "Ultra" };
        static readonly string[] Presets = { "Low", "Medium", "High", "Ultra", "Custom" };
        static readonly string[] DisplayModes = { "Exclusive fullscreen", "Borderless fullscreen", "Windowed" };
        static readonly string[] Upscalers = { "Bilinear", "FSR 1", "STP" };
        static readonly string[] AntiAliasings = { "Off", "FXAA", "SMAA", "MSAA 2x", "MSAA 4x", "MSAA 8x", "TAA" };
        static readonly string[] TextureSizes = { "Full", "Half", "Quarter" };
        static readonly string[] Difficulties = { "Skald", "Warrior", "Berserker", "Valhalla" };
        static readonly string[] PressModes = { "Hold", "Toggle" };
        static readonly string[] HintLevels = { "Off", "Subtle", "Full" };
        static readonly string[] Signposts = { "Minimal", "Standard", "Guided" };
        static readonly string[] SubtitleSizes = { "Small", "Medium", "Large", "Huge" };
        static readonly string[] ColourBlinds = { "Off", "Protanopia", "Deuteranopia", "Tritanopia" };
        static readonly string[] BusNames = { "Master", "Music", "Effects", "Voice", "Ambience", "Interface" };

        const string NeedsApply = " Press Apply to try it.";

        G.GraphicsSection Gx => _draft.Graphics;
        G.AudioSection Ax => _draft.Audio;
        G.GameplaySection Px => _draft.Gameplay;
        G.AccessibilitySection Xx => _draft.Accessibility;

        static string Percent(int v) => v + "%";
        static string Times(int tenths) => (tenths / 10f).ToString("0.0") + "x";

        void BuildGraphics()
        {
            Heading("Display");
            _output = new Label();
            _output.AddToClassList("wolf-note");
            _body.Add(_output);
            Choice("Output monitor", "Select a screen, then choose Apply and Keep to use it at startup.", MonitorNames,
                MonitorIndex, SelectMonitor);
            Pick("Display mode", "Borderless fills the screen. Windowed lets you move and resize the game." + NeedsApply,
                DisplayModes, () => Gx.Display, v => Gx.Display = v);
            Choice("Resolution", "Desktop uses the monitor's own size." + NeedsApply, ResolutionNames, ResolutionIndex, SetResolution);
            Choice("Refresh rate", "How often the screen redraws at this resolution." + NeedsApply, RefreshNames, RefreshIndex,
                i => { var rates = Rates(); Gx.RefreshHz = i == 0 || i > rates.Count ? 0f : (float)rates[i - 1]; });
            OnOff("V-sync", "Waits for the screen to redraw: no tearing, a little more input delay.", () => Gx.VSync, v => Gx.VSync = v);
            Choice("Frame-rate cap", "Turn V-sync off to use the selected frame limit.", CapNames,
                () => Array.IndexOf(G.FrameCaps, Gx.FrameCap), i => Gx.FrameCap = G.FrameCaps[i]);

            Heading("Quality");
            Pick("Quality preset", "Sets every detail option below; changing one of them makes it Custom.", Presets, () => Gx.Preset, v =>
            {
                if (v == QualityPreset.Custom) Gx.Preset = v;
                else _draft.ApplyPreset(v);
            });
            Range("Render scale", "Draws the 3D world at this share of the screen's size, then scales it to fit.", 50, 200, 5,
                () => Gx.RenderScale, v => Gx.RenderScale = v, Percent);
            Pick("Upscaler", "How a picture drawn below 100% is scaled up.", Upscalers, () => Gx.Upscaler, v => Gx.Upscaler = v,
                v => SettingsApplier.UpscalerAvailable(v));
            Range("Sharpness", "How much FSR sharpens an upscaled picture.", 0, 100, 5, () => Gx.Sharpness, v => Gx.Sharpness = v, Percent);
            Pick("Anti-aliasing", "Smooths jagged edges. TAA is the smoothest; MSAA costs the most.", AntiAliasings,
                () => Gx.AntiAliasing, v => Gx.AntiAliasing = v);
            Pick("Texture quality", "Lower uses less video memory.", TextureSizes, () => Gx.Textures, v => Gx.Textures = v);
            OnOff("Anisotropic filtering", "Keeps ground and walls sharp at a slant.", () => Gx.Anisotropic, v => Gx.Anisotropic = v);
            Pick("Shadow quality", "Shadow distance, sharpness and detail.", OffLevels, () => Gx.Shadows, v => Gx.Shadows = v);
            Pick("View distance", "How far the world is drawn, how long things keep their detail, and how thick the grass grows.", Levels,
                () => Gx.ViewDistance, v => Gx.ViewDistance = v);
            OnOff("Ambient occlusion", "Soft shadow in corners and creases.", () => Gx.AmbientOcclusion, v => Gx.AmbientOcclusion = v);
            OnOff("HDR", "A wider range of light; turn off on older graphics cards.", () => Gx.Hdr, v => Gx.Hdr = v);

            Heading("Effects");
            OnOff("Bloom", "Glow around bright light.", () => Gx.Bloom, v => Gx.Bloom = v);
            OnOff("Motion blur", "Blurs fast camera movement.", () => Gx.MotionBlur, v => Gx.MotionBlur = v);
            OnOff("Depth of field", "Blurs what is out of focus in close shots.", () => Gx.DepthOfField, v => Gx.DepthOfField = v);
            OnOff("Film grain", "A faint grain over the picture.", () => Gx.FilmGrain, v => Gx.FilmGrain = v);
            OnOff("Vignette", "Darkens the edges of the picture.", () => Gx.Vignette, v => Gx.Vignette = v);
            Range("Brightness", "Lifts or deepens the dark parts of the picture.", -50, 50, 5, () => Gx.Brightness, v => Gx.Brightness = v,
                v => v > 0 ? "+" + v : v.ToString());
            Range("Field of view", "How wide the camera sees.", 50, 80, 1, () => Gx.FieldOfView, v => Gx.FieldOfView = v, v => v + "\u00b0");
            OnOff("FPS counter", "Shows frames a second in a corner.", () => Gx.FpsCounter, v => Gx.FpsCounter = v);
        }

        void BuildAudio()
        {
            Heading("Volume");
            foreach (Bus b in Enum.GetValues(typeof(Bus)))
            {
                var bus = b;
                Range(BusNames[(int)bus], bus == Bus.Master ? "Everything the game plays." : BusNames[(int)bus] + " sounds.", 0, 100, 5,
                    () => Ax.Volume(bus), v => Ax.SetVolume(bus, v), Percent);
            }
            Heading("Options");
            OnOff("Mono audio", "Plays every sound through both speakers alike.", () => Ax.Mono, v => Ax.Mono = v);
            OnOff("Mute in background", "Silences the game while its window isn't in front.", () => Ax.MuteUnfocused, v => Ax.MuteUnfocused = v);
            OnOff("Visual cues", "An arrow points toward an attack from behind you or from the side.", () => Ax.VisualCues, v => Ax.VisualCues = v);
        }

        void BuildGameplay()
        {
            Heading("Difficulty");
            if (OnTitle) Note("Chosen when a new saga begins."); // no run is playing to change
            else Pick("Difficulty", "Can be lowered at any time. Valhalla is chosen only for a new run and can never be left.", Difficulties,
                () => Px.Difficulty, v => Px.Difficulty = v, v => SettingsRules.CanChangeDifficulty(RunDifficulty(), v));

            Heading("Camera");
            Range("Mouse sensitivity (horizontal)", "How fast the mouse turns the camera.", 1, 50, 1,
                () => Mathf.RoundToInt(Px.MouseSensX * 10f), v => Px.MouseSensX = v / 10f, Times);
            Range("Mouse sensitivity (vertical)", "How fast the mouse tilts the camera.", 1, 50, 1,
                () => Mathf.RoundToInt(Px.MouseSensY * 10f), v => Px.MouseSensY = v / 10f, Times);
            Range("Stick sensitivity (horizontal)", "How fast the right stick turns the camera.", 1, 50, 1,
                () => Mathf.RoundToInt(Px.StickSensX * 10f), v => Px.StickSensX = v / 10f, Times);
            Range("Stick sensitivity (vertical)", "How fast the right stick tilts the camera.", 1, 50, 1,
                () => Mathf.RoundToInt(Px.StickSensY * 10f), v => Px.StickSensY = v / 10f, Times);
            OnOff("Invert vertical", "Up looks down.", () => Px.InvertY, v => Px.InvertY = v);
            OnOff("Camera recentring", "The camera swings back behind you after a moment.", () => Px.Recentre, v => Px.Recentre = v);

            Heading("Buttons");
            Pick("Block", "Hold the button, or press once to raise and again to lower.", PressModes, () => Px.Block, v => Px.Block = v);
            Pick("Crouch", "Hold the button, or press once to crouch and again to stand.", PressModes, () => Px.Crouch, v => Px.Crouch = v);
            Pick("Sprint", "Hold the button, or press once to run until you stop.", PressModes, () => Px.Sprint, v => Px.Sprint = v);
            Pick("Lock-on", "Hold the button, or press once to lock and again to let go.", PressModes, () => Px.LockOn, v => Px.LockOn = v);
            OnOff("Vibration", "The controller rumbles on hits and blocks.", () => Px.Vibration, v => Px.Vibration = v);
            Range("Vibration strength", "How hard the controller rumbles.", 0, 100, 5,
                () => Px.VibrationStrength, v => Px.VibrationStrength = v, Percent);

            Heading("Assists");
            OnOff("Hold to parry", "Holding block parries the next blow, no timing needed.", () => Px.HoldToParry, v => Px.HoldToParry = v);
            OnOff("Auto-bandage", "Wounds are bound on their own when no enemy is near.", () => Px.AutoBandage, v => Px.AutoBandage = v);
            OnOff("Untimed choices", "Dialogue choices wait for you.", () => Px.UntimedChoices, v => Px.UntimedChoices = v);
            Pick("Consequence hints", "How much a choice tells you of what it may lead to.", HintLevels, () => Px.Hints, v => Px.Hints = v);
            Pick("Signposting", "Minimal: only the compass and the map. Standard: a marker on the place. Guided: also studs on the ground along the way.", Signposts, () => Px.Signposting, v => Px.Signposting = v);
            OnOff("Tutorials", "Shows a how-to card the first time something comes up.", () => Px.Tutorials, v => Px.Tutorials = v);

            Heading("HUD");
            OnOff("Health", "Shows the health bar.", () => Px.ShowHealth, v => Px.ShowHealth = v);
            OnOff("Stamina", "Shows the stamina bar.", () => Px.ShowStamina, v => Px.ShowStamina = v);
            OnOff("Valour", "Shows the Valour meter.", () => Px.ShowValour, v => Px.ShowValour = v);
            OnOff("Simple combat", "Tap attack for a light blow. Hold it to repeat. Hold guard for assisted parries.", () => Px.SimpleCombat, v => Px.SimpleCombat = v);
            OnOff("Damage direction", "Show where a blow came from.", () => Px.DamageDirection, v => Px.DamageDirection = v);
            OnOff("Minimap", "Shows nearby paths, people and objectives.", () => Px.Minimap, v => Px.Minimap = v);
            Range("Map size", "Width in screen pixels at 1080p.",120,260,10,()=>Px.MapSize,v=>Px.MapSize=v,v=>v.ToString());
            Range("Map opacity", "Map background strength.",20,100,5,()=>Px.MapOpacity,v=>Px.MapOpacity=v,Percent);
            OnOff("Highlight objects","Mark nearby interactions in view.",()=>Px.Highlights,v=>Px.Highlights=v);
            OnOff("Fade idle HUD","Dim the HUD while travelling safely.",()=>Px.FadeHud,v=>Px.FadeHud=v);
            OnOff("Cinematic bars","Show letterbox bars during films.",()=>Px.Letterbox,v=>Px.Letterbox=v);
            OnOff("Speaker colours","Give each speaker a consistent subtitle colour.",()=>Px.SpeakerColours,v=>Px.SpeakerColours=v);
            OnOff("Compass", "Shows the compass ribbon.", () => Px.ShowCompass, v => Px.ShowCompass = v);
            OnOff("Button prompts", "Shows what a button does near things you can use.", () => Px.ShowPrompts, v => Px.ShowPrompts = v);
            OnOff("Notices", "Shows short notices while you explore: things found, silver and standing changed. Cues in a fight always show.", () => Px.ShowToasts, v => Px.ShowToasts = v);
            Range("HUD opacity", "How solid the HUD is drawn.", 20, 100, 5, () => Px.HudOpacity, v => Px.HudOpacity = v, Percent);
        }

        void BuildAccessibility()
        {
            Heading("Subtitles");
            OnOff("Subtitles", "Shows what is said.", () => Xx.Subtitles, v => Xx.Subtitles = v);
            OnOff("Speaker names", "Shows who is speaking.", () => Xx.SpeakerNames, v => Xx.SpeakerNames = v);
            OnOff("Language tags", "Marks which tongue a line is spoken in.", () => Xx.LanguageTags, v => Xx.LanguageTags = v);
            Pick("Subtitle size", "How large subtitles are drawn.", SubtitleSizes, () => Xx.SubtitleSize, v => Xx.SubtitleSize = v);
            Range("Subtitle background", "How dark the box behind subtitles is.", 0, 100, 5,
                () => Xx.SubtitleBackground, v => Xx.SubtitleBackground = v, Percent);
            OnOff("Wide text spacing", "More room between letters and words, which some dyslexic readers find easier.", () => Xx.DyslexiaFont, v => Xx.DyslexiaFont = v);

            Heading("Vision");
            Pick("Colour-blind mode", "Changes the colours of health, stamina, foes and warnings, and gives foes a shape of their own on the map.", ColourBlinds,
                () => Xx.ColourBlind, v => Xx.ColourBlind = v);
            OnOff("High-contrast prompts", "Button prompts in strong colours on a dark ground.", () => Xx.HighContrastPrompts, v => Xx.HighContrastPrompts = v);

            Heading("Motion and light");
            OnOff("Reduce flicker", "Calms flickering fire, lightning and flashes.", () => Xx.ReduceFlicker, v => Xx.ReduceFlicker = v);
            OnOff("Impact frames", "Brief contrast and colour separation on heavy blows and parries. Reduce flicker overrides this.", () => Xx.ImpactFrames, v => Xx.ImpactFrames = v);
            OnOff("Reduce menu motion", "Skip moving menus and title drift.", () => Xx.ReduceMenuMotion, v => Xx.ReduceMenuMotion = v);
            Range("Camera shake", "How much hits and impacts shake the camera.", 0, 100, 5, () => Xx.CameraShake, v => Xx.CameraShake = v, Percent);

            Heading("Interface");
            Range("Interface scale", "The size of menus and the HUD.", 80, 120, 5, () => Xx.UiScale, v => Xx.UiScale = v, Percent);
        }

        static bool OnTitle => SceneManager.GetActiveScene().name == SessionFlow.TitleScene;

        /// <summary>The running game's difficulty (the story context the applier keeps), else the settings'.</summary>
        Difficulty RunDifficulty()
        {
            if (Services.TryGet(out StoryService story) && story.State.Context.TryGetValue("difficulty", out var word))
            {
                try { return CombatTables.ParseDifficulty(word); }
                catch (ArgumentException) { }
            }
            return _settings.Current.Gameplay.Difficulty;
        }

        // ---- display lists (Screen.resolutions is the current monitor's: a new monitor's modes show once applied) ----

        string[] CapNames()
        {
            var n = new string[G.FrameCaps.Length];
            for (int i = 0; i < n.Length; i++) n[i] = G.FrameCaps[i] > 0 ? G.FrameCaps[i].ToString() : "Unlimited";
            if (Gx.VSync) n[Array.IndexOf(G.FrameCaps, Gx.FrameCap)] += " (V-sync overrides)";
            return n;
        }

        Label _output;
        readonly List<DisplayInfo> _displays = new List<DisplayInfo>();

        int MonitorIndex() => SettingsApplier.MonitorIndex(Gx,_displays);

        string[] MonitorNames()
        {
            if (_displays.Count == 0) return new[] { "Current screen" };
            var names = new string[_displays.Count];
            for (int i=0; i<names.Length; i++)
            {
                var d = _displays[i];
                names[i] = $"{i+1}   {d.name}   {d.width} x {d.height}";
            }
            return names;
        }

        void SelectMonitor(int i)
        {
            if (i < 0 || i >= _displays.Count) return;
            Gx.Monitor = i;
            Gx.MonitorName = _displays[i].name;
            Gx.Width = Gx.Height = 0;
            Gx.RefreshHz = 0;
        }

        DisplayInfo TargetScreen()
        {
            int i = MonitorIndex();
            return i < 0 ? Screen.mainWindowDisplayInfo : _displays[i];
        }

        ScreenSize Desktop()
        {
            var display = TargetScreen();
            return new ScreenSize(display.width,display.height);
        }

        void RefreshOutput()
        {
            var d = TargetScreen();
            int w = Gx.Width > 0 ? Gx.Width : d.width;
            int h = Gx.Height > 0 ? Gx.Height : d.height;
            string state = DisplayPending() ? "Apply to preview" : "Saved";
            if (MonitorIndex()<0) state = "Saved screen unavailable";
            _output.text = $"{state}    •    {d.name}    {d.width} x {d.height} at {d.refreshRate.value:0.##} Hz" +
                $"    •    3D render   {Mathf.RoundToInt(w * Gx.RenderScale / 100f)} x {Mathf.RoundToInt(h * Gx.RenderScale / 100f)}";
        }

        List<ScreenSize> Sizes()
        {
            if (!TargetScreen().Equals(Screen.mainWindowDisplayInfo)) return new List<ScreenSize>();
            var modes = new List<ScreenSize>();
            foreach (var r in Screen.resolutions) modes.Add(new ScreenSize(r.width, r.height));
            return SettingsRules.Resolutions(modes, new ScreenSize(Gx.Width, Gx.Height));
        }

        string[] ResolutionNames()
        {
            var sizes = Sizes();
            var n = new string[sizes.Count + 1];
            n[0] = "Desktop (" + Desktop() + ")";
            for (int i = 0; i < sizes.Count; i++) n[i + 1] = sizes[i].ToString();
            return n;
        }

        int ResolutionIndex() => Gx.Width <= 0 ? 0 : Sizes().IndexOf(new ScreenSize(Gx.Width, Gx.Height)) + 1;

        void SetResolution(int i)
        {
            var sizes = Sizes();
            if (i > sizes.Count) return;
            var size = i == 0 ? default : sizes[i - 1];
            Gx.Width = size.Width;
            Gx.Height = size.Height;
            if (RefreshIndex() == 0) Gx.RefreshHz = 0f; // that rate isn't offered at the new size
        }

        List<double> Rates()
        {
            var size = Gx.Width > 0 ? new ScreenSize(Gx.Width, Gx.Height) : Desktop();
            if (!TargetScreen().Equals(Screen.mainWindowDisplayInfo)) return new List<double>();
            var modes = new List<(ScreenSize, double)>();
            foreach (var r in Screen.resolutions) modes.Add((new ScreenSize(r.width, r.height), r.refreshRateRatio.value));
            return SettingsRules.RefreshRates(modes, size);
        }

        string[] RefreshNames()
        {
            var rates = Rates();
            var n = new string[rates.Count + 1];
            n[0] = TargetScreen().Equals(Screen.mainWindowDisplayInfo) ? "Highest" : "Apply monitor first";
            for (int i = 0; i < rates.Count; i++) n[i + 1] = rates[i].ToString("0.##") + " Hz";
            return n;
        }

        int RefreshIndex()
        {
            if (Gx.RefreshHz <= 0f) return 0;
            var rates = Rates();
            for (int i = 0; i < rates.Count; i++) if (Math.Abs(rates[i] - Gx.RefreshHz) < 0.01) return i + 1;
            return 0;
        }

        // ---- row kinds ----

        void Heading(string text)
        {
            var h = new Label(text);
            h.AddToClassList("wolf-heading");
            _body.Add(h);
        }

        void Note(string text)
        {
            var n = new Label(text);
            n.AddToClassList("wolf-note");
            _body.Add(n);
        }

        static SettingRow Line(string label, string hint, VisualElement control)
        {
            var root = new VisualElement();
            root.AddToClassList("wolf-row");
            var name = new Label(label);
            name.AddToClassList("wolf-row__label");
            var box = new VisualElement();
            box.AddToClassList("wolf-row__control");
            box.Add(control);
            root.Add(name);
            root.Add(box);
            return new SettingRow(root, hint) { Name = label };
        }

        void OnOff(string label, string hint, Func<bool> get, Action<bool> set)
        {
            var toggle = new Toggle { focusable = false };
            toggle.AddToClassList("wolf-toggle");
            var row = Line(label, hint, toggle);
            toggle.RegisterValueChangedCallback(e =>
            {
                set(e.newValue);
                Changed();
                Cue(UiSound.Select);
            });
            row.Step = _ => toggle.value = !toggle.value;
            row.Press = () => toggle.value = !toggle.value;
            row.Refresh = () =>
            {
                toggle.SetValueWithoutNotify(get());
                toggle.text = toggle.value ? "On" : "Off";
            };
            AddRow(row);
        }

        void Range(string label, string hint, int low, int high, int step, Func<int> get, Action<int> set, Func<int, string> show)
        {
            var slider = new SliderInt(low, high) { focusable = false, fill = true };
            slider.AddToClassList("wolf-slider");
            var value = new Label();
            value.AddToClassList("wolf-slider__value");
            var box = new VisualElement();
            box.AddToClassList("wolf-slider-box");
            box.Add(slider);
            box.Add(value);
            var row = Line(label, hint, box);
            slider.RegisterValueChangedCallback(e =>
            {
                set(e.newValue);
                Changed();
                Cue(UiSound.SliderTick);
            });
            row.Step = d =>
            {
                int v = Mathf.Clamp(slider.value + d * step, low, high);
                if (v != slider.value) slider.value = v;
            };
            row.Refresh = () =>
            {
                slider.SetValueWithoutNotify(get());
                value.text = show(get());
            };
            AddRow(row);
        }

        void Pick<T>(string label, string hint, string[] names, Func<T> get, Action<T> set, Func<T, bool> allowed = null) where T : struct, Enum
        {
            static T Of(int i) => (T)Enum.ToObject(typeof(T), i);
            Choice(label, hint, () => names, () => Convert.ToInt32(get()), i => set(Of(i)), allowed == null ? null : i => allowed(Of(i)));
        }

        /// <summary>An enum or list setting: left/right steps through the allowed values, Submit or a click opens them all.</summary>
        void Choice(string label, string hint, Func<string[]> names, Func<int> get, Action<int> set, Func<int, bool> allowed = null)
        {
            var box = new VisualElement();
            box.AddToClassList("wolf-dropdown");
            var prev = new VisualElement();
            var next = new VisualElement();
            var value = new Label();
            prev.AddToClassList("wolf-dropdown__arrow");
            next.AddToClassList("wolf-dropdown__arrow");
            next.AddToClassList("wolf-dropdown__arrow--next");
            value.AddToClassList("wolf-dropdown__value");
            box.Add(prev);
            box.Add(value);
            box.Add(next);
            var row = Line(label, hint, box);

            void Set(int i)
            {
                if (i == get()) return;
                set(i);
                Changed();
            }
            row.Step = d =>
            {
                int n = names().Length, from = get();
                for (int k = 1; k < n; k++)
                {
                    int i = ((from + d * k) % n + n) % n;
                    if (allowed != null && !allowed(i)) continue;
                    Set(i);
                    Cue(UiSound.Move);
                    return;
                }
                Cue(UiSound.Error); // nothing else is allowed (difficulty on Valhalla)
            };
            row.Press = () => OpenChoice(label, names(), get(), allowed, Set);
            row.Refresh = () =>
            {
                var n = names();
                int i = get();
                value.text = i >= 0 && i < n.Length ? n[i] : "Unavailable";
            };
            prev.RegisterCallback<ClickEvent>(e => { e.StopPropagation(); row.Step(-1); });
            next.RegisterCallback<ClickEvent>(e => { e.StopPropagation(); row.Step(1); });
            value.RegisterCallback<ClickEvent>(_ => row.Press());
            AddRow(row);
        }
    }
}
