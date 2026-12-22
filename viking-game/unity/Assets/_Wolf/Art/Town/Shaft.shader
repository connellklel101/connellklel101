Shader "Wolf/Shaft"
{
    // Daylight falling through the smoke hole: seen only as the smoke and dust it lights.
    Properties { _Strength("Strength",Float)=.2 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent"}
        Pass
        {
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) float _Strength; CBUFFER_END
            struct A { float3 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct Pixel { float4 h:SV_POSITION; float3 pos:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; };
            Pixel vert(A i) { Pixel o; o.pos=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.pos); o.n=TransformObjectToWorldNormal(i.n); o.uv=i.uv; return o; }
            half4 frag(Pixel i):SV_Target
            {
                float3 v=GetWorldSpaceNormalizeViewDir(i.pos); half edge=pow(saturate(abs(dot(normalize(i.n),v))),2.2);
                float t=_Time.y; half smoke=.62+.24*sin(i.pos.x*3.1+i.pos.y*1.3-t*.31+sin(i.pos.z*2.7+t*.17)*1.6)+.14*sin(i.pos.z*7.3-i.pos.y*3.9+t*.43);
                half fall=smoothstep(0,.22,i.uv.y)*lerp(.55,1,i.uv.y)*smoothstep(1,.93,i.uv.y); half close=saturate(distance(i.pos,_WorldSpaceCameraPos)*.45-.35);
                half3 sky=max(_MainLightColor.rgb,SampleSH(float3(0,1,0))*.8); sky=lerp(sky,Luminance(sky).xxx,.62);
                return half4(sky*edge*smoke*fall*close*_Strength,0);
            }
            ENDHLSL
        }
    }
}
