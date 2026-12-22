Shader "Wolf/Spray"
{
    Properties { _Sheet("Drops",2D)="white"{} _Density("Density",Float)=1 _Soft("Softness",Float)=.35 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+20" }
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            ZWrite Off Cull Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "SeaSky.hlsl"
            TEXTURE2D(_Sheet); SAMPLER(sampler_Sheet);
            CBUFFER_START(UnityPerMaterial)
                float _Density,_Soft;
            CBUFFER_END
            struct In { float4 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; };
            struct Pixel { float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float3 pos:TEXCOORD1; };
            Pixel vert(In v)
            {
                Pixel o; o.pos=TransformObjectToWorld(v.p.xyz); o.p=TransformWorldToHClip(o.pos); o.c=v.c; o.uv=v.uv; return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float a=SAMPLE_TEXTURE2D(_Sheet,sampler_Sheet,i.uv).r;
                float eye=LinearEyeDepth(i.p.z,_ZBufferParams);
                float scene=LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.p)),_ZBufferParams);
                a=saturate(a*_Density*i.c.a)*saturate((scene-eye)/_Soft)*smoothstep(.35,1.5,eye);
                float3 ray=normalize(i.pos-_WorldSpaceCameraPos);
                float c=dot(ray,_SeaSun.xyz);
                float g=.72, phase=(1-g*g)/pow(max(1+g*g-2*g*c,1e-3),1.5);     // drops throw sunlight forward
                float3 light=DawnAir(float3(0,1,0))*1.35+DawnAir(normalize(float3(ray.x,.2,ray.z)))*.30
                    +_SeaSunColor.rgb*(.34+.10*phase);
                return half4(light*i.c.rgb*a,a);
            }
            ENDHLSL
        }
    }
}
