#ifndef WOLF_SEA_SKY
#define WOLF_SEA_SKY
// The dawn sky, shared by the sky dome and the sea's reflection so the two always agree. The Title Voyage sets the globals.
float4 _SeaSun;         // toward the sun
float4 _SeaSunColor;
TEXTURE2D(_SeaClouds); SAMPLER(sampler_SeaClouds);

float3 DawnAir(float3 d)
{
    float h=saturate(d.y);
    float toSun=saturate(dot(normalize(d.xz+1e-5),normalize(_SeaSun.xz))*.5+.5);
    float3 horizon=lerp(float3(.33,.40,.50),float3(1.06,.58,.29),pow(toSun,1.75));
    float3 middle=lerp(float3(.20,.31,.45),float3(.56,.48,.45),toSun*toSun);
    float3 zenith=float3(.060,.145,.27);
    float3 sky=lerp(horizon,middle,smoothstep(0,.23,h));
    sky=lerp(sky,zenith,smoothstep(.10,.80,h));
    float c=saturate(dot(d,_SeaSun.xyz));
    return sky+_SeaSunColor.rgb*(.16*pow(c,9)+.34*pow(c,90));
}

float CloudField(float2 uv)
{
    float big=SAMPLE_TEXTURE2D_LOD(_SeaClouds,sampler_SeaClouds,uv,0).r;
    float fine=SAMPLE_TEXTURE2D_LOD(_SeaClouds,sampler_SeaClouds,uv*3.1+.37,0).g;
    return big*.76+fine*.24;
}

float3 DawnSky(float3 d,float disc)
{
    float3 sky=DawnAir(d);
    float h=max(d.y,0);
    float2 uv=d.xz/(h+.10)*.052+float2(.0011,.0006)*_Time.y;
    float2 toward=normalize(_SeaSun.xz)*.014;
    float body=CloudField(uv);
    float veil=smoothstep(.43,.70,body)*smoothstep(.015,.16,d.y);
    float lit=saturate((body-CloudField(uv+toward))*5.5+.42);   // thin toward the sun: that edge glows
    float c=saturate(dot(d,_SeaSun.xyz));
    float3 belly=lerp(float3(.24,.27,.35),float3(.47,.33,.31),c);
    float3 rim=lerp(float3(.72,.58,.55),float3(1.75,.94,.44),pow(c,2.2));
    float3 cloud=lerp(belly,rim,lit*lit);
    sky=lerp(sky,cloud,veil*.88);
    float edge=dot(d,_SeaSun.xyz);
    sky+=disc*_SeaSunColor.rgb*14*smoothstep(.99985,.99993,edge)*(1-veil*.85);
    return sky;
}
#endif
