using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>The combat sounds (ElevenLabs takes in Audio/Combat), loaded from Resources/CombatSoundSet.</summary>
    [CreateAssetMenu(menuName = "Wolf/Combat Sound Set")]
    public sealed class CombatSoundSet : ScriptableObject
    {
        public AudioClip SwingLight, SwingHeavy, Clash, Parry, ShieldBlock, FleshHit, ShieldBreak, Kick, Dodge, BodyFall;
        [Range(0f, 0.3f)] public float PitchJitter = 0.08f;
    }
}
