using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Wolf.Combat;

namespace Wolf.EditorTools
{
    /// <summary>Makes Resources/CombatSoundSet.asset from Audio/Combat. Batch: -executeMethod Wolf.EditorTools.CombatSoundSetup.BuildBatch</summary>
    public static class CombatSoundSetup
    {
        const string Dir = "Assets/_Wolf/Audio/Combat/";
        const string AssetPath = "Assets/_Wolf/Resources/CombatSoundSet.asset";

        [MenuItem("Wolf/Audio/Build Combat Sound Set")]
        public static CombatSoundSet Build()
        {
            var set = AssetDatabase.LoadAssetAtPath<CombatSoundSet>(AssetPath);
            if (set == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
                set = ScriptableObject.CreateInstance<CombatSoundSet>();
                AssetDatabase.CreateAsset(set, AssetPath);
            }
            set.SwingLight = Clip("sfx_swing_light"); set.SwingHeavy = Clip("sfx_swing_heavy");
            set.Clash = Clip("sfx_sword_clash"); set.Parry = Clip("sfx_parry_ring");
            set.ShieldBlock = Clip("sfx_shield_block"); set.FleshHit = Clip("sfx_flesh_hit");
            set.ShieldBreak = Clip("sfx_shield_break"); set.Kick = Clip("sfx_kick_thud");
            set.Dodge = Clip("sfx_dodge"); set.BodyFall = Clip("sfx_body_fall");
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            Debug.Log("[Audio] combat sound set built");
            return set;
        }

        public static void BuildBatch()
        {
            try { Build(); EditorApplication.Exit(0); }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static AudioClip Clip(string name)
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + name + ".mp3");
            if (c == null) Debug.LogWarning("[Audio] missing " + Dir + name + ".mp3");
            return c;
        }
    }
}
