Shader "Wolf/Spark"
{
    Properties { _Power("Brightness",Float)=6 _Flat("A ribbon, brightest near its far edge",Range(0,1))=0 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent"}
        Blend One One
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Power,_Flat;
            CBUFFER_END
            struct Vertex {float4 position:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0;};
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0;};
            Render vert(Vertex v)
            {
                Render o;
                o.pos=TransformObjectToHClip(v.position.xyz);
                o.color=v.color;
                o.uv=v.uv*2-1;
                return o;
            }
            half4 frag(Render i):SV_Target
            {
                half r=saturate(1-dot(i.uv,i.uv));
                half across=i.uv.y*.5+.5,ribbon=across*across*smoothstep(1,.72,across);
                half core=r*r*r;
                half3 c=i.color.rgb*lerp(core+core*core*core*1.5,ribbon,_Flat)*i.color.a*_Power;
                return half4(c*smoothstep(.15,.6,i.pos.w),0);
            }
            ENDHLSL
        }
    }
}
