Shader "Wolf/Frost"
{
    Properties
    {
        _BaseMap("Surface",2D)="white"{}
        _BumpMap("Normal",2D)="bump"{}
        _BaseColor("Color",Color)=(1,1,1,1)
        _Snow("Rime",2D)="white"{}
        _Cutoff("Cutoff",Range(0,1))=0
        _Cull("Cull",Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Pass
        {
            Cull Off
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_Snow); SAMPLER(sampler_Snow);
            CBUFFER_START(UnityPerMaterial)
                float _Cutoff;
            CBUFFER_END
            struct Vertex { float4 p:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; float3 n:TEXCOORD1; float4 t:TEXCOORD2; float2 uv:TEXCOORD3; float fog:TEXCOORD4; };
            Pixel vert(Vertex v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Pixel o;
                o.pos=TransformObjectToWorld(v.p.xyz);
                o.p=TransformWorldToHClip(o.pos);
                o.n=TransformObjectToWorldNormal(v.n);
                o.t=float4(TransformObjectToWorldDir(v.t.xyz),v.t.w*GetOddNegativeScale());
                o.uv=v.uv;
                o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            half4 frag(Pixel i, FRONT_FACE_TYPE front:FRONT_FACE_SEMANTIC):SV_Target
            {
                half4 base=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
                clip(base.a-_Cutoff);
                float3 tn=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv));
                float3 normal=normalize(i.n);
                float3 n=normalize(normal*tn.z+i.t.xyz*tn.x+cross(normal,i.t.xyz)*i.t.w*tn.y);
                float3 snow=SAMPLE_TEXTURE2D(_Snow,sampler_Snow,i.pos.xz*.58+i.pos.y*.21).rgb;
                float layer=smoothstep(.16,.56,normal.y*.72+n.y*.28+(snow.r-.6)*.7);
                float ice=SAMPLE_TEXTURE2D(_Snow,sampler_Snow,i.pos.zx*3.1+i.pos.y*.75).g;
                snow*=.88+.19*ice;
                layer=saturate(layer+(ice-.6)*layer*(1-layer));
                // Winter stone and needle are greyer than summer's, and the snow on them is the snow they stand in.
                base.rgb=lerp(base.rgb,dot(base.rgb,float3(.3,.55,.15))*float3(.94,.98,1),.45);
                float3 lying=lerp(float3(.44,.52,.64),float3(.735,.755,.775),saturate(snow.g*1.15));
                float3 albedo=lerp(base.rgb,lying,layer);
                n*=IS_FRONT_VFACE(front,1,-1);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                float3 lit=SampleSH(n)+sun.color*sun.shadowAttenuation*saturate(dot(n,sun.direction)*.82+.18);
                return half4(MixFog(albedo*lit,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
