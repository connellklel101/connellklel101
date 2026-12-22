#ifndef WOLF_SEA_MIRROR
#define WOLF_SEA_MIRROR
// What the water mirrors of the scene itself. Needs URP's depth and opaque textures declared before it.
// The ship's own reflection, found by walking the mirrored ray through the depth buffer.
float4 Mirror(float3 from,float3 ray,float noise)
{
    float reach=.10+.12*noise;
    [loop] for(int i=0;i<22;i++)
    {
        float3 at=from+ray*reach;
        float4 clip=TransformWorldToHClip(at);
        if(clip.w<=.1) return 0;
        float2 uv=clip.xy/clip.w*float2(.5,_ProjectionParams.x*.5)+.5;
        if(any(uv<=0)||any(uv>=1)) return 0;
        float scene=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
        float behind=clip.w-scene;
        if(behind>.02 && behind<.35+reach*.16)
        {
            float2 e=min(uv,1-uv);
            float2 px=_ScreenSize.zw*(2+reach);
            float3 seen=(SampleSceneColor(uv)*2+SampleSceneColor(uv+px*float2(1,.4))+SampleSceneColor(uv-px*float2(1,.4))+SampleSceneColor(uv+px*float2(-.4,1))+SampleSceneColor(uv-px*float2(-.4,1)))/6;
            return float4(seen,smoothstep(0,.07,min(e.x,e.y))*smoothstep(22,9,reach));
        }
        reach=reach*1.27+.05;
        if(reach>24) return 0;
    }
    return 0;
}
#endif
