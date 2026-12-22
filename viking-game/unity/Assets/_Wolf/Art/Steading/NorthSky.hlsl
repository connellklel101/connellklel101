#ifndef WOLF_NORTH_SKY
#define WOLF_NORTH_SKY
// The levels' sky, shared by the dome and the water that mirrors it. The sun or moon is the level's own light,
// and the horizon is the level's own mist, so a story that moves either moves the sky with it.
float SkyDay()
{
    float3 mist=unity_FogColor.rgb;
    return smoothstep(.025,.2,max(mist.r,mist.b));
}

float3 SkySun() { return normalize(_MainLightPosition.xyz+float3(0,1e-4,0)); }

// The light's hue alone: a story dims its lamp far more than the eye would dim the sky.
float3 SkyHue(float day)
{
    float3 c=_MainLightColor.rgb/max(max(_MainLightColor.r,max(_MainLightColor.g,_MainLightColor.b)),.001);
    return lerp(float3(.62,.78,1),lerp(c,1,.12),day);
}

float3 SkyAir(float3 d,float day)
{
    float3 mist=unity_FogColor.rgb,S=SkySun(),hue=SkyHue(day);
    float h=saturate(d.y),low=1-smoothstep(.12,.52,S.y);
    float c=saturate(dot(d,S));
    float around=dot(normalize(d.xz+1e-5),normalize(S.xz+1e-5))*.5+.5;
    float3 zenith=lerp(float3(.003,.007,.026),lerp(float3(.050,.155,.335),float3(.060,.125,.265),low),day);
    float3 middle=lerp(lerp(mist,zenith,.55),lerp(mist,float3(.30,.47,.66),.62),day);
    float3 sky=lerp(mist,middle,smoothstep(0,.24,h));
    sky=lerp(sky,zenith,smoothstep(.12,.92,h));
    // A low sun warms its own quarter of the horizon.
    sky+=hue*low*day*(.20*pow(around,5)*exp(-h*5.5));
    sky+=hue*lerp(.055*pow(c,14)+.16*pow(c,220),.10*pow(c,7)+.34*pow(c,110),day);
    return sky;
}
#endif
