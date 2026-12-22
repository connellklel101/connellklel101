Shader "Wolf/Reeds"
{
    // Bulrushes by the water. Colour is in the mesh; its uv is height up the plant and how freely it bends.
    Properties { _Dry("Autumn",Range(0,1))=0 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10"}
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Dry;
        CBUFFER_END
        struct Leaf { float4 p:POSITION; float3 n:NORMAL; half4 tint:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; half3 n:TEXCOORD1; half4 tint:TEXCOORD2; float2 uv:TEXCOORD3; float fog:TEXCOORD4; };
        Pixel Bend(Leaf v)
        {
            Pixel o;
            UNITY_SETUP_INSTANCE_ID(v);
            o.pos=TransformObjectToWorld(v.p.xyz);
            float along=dot(o.pos.xz,float2(.79,.27)),t=_Time.y;
            float gust=sin(along*.55+1.3*t)+.5*sin(along*1.9+2.7*t)+.22*sin(along*7.1+5.9*t);
            o.pos.xz+=float2(.92,.36)*(.020+.022*gust)*v.uv.x*v.uv.x*length(unity_ObjectToWorld._12_22_32);
            o.n=TransformObjectToWorldNormal(v.n);
            // Each plant has turned by its own amount: green at the root of summer, straw by winter.
            float3 root=float3(unity_ObjectToWorld._14,unity_ObjectToWorld._24,unity_ObjectToWorld._34);
            float own=frac(sin(dot(root.xz,float2(12.99,78.23)))*4375.5);
            float turned=saturate(lerp(own*own*.62,.5+.5*own,_Dry)+v.uv.x*v.uv.x*v.uv.x*.35);
            o.tint=v.tint;
            if(v.tint.a>.1) o.tint.rgb*=lerp(float3(.115,.205,.042),float3(.47,.36,.17),turned);
            o.tint.rgb*=.8+.4*frac(own*17); o.uv=v.uv;
            o.p=TransformWorldToHClip(o.pos);
            o.fog=ComputeFogFactor(o.p.z);
            return o;
        }
        ENDHLSL
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma vertex Bend
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            half4 frag(Pixel i,bool front:SV_IsFrontFace):SV_Target
            {
                half3 n=normalize(front?i.n:-i.n),v=GetWorldSpaceNormalizeViewDir(i.pos);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                half through=saturate(-dot(n,sun.direction))*i.tint.a*(.4+.6*pow(saturate(dot(-v,sun.direction)),3));
                half lit=saturate(dot(n,sun.direction)*.8+.2);
                half shine=pow(saturate(dot(n,normalize(sun.direction+v))),24)*.10;
                half foot=lerp(.32,1,smoothstep(0,.42,i.uv.x));   // crowded and dark low down
                half3 c=i.tint.rgb*(sun.color*sun.shadowAttenuation*(lit+through)+SampleSH(normalize(n+half3(0,.7,0)))*foot)*lerp(.6,1,foot)
                    +sun.color*sun.shadowAttenuation*shine;
                return half4(MixFog(c,i.fog),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex Bend
            #pragma fragment frag
            half4 frag(Pixel i):SV_Target { return i.p.z; }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthNormals"}
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex Bend
            #pragma fragment frag
            half4 frag(Pixel i):SV_Target { return half4(normalize(i.n),0); }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            float3 _LightDirection;
            float4 vert(Leaf v):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float4 p=TransformWorldToHClip(ApplyShadowBias(Bend(v).pos,TransformObjectToWorldNormal(v.n),_LightDirection));
                return ApplyShadowClamping(p);
            }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
