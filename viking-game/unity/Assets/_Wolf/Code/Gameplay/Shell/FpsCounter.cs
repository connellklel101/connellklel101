using System;
using UnityEngine;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Settings;

namespace Wolf.Shell
{
    /// <summary>Frames a second in a screen corner while the Graphics setting asks for it (tech 5.17).</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class FpsCounter : MonoBehaviour
    {
        const float Every = 0.5f;

        Label _label;
        IDisposable _sub;
        bool _on;
        int _frames;
        float _since;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore; // drawn over every menu: must never take their pointer
            _label = root.Q<Label>("fps");
            _sub = Services.Events.Subscribe<SettingsChanged>(OnChanged);
            Refresh();
        }

        void OnDisable()
        {
            _sub?.Dispose();
            _sub = null;
        }

        void OnChanged(in SettingsChanged e)
        {
            if (e.Section == GameSettings.GraphicsKey) Refresh();
        }

        void Refresh()
        {
            _on = _label != null && Services.TryGet(out SettingsService s) && s.Current.Graphics.FpsCounter;
            _label?.EnableInClassList("wolf-hidden", !_on);
            _frames = 0;
            _since = 0f;
        }

        void Update()
        {
            if (!_on) return;
            _frames++;
            _since += Time.unscaledDeltaTime;
            if (_since < Every) return;
            _label.text = Mathf.RoundToInt(_frames / _since) + " FPS";
            _frames = 0;
            _since = 0f;
        }
    }
}
