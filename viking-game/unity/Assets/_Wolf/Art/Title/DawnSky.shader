Shader "Wolf/Dawn Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SeaSky.hlsl"
            struct Sky { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            Sky vert(float4 p:POSITION) { Sky o; o.pos=TransformObjectToHClip(p.xyz); o.ray=p.xyz; return o; }
            half4 frag(Sky i):SV_Target { return half4(DawnSky(normalize(i.ray),1),1); }
            ENDHLSL
        }
    }
}
