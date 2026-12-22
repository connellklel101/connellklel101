#ifndef WOLF_SNOW_LIE
#define WOLF_SNOW_LIE
// Lying snow, for snow itself and for whatever thaws out of it. Needs URP's LitInput and Lighting before it, and _BaseMap
// or SNOW_MAP and SNOW_BUMP naming the snow scan.
#ifndef SNOW_MAP
#define SNOW_MAP _BaseMap
#define SNOW_BUMP _BumpMap
#endif
float3 Speck(float2 c)
{
    float3 q=frac(c.xyx*float3(.1031,.1030,.0973)); q+=dot(q,q.yxz+33.33);
    return frac((q.xxy+q.yzz)*q.zyx);
}
half2 Crust(float2 uv) { return UnpackNormal(SAMPLE_TEXTURE2D(SNOW_BUMP,sampler_BumpMap,uv)).xy; }
void SnowLie(float3 p,half3 tint,half wet,inout half3 n,out half3 albedo,out half3 glow,out half open,out half heap)
{
    n=normalize(n);
    tint=lerp(dot(tint,.3333),tint,.3);   // the old tints were mixed for a flat white scan and are far too blue for this
    float3 side=abs(n);
    float2 uv=side.y>.5?p.xz:side.x>side.z?p.zy:p.xy;
    half fine=dot(SAMPLE_TEXTURE2D(SNOW_MAP,sampler_BaseMap,uv*.245).rgb,.3333);
    heap=dot(SAMPLE_TEXTURE2D(SNOW_MAP,sampler_BaseMap,uv.yx*.043+.37).rgb,.3333);
    float footprint=max(length(ddx(uv)),length(ddy(uv)));
    half near=1-smoothstep(.004,.03,footprint);
    // Wind-laid drifts, crust and grain, each fading out before it could shimmer.
    half2 tilt=Crust(uv.yx*.043+.37)*.85+Crust(uv*.245)*.50*(1-smoothstep(.05,.4,footprint))+Crust(uv*1.37)*.22*near;
    half3 t=normalize(abs(n.y)<.99?cross(n,half3(0,1,0)):half3(1,0,0)),b=cross(n,t);
    half3 flat_=n;
    n=normalize(n+(side.y>.5?half3(tilt.x,0,tilt.y):t*tilt.x+b*tilt.y));
    open=saturate(.5+(dot(n,flat_)-.90)*5);
    albedo=tint*lerp(half3(.50,.56,.635),half3(.745,.76,.775),saturate((fine*.62+heap*.52)*.75+open*.35));
    Light sun=GetMainLight(TransformWorldToShadowCoord(p));
    float3 v=GetWorldSpaceNormalizeViewDir(p);
    // Light carried on inside the snow: the shaded side of a drift is blue and never black.
    half wrap=saturate(.38-abs(dot(n,sun.direction)-.05))*sun.shadowAttenuation;
    glow=albedo*sun.color*wrap*half3(.12,.165,.225);
    // Single crystals that catch the sun, a new few with every step.
    float2 cell=uv*165; float3 r=Speck(floor(cell));
    half3 facet=normalize(half3(r.x-.5,.42,r.y-.5));
    half flash=pow(saturate(dot(facet,normalize(sun.direction+v))),420)*step(.55,r.z);
    flash*=1-smoothstep(.10,.42,length(frac(cell)-.5));
    glow+=flash*(1-smoothstep(.0012,.006,footprint))*7*sun.color*sun.shadowAttenuation*(1-wet*.6);
}
#endif
