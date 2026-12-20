using System;
using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using Wolf.World;

namespace Wolf.Stealth
{
    /// <summary>
    /// A caught child taken back (act1 3): the body is held, the screen goes black with a line, halfway through the
    /// boy is put back at <c>at</c> (and <c>onBack</c> resets the scene), then the screen comes back and he moves again.
    /// Counts as retry time, never a death screen.
    /// </summary>
    sealed class Retry
    {
        MissionDirector _mission;
        TraversalController _body;
        Vector3 _at;
        Quaternion _facing;
        Action _onBack;
        float _seconds, _t;
        bool _back;

        public bool Running { get; private set; }

        public void Begin(MissionDirector mission, float seconds, Vector3 at, Quaternion facing, string line, Action onBack)
        {
            _mission = mission;
            _body = mission != null && mission.Player != null ? mission.Player.GetComponent<TraversalController>() : null;
            _seconds = Mathf.Max(0.2f, seconds);
            _at = at;
            _facing = facing;
            _onBack = onBack;
            _t = 0f;
            _back = false;
            Running = true;
            if (_body != null) _body.Locked = true;
            Services.Events.Raise(new ScreenFade(1f, Mathf.Min(0.6f, _seconds * 0.25f), line));
        }

        public void Tick(float dt)
        {
            if (!Running) return;
            _t += dt;
            if (!_back && _t >= _seconds * 0.5f)
            {
                _back = true;
                if (_mission != null) _mission.Warp(_at, _facing);
                _onBack?.Invoke();
            }
            if (_t >= _seconds) Stop();
        }

        /// <summary>Ends it now (done, or the encounter ended): the screen clears and the body is free.</summary>
        public void Stop()
        {
            if (!Running) return;
            Running = false;
            if (_body != null) _body.Locked = false;
            Services.Events.Raise(new ScreenFade(0f, 0.8f));
        }
    }
}
