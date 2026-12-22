using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace Wolf.Cinematics
{
    /// <summary>
    /// One cutscene (tech 5.8): an ordered list of Timeline parts (a choice splits a cutscene into parts, never a
    /// branch inside a Timeline). Until the layout artist builds its Timelines, a part without one plays the
    /// prototype's shot list as timed captions over a slow camera move (the ported stubs, 6.3).
    /// </summary>
    [CreateAssetMenu(menuName = "Wolf/Cutscene Def", fileName = "cs_new")]
    public sealed class CutsceneDef : ScriptableObject
    {
        public string Id = "";
        public string Sequence = "";
        public List<Part> Parts = new List<Part> { new Part() };
        public List<Shot> Shots = new List<Shot>();

        [Serializable]
        public sealed class Part
        {
            public string Name = "a";
            public TimelineAsset Timeline;
        }

        /// <summary>A prototype shot: caption, backdrop id and a camera move word (drift, panLeft, zoomIn ...).</summary>
        [Serializable]
        public sealed class Shot
        {
            public string Caption = "", Speaker = "";
            public bool HasDialogue => !string.IsNullOrWhiteSpace(Speaker) && Speaker != "narrator"
                && !string.IsNullOrWhiteSpace(Caption);
            public float MinimumSeconds;
            public string Backdrop = "";
            public string Camera = "drift";
            public string Ambient = "", Sfx = "", Fx = "", Fade = "";
        }

        public Part PartNamed(string name)
        {
            if (string.IsNullOrEmpty(name)) return Parts.Count > 0 ? Parts[0] : null;
            foreach (var p in Parts) if (p.Name == name) return p;
            return null;
        }

        /// <summary>Reading time for a placeholder caption: 3 s, plus a second for every 3 words past 9.</summary>
        public static float ShotSeconds(Shot s)
        {
            int words = !s.HasDialogue ? 0 : s.Caption.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
            return Mathf.Max(s.MinimumSeconds, Mathf.Max(3f, words / 3f));
        }
    }
}
