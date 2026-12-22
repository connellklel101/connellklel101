using UnityEngine;

namespace Wolf.World
{
    public sealed class Firelight : MonoBehaviour
    {
        public Light[] Fires;
        float[] _strength;

        void Awake()
        {
            _strength=new float[Fires.Length];
            for(int i=0;i<Fires.Length;i++) _strength[i]=Fires[i].intensity;
        }

        /// <summary>The player asked for less flicker.</summary>
        internal static bool Calm => Core.Services.TryGet(out Core.SettingsService s) && s.Current.Accessibility.ReduceFlicker;

        void Update()
        {
            float t=Time.time,sway=Calm?.2f:1;
            for(int i=0;i<Fires.Length;i++)
            {
                var light=Fires[i];
                if(!light || !light.isActiveAndEnabled) continue;
                light.intensity=_strength[i]*(1+sway*(.25f*Mathf.PerlinNoise(i*3.9f,t*(4+4*sway))-.13f+.047f*Mathf.Sin(23*t+i)));
            }
        }
    }
}
