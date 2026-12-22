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

        void Update()
        {
            float t=Time.time;
            for(int i=0;i<Fires.Length;i++)
            {
                var light=Fires[i];
                if(!light || !light.isActiveAndEnabled) continue;
                light.intensity=_strength[i]*(.87f+.25f*Mathf.PerlinNoise(i*3.9f,t*8)+.047f*Mathf.Sin(23*t+i));
            }
        }
    }
}
