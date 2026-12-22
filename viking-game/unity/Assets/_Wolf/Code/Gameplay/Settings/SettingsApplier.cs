using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using Wolf.Story.Unity;
using G = Wolf.Settings.GameSettings;

namespace Wolf.Settings.Unity
{
    /// <summary>
    /// Puts <see cref="SettingsService.Current"/> into the engine (tech 5.17) and re-applies a section when
    /// SettingsChanged names it. Made once by the game shell (DontDestroyOnLoad). Quality goes to a runtime clone of
    /// the active URP asset, so the asset on disk is never changed (in the editor a runtime change to it persists);
    /// post effects go through its own global Volume. Things a scene brings (cameras, player, dialogue) are set again
    /// on every scene load; call <see cref="ApplyAll"/> after spawning one by hand.
    /// </summary>
    public sealed class SettingsApplier : MonoBehaviour
    {
        [Tooltip("WolfControls: the player's binding overrides are loaded into it.")]
        public InputActionAsset Controls;
        [Tooltip("PanelSettings_Main, every menu's panel: UI scale changes its reference resolution.")]
        public PanelSettings Panel;

        const float RecenterSeconds = 3f; // PlayerCamera's authored delay
        const float MotionBlurOn = 0.25f; // scenes author no motion blur (it is off by default), so "on" sets one
        static readonly Vector2Int PanelReference = new Vector2Int(1920, 1080); // tech 5.15

        SettingsService _settings;
        IDisposable _sub;
        RenderPipelineAsset _qualityRpBefore;
        UniversalRenderPipelineAsset _clone;
        ScriptableRendererFeature _ssao;
        bool _ssaoWasActive;
        VolumeProfile _profile;
        ChromaticAberration _fringe;
        ColorAdjustments _grade;
        SplitToning _split;
        Bloom _bloom; MotionBlur _motionBlur; DepthOfField _dof; FilmGrain _grain; Vignette _vignette; LiftGammaGain _gamma; ShadowsVolumeOverride _shadows;
        readonly Dictionary<CinemachineCamera, float> _authoredFov = new Dictionary<CinemachineCamera, float>();
        string _displayApplied;
        Difficulty? _difficultySeen;
        AudioSpeakerMode _speakersBefore;
        int _upscalerAt = -1;

        G S => _settings.Current;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _speakersBefore = AudioSettings.GetConfiguration().speakerMode; // the project's mode, put back when Mono is off
            Application.runInBackground = true; // else the player stops unfocused: no mute choice, and the display countdown halts
        }

        void Update()
        {
            // QualitySettings.renderPipeline rebuilds the pipeline at the next render, which picks its own upscaler
            if (_upscalerAt < 0 || Time.frameCount < _upscalerAt) return;
            _upscalerAt = -1;
            (RenderPipelineManager.currentPipeline as UniversalRenderPipeline)?.SetUpscaler(UpscalerId(S.Graphics.Upscaler));
        }

        public FocusPuller Lens { get; } = new FocusPuller();

        void LateUpdate()
        {
            if (!_grade) return;
            Lens.Step(_dof, S.Graphics.DepthOfField);
            var x = S.Accessibility;
            float impact = x.ImpactFrames && !x.ReduceFlicker && Time.timeScale > 0 &&
                Services.TryGet(out HitStopService stop) ? stop.Impact : 0f;
            _fringe.intensity.Override(.075f * impact);
            // Days are warm and clear, nights keep their shadows open; the haze's brightness tells them apart.
            // The title is graded by its own volume.
            bool title = SceneManager.GetActiveScene().name == Session.SessionFlow.TitleScene;
            float day = Mathf.InverseLerp(.12f, .5f, RenderSettings.fogColor.grayscale);
            _grade.active = _split.active = !title;
            _grade.contrast.Override(9f * day + 12f * impact);
            _grade.saturation.Override(5f * day - 26f * impact);
            _grade.postExposure.Override(Mathf.Lerp(.22f, .17f, day));
            _split.shadows.Override(Color.Lerp(new Color(.48f, .50f, .53f), new Color(.46f, .50f, .56f), day));
            _split.highlights.Override(Color.Lerp(new Color(.52f, .50f, .48f), new Color(.55f, .51f, .45f), day));
        }

        void OnEnable()
        {
            if (!Services.TryGet(out _settings)) { Debug.LogWarning("[Settings] no SettingsService: was GameBootstrap run?"); enabled = false; return; }
            _sub = Services.Events.Subscribe<SettingsChanged>(OnChanged);
            SceneManager.sceneLoaded += OnSceneLoaded;
            ApplyAll();
        }

        void OnDisable()
        {
            _sub?.Dispose();
            _sub = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _settings?.Flush();
        }

        void OnDestroy()
        {
            if (_ssao != null) _ssao.SetActive(_ssaoWasActive); // the feature lives on the shared renderer asset
            if (_clone != null)
            {
                QualitySettings.renderPipeline = _qualityRpBefore;
                Destroy(_clone);
            }
            if (_profile != null) Destroy(_profile);
            if (Panel != null) Panel.referenceResolution = PanelReference; // a runtime change to the asset persists in the editor
        }

        void OnApplicationFocus(bool focused)
        {
            if (_settings == null) return;
            if (Services.TryGet(out AudioVolumes audio)) audio.Muted = !focused && S.Audio.MuteUnfocused;
            if (!focused) _settings.Flush();
        }

        void OnApplicationQuit() => _settings?.Flush();

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyCameras();
            ApplyGameplay();
        }

        void OnChanged(in SettingsChanged e)
        {
            switch (e.Section)
            {
                case G.GraphicsKey: ApplyGraphics(); break;
                case G.AudioKey: ApplyAudio(); break;
                case G.GameplayKey: ApplyGameplay(); break;
                case G.ControlsKey: ApplyControls(); break;
                case G.AccessibilityKey: ApplyAccessibility(); ApplyVolume(S.Graphics); break;
            }
        }

        public void ApplyAll()
        {
            if (_settings == null) return;
            ApplyGraphics();
            ApplyAudio();
            ApplyGameplay();
            ApplyControls();
            ApplyAccessibility();
        }

        // ---- graphics ----

        void ApplyGraphics()
        {
            var g = S.Graphics;
            ApplyDisplay(g);
            QualitySettings.vSyncCount = g.VSync ? 1 : 0;
            Application.targetFrameRate = g.FrameCap > 0 ? g.FrameCap : -1;
            QualitySettings.globalTextureMipmapLimit = (int)g.Textures; // Full 0, Half 1, Quarter 2
            QualitySettings.anisotropicFiltering = g.Anisotropic ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Disable;
            QualitySettings.lodBias = LodBias(g.ViewDistance);
            World.Meadow.Density = Grass(g.ViewDistance);
            ApplyPipeline(g);
            ApplyVolume(g);
            ApplyCameras();
        }

        AsyncOperation _moving;
        G.GraphicsSection _requested;

        public static int MonitorIndex(G.GraphicsSection g, List<DisplayInfo> screens) =>
            SettingsRules.MonitorIndex(g, screens.ConvertAll(d => d.name));

        public bool Moving => _moving != null;

        // The last request wins, including a revert while Windows is still moving the window.
        public void ApplyDisplay(G.GraphicsSection g)
        {
            _requested = g;
            if (Moving) return;
            var displays = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displays);
            int index = MonitorIndex(g, displays);
            var current = Screen.mainWindowDisplayInfo;
            var target = index < 0 ? current : displays[index];
            string key = g.Display + "|" + target.name + "|" + index + "|" + g.Width + "x" + g.Height + "@" + g.RefreshHz;
            if (key == _displayApplied && target.Equals(current)) return;
            if (!target.Equals(current))
            {
                _moving = Screen.MoveMainWindowTo(target, Vector2Int.zero);
                _moving.completed += _ =>
                {
                    _moving = null;
                    if (!this) return;
                    if (_requested != g) { ApplyDisplay(_requested); return; }
                    if (!target.Equals(Screen.mainWindowDisplayInfo)) return;
                    _displayApplied = key;
                    SetResolution(g);
                };
                return;
            }
            _displayApplied = key;
            // A disconnected display's exclusive mode may be invalid on the remaining screen.
            if (index < 0) Screen.SetResolution(current.width,current.height,FullScreenMode.FullScreenWindow);
            else SetResolution(g);
        }

        static void SetResolution(G.GraphicsSection g)
        {
            var mode = g.Display switch
            {
                DisplayMode.ExclusiveFullscreen => FullScreenMode.ExclusiveFullScreen,
                DisplayMode.BorderlessFullscreen => FullScreenMode.FullScreenWindow,
                _ => FullScreenMode.Windowed,
            };
            int w = g.Width, h = g.Height;
            if (w <= 0 || h <= 0) { w = Screen.mainWindowDisplayInfo.width; h = Screen.mainWindowDisplayInfo.height; }
            RefreshRate best = Screen.currentResolution.refreshRateRatio;
            double bestGap = double.MaxValue;
            foreach (var r in Screen.resolutions)
            {
                if (r.width != w || r.height != h) continue;
                double hz = r.refreshRateRatio.value;
                double gap = g.RefreshHz > 0 ? Math.Abs(hz - g.RefreshHz) : -hz; // 0 = the highest
                if (gap < bestGap) { bestGap = gap; best = r.refreshRateRatio; }
            }
            Screen.SetResolution(w, h, mode, best);
        }

        void ApplyPipeline(G.GraphicsSection g)
        {
            if (_clone == null)
            {
                if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset source)) return;
                _qualityRpBefore = QualitySettings.renderPipeline;
                _clone = Instantiate(source);
                _clone.name = source.name + " (settings)";
                QualitySettings.renderPipeline = _clone;
                _ssao = FindSsao(_clone);
                if (_ssao != null) _ssaoWasActive = _ssao.isActive;
            }
            _clone.renderScale = g.RenderScale / 100f;
            if (g.RenderScale < 100) _clone.scalingMode = ScalingMode.Upscaling;
            _upscalerAt = Time.frameCount + 1;
            _clone.fsrOverrideSharpness = true;
            _clone.fsrSharpness = g.Sharpness / 100f;
            _clone.msaaSampleCount = g.AntiAliasing switch { AntiAliasing.Msaa2 => 2, AntiAliasing.Msaa4 => 4, AntiAliasing.Msaa8 => 8, _ => 1 };
            _clone.supportsHDR = g.Hdr;
            int res = g.Shadows switch { ShadowQuality.Low => 1024, ShadowQuality.Medium => 2048, ShadowQuality.High => 2048, ShadowQuality.Ultra => 4096, _ => 512 };
            _clone.mainLightShadowmapResolution = res;
            _clone.additionalLightsShadowmapResolution = res;
            // shortcut: toggles the shared renderer asset's SSAO feature (restored in OnDestroy); clone the renderer data
            // too if a second renderer ever needs a different AO state.
            if (_ssao != null) _ssao.SetActive(g.AmbientOcclusion && _ssaoWasActive);
        }

        static string UpscalerId(Upscaler u) => u switch { Upscaler.Fsr1 => "amd.fsr1", Upscaler.Stp => "unity.stp", _ => "unity.bilinear" };

        /// <summary>Whether the running pipeline offers <paramref name="u"/> (bilinear always works).</summary>
        public static bool UpscalerAvailable(Upscaler u)
        {
            if (u == Upscaler.Bilinear) return true;
            var urp = RenderPipelineManager.currentPipeline as UniversalRenderPipeline;
            if (urp == null) return false;
            string id = UpscalerId(u);
            foreach (var available in urp.availableUpscalerIds) if (available == id) return true;
            return false;
        }

        static ScriptableRendererFeature FindSsao(UniversalRenderPipelineAsset asset)
        {
            foreach (var data in asset.rendererDataList)
            {
                if (data == null) continue;
                foreach (var f in data.rendererFeatures)
                    if (f is ScreenSpaceAmbientOcclusion) return f;
            }
            return null;
        }

        void ApplyVolume(G.GraphicsSection g)
        {
            if (_profile == null)
            {
                _profile = ScriptableObject.CreateInstance<VolumeProfile>();
                _bloom = _profile.Add<Bloom>(); _motionBlur = _profile.Add<MotionBlur>(); _dof = _profile.Add<DepthOfField>();
                _grain = _profile.Add<FilmGrain>(); _vignette = _profile.Add<Vignette>(); _gamma = _profile.Add<LiftGammaGain>();
                _shadows = _profile.Add<ShadowsVolumeOverride>();
                _fringe = _profile.Add<ChromaticAberration>();
                _grade = _profile.Add<ColorAdjustments>();
                _split = _profile.Add<SplitToning>();
                var go = new GameObject("Settings Volume");
                go.transform.SetParent(transform, false);
                var volume = go.AddComponent<Volume>();
                volume.isGlobal = true;
                volume.priority = 1000f; // over every scene volume
                volume.sharedProfile = _profile;
            }
            _bloom.intensity.Override(g.Bloom ? .19f : 0f);
            _bloom.threshold.Override(1.08f);
            _bloom.scatter.Override(.54f);
            ForceOff(_dof.mode, !g.DepthOfField, DepthOfFieldMode.Off);
            _grain.intensity.Override(g.FilmGrain && !S.Accessibility.ReduceFlicker ? .105f : 0f);
            _grain.response.Override(.84f);
            _vignette.intensity.Override(g.Vignette ? .155f : 0f);
            _vignette.smoothness.Override(.42f);
            _motionBlur.intensity.Override(g.MotionBlur ? MotionBlurOn : 0f);
            ForceOff(_gamma.gamma, g.Brightness != 0, new Vector4(1f, 1f, 1f, g.Brightness / 100f));

            var (distance, cascades) = g.Shadows switch
            {
                ShadowQuality.Low => (40f, 1),
                ShadowQuality.Medium => (70f, 2),
                ShadowQuality.High => (120f, 3),
                ShadowQuality.Ultra => (180f, 4),
                _ => (0f, 1), // URP draws no shadows at distance 0
            };
            _shadows.maxShadowDistance.Override(distance);
            _shadows.cascadeCount.Override(cascades);
        }

        static void ForceOff<T>(VolumeParameter<T> p, bool force, T value)
        {
            if (force) p.Override(value);
            else p.overrideState = false;
        }

        static float LodBias(ViewDistance v) => v switch { ViewDistance.Low => 0.7f, ViewDistance.Medium => 1f, ViewDistance.High => 1.5f, _ => 2f };
        public static float Grass(ViewDistance v) => v switch { ViewDistance.Low => .35f, ViewDistance.Medium => .65f, _ => 1f };
        static float FarClip(ViewDistance v) => v switch { ViewDistance.Low => 300f, ViewDistance.Medium => 600f, ViewDistance.High => 1000f, _ => 1500f };

        void ApplyCameras()
        {
            if (_settings == null) return;
            var g = S.Graphics;
            float far = FarClip(g.ViewDistance);
            var aa = g.AntiAliasing switch
            {
                AntiAliasing.Fxaa => AntialiasingMode.FastApproximateAntialiasing,
                AntiAliasing.Smaa => AntialiasingMode.SubpixelMorphologicalAntiAliasing,
                AntiAliasing.Taa => AntialiasingMode.TemporalAntiAliasing,
                _ => AntialiasingMode.None, // off, or MSAA (set on the pipeline)
            };
            foreach (var cam in FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                cam.farClipPlane = far;
                cam.allowHDR = g.Hdr;
                cam.allowMSAA = true;
                var data = cam.GetUniversalAdditionalCameraData();
                data.antialiasing = aa;
                if (cam.CompareTag("MainCamera")) data.renderPostProcessing = true;
            }
            // the asset's soft-shadow switch is editor-only; the per-light one is public
            foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (light.shadows == LightShadows.None) continue;
                light.shadows = g.Shadows <= ShadowQuality.Low ? LightShadows.Hard : LightShadows.Soft;
                if (light.TryGetComponent(out UniversalAdditionalLightData data))
                    data.softShadowQuality = g.Shadows == ShadowQuality.Ultra ? SoftShadowQuality.High : SoftShadowQuality.UsePipelineSettings;
            }

            // Every lens moves by the player's FOV offset from the default, so a lock-on or cutscene lens keeps its
            // relative zoom.
            float offset = g.FieldOfView - G.DefaultFov;
            foreach (var vcam in FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include))
            {
                if (!_authoredFov.TryGetValue(vcam, out float authored)) _authoredFov[vcam] = authored = vcam.Lens.FieldOfView;
                vcam.Lens.FieldOfView = Mathf.Clamp(authored + offset, 1f, 179f);
                vcam.Lens.FarClipPlane = far;
            }
        }

        // ---- other sections ----

        void ApplyAudio()
        {
            var a = S.Audio;
            if (Services.TryGet(out AudioVolumes volumes))
            {
                volumes.SetAll(a);
                volumes.Muted = !Application.isFocused && a.MuteUnfocused;
            }
            var config = AudioSettings.GetConfiguration();
            var speakers = a.Mono ? AudioSpeakerMode.Mono : _speakersBefore;
            if (config.speakerMode != speakers)
            {
                config.speakerMode = speakers;
                AudioSettings.Reset(config); // stops playing sounds: only on a real change
            }
        }

        void ApplyGameplay()
        {
            if (_settings == null) return;
            var p = S.Gameplay;
            foreach (var reader in FindObjectsByType<PlayerInputReader>(FindObjectsInactive.Include))
            {
                reader.MouseScale = new Vector2(p.MouseSensX, p.MouseSensY);
                reader.StickScale = new Vector2(p.StickSensX, p.StickSensY);
                reader.Block = p.Block; reader.Sprint = p.Sprint; reader.Crouch = p.Crouch; reader.LockOn = p.LockOn;
            }
            foreach (var cam in FindObjectsByType<PlayerCamera>(FindObjectsInactive.Include))
            {
                cam.InvertY = p.InvertY;
                cam.RecenterAfter = p.Recentre ? RecenterSeconds : float.PositiveInfinity;
            }
            foreach (var runner in FindObjectsByType<DialogueRunner>(FindObjectsInactive.Include))
                runner.UntimedChoices = p.UntimedChoices;

            // Mid-run difficulty (tech 5.18) acts only when the player changes it here (a new game sets the run's own):
            // only lowered, never to or from Valhalla; screens offer only those.
            bool picked = _difficultySeen.HasValue && _difficultySeen != p.Difficulty;
            _difficultySeen = p.Difficulty;
            if (picked && Services.TryGet(out StoryService story) && story.State.Context.TryGetValue("difficulty", out var word))
            {
                Difficulty now;
                try { now = CombatTables.ParseDifficulty(word); }
                catch (ArgumentException) { now = Difficulty.Warrior; }
                if (now != p.Difficulty && SettingsRules.CanChangeDifficulty(now, p.Difficulty))
                {
                    story.State.Context["difficulty"] = p.Difficulty.ToString().ToLowerInvariant();
                    foreach (var c in FindObjectsByType<Combatant>(FindObjectsInactive.Include)) c.Difficulty = p.Difficulty;
                }
            }
        }

        void ApplyControls()
        {
            if (Controls == null) return;
            Controls.RemoveAllBindingOverrides();
            string json = S.Controls.Bindings;
            if (string.IsNullOrEmpty(json)) return;
            try { Controls.LoadBindingOverridesFromJson(json); }
            catch (Exception e) { Debug.LogWarning("[Settings] binding overrides unreadable, using defaults: " + e.Message); }
        }

        void ApplyAccessibility()
        {
            var x = S.Accessibility;
            if (Services.TryGet(out HitStopService hitStop)) hitStop.ShakeScale = x.CameraShake / 100f;
            // a smaller reference resolution draws everything larger under ScaleWithScreenSize
            if (Panel != null)
                Panel.referenceResolution = new Vector2Int(Mathf.RoundToInt(PanelReference.x * 100f / x.UiScale),
                    Mathf.RoundToInt(PanelReference.y * 100f / x.UiScale));
        }
    }
}
