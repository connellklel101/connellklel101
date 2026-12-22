Shader "Wolf/Puddle"
{
    // Standing water in a road: wet mud that fades into the ground at a ragged edge, the shallows brown,
    // the middle a mirror for the sky, the roofs and whoever walks by. uv.x runs 0 (middle) to 1 (the mud's end).
    Properties
    {
        _BaseMap("Mud",2D)="white"{}
        [Normal] _BumpMap("Mud normal",2D)="bump"{}
        [Normal] _Ripple("Wind on the water",2D)="bump"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-60" }
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "../Title/SeaMirror.hlsl"
            #include "NorthSky.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_Ripple); SAMPLER(sampler_Ripple);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
            CBUFFER_END
            struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; float2 rim:TEXCOORD1; float fog:TEXCOORD2; };
            Pixel vert(float4 p:POSITION,float2 uv:TEXCOORD0)
            {
                Pixel o; o.pos=TransformObjectToWorld(p.xyz); o.p=TransformWorldToHClip(o.pos); o.rim=uv; o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float2 xz=i.pos.xz;
                float3 mud=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,xz*.512).rgb;
                float broad=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,xz*.137+i.rim.y).g-SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,float2(.5,.5),12).g;
                float fine=mud.g-SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,float2(.5,.5),12).g;
                // Water finds the low places: the mud's own light and dark carry both edges in and out.
                float r=i.rim.x+clamp(broad*1.5,-.12,.12)+clamp(fine*.9,-.07,.07);
                float alpha=1-smoothstep(.80,1,r);
                float depth=1-smoothstep(.40,.54,r);
                if(alpha<=.004)discard;
                float3 v=GetWorldSpaceNormalizeViewDir(i.pos);
                float2 dent=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,xz*.512)).xy;
                float2 wind=UnpackNormal(SAMPLE_TEXTURE2D(_Ripple,sampler_Ripple,xz*.61+float2(.023,-.016)*_Time.y)).xy
                           +UnpackNormal(SAMPLE_TEXTURE2D(_Ripple,sampler_Ripple,xz.yx*.93-float2(.017,.021)*_Time.y)).xy;
                float3 n=normalize(float3(lerp(dent*.8,wind*.012,depth),1).xzy);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                float3 lit=sun.color*sun.shadowAttenuation*saturate(dot(n,sun.direction))+SampleSH(n);
                float3 h=normalize(v+sun.direction);
                float3 gleam=sun.color*sun.shadowAttenuation*pow(saturate(dot(n,h)),lerp(70,900,depth))*lerp(.16,2.2,depth);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0; inputData.positionWS=i.pos; inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l=GetAdditionalLight(lightIndex,i.pos);
                    lit+=l.color*l.distanceAttenuation*saturate(dot(n,l.direction));
                    gleam+=l.color*l.distanceAttenuation*pow(saturate(dot(n,normalize(v+l.direction))),lerp(50,420,depth))*lerp(.12,.9,depth);
                LIGHT_LOOP_END
                #endif
                // Wet earth is darker than dry; under water it is darker still.
                float wet=1-smoothstep(.50,.86,r);
                float3 ground=mud*_BaseColor.rgb*lerp(.72,.40,wet)*lerp(1,.62,depth)*lit;
                float fresnel=.03+.90*pow(1-saturate(dot(n,v)),4.2);
                float3 ray=reflect(-v,n); ray.y=abs(ray.y);
                float day=SkyDay();
                float3 sky=SkyAir(ray,day);
                float shine=max(depth,.16*wet);
                if(depth>.02 && fresnel>.05)
                {
                    float3 up=reflect(-v,normalize(float3(n.x*.5,1,n.z*.5))); up.y=max(up.y,.02);
                    float4 seen=Mirror(i.pos+float3(0,.02,0),normalize(up),.5);
                    sky=lerp(sky,seen.rgb,seen.a*.92);
                }
                float3 color=lerp(ground,sky*.92,fresnel*shine)+gleam;
                return half4(MixFog(color,i.fog),alpha);
            }
            ENDHLSL
        }
    }
}
