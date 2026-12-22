Shader "Wolf/Tallow"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Flame { float4 pos:SV_POSITION; half height:TEXCOORD0; half fog:TEXCOORD1; };
            Flame vert(float4 vertex:POSITION,float2 uv:TEXCOORD0)
            {
                Flame o;
                float3 p=TransformObjectToWorld(vertex.xyz);
                float phase=_Time.y*7+p.x*8+p.z*5;
                // The flame occupies the fourth row of the feast texture.
                float h=saturate((4*uv.y-3.035)/.93);
                float gust=sin(phase)+.42*sin(2.37*phase);
                p.xy+=float2(.009,.006)*gust*h*h;
                o.height=h;
                o.pos=TransformWorldToHClip(p);
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(Flame i):SV_Target
            {
                half h=i.height;
                half3 color=lerp(half3(2.1,1.28,.42),half3(1.4,.24,.023),h*h);
                return half4(MixFog(color,i.fog),.93-.61*pow(h,5));
            }
            ENDHLSL
        }
    }
}