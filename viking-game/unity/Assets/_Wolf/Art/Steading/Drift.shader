Shader "Wolf/Drift"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vertex {float4 position:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0;};
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float fog:TEXCOORD1;};
            Render vert(Vertex v)
            {
                Render o;
                o.pos=TransformObjectToHClip(v.position.xyz);
                o.color=v.color;
                o.uv=v.uv;
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(Render i):SV_Target
            {
                float2 p=2*i.uv-1;
                float soft=saturate(1-dot(p,p));
                return half4(MixFog(i.color.rgb,i.fog),soft*soft*i.color.a);
            }
            ENDHLSL
        }
    }
}
