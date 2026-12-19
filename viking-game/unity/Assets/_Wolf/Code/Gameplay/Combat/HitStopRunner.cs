using UnityEngine;
using Wolf.Core;

namespace Wolf.Combat
{
    /// <summary>
    /// Ticks <see cref="HitStopService"/> on unscaled time and applies its global stop to <c>Time.timeScale</c>,
    /// putting back the scale it found. Spawns itself once per play session (never place one in a scene) and
    /// registers the service if the bootstrap has not.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class HitStopRunner : MonoBehaviour
    {
        HitStopService _service;
        float _restore = 1f;
        bool _applied;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Spawn()
        {
            var go = new GameObject("HitStop");
            DontDestroyOnLoad(go);
            go.AddComponent<HitStopRunner>();
        }

        void Awake()
        {
            if (!Services.TryGet(out _service)) Services.Register(_service = new HitStopService());
        }

        void LateUpdate()
        {
            if (_applied && Time.timeScale <= 0f) return; // paused mid-stop: the stop waits, so a resume to 0.05 still ends it
            _service.Tick(Time.unscaledDeltaTime);
            if (_service.Stopped && !_applied)
            {
                if (Time.timeScale <= 0f) { _service.Cancel(); return; } // paused: no stop
                _restore = Time.timeScale;
                Time.timeScale = HitStopService.StopScale;
                _applied = true;
            }
            else if (!_service.Stopped && _applied)
            {
                if (Mathf.Approximately(Time.timeScale, HitStopService.StopScale)) Time.timeScale = _restore; // a pause set meanwhile stays
                _applied = false;
            }
        }

        void OnDisable()
        {
            if (_applied && Mathf.Approximately(Time.timeScale, HitStopService.StopScale)) Time.timeScale = _restore;
            _applied = false;
        }
    }
}
