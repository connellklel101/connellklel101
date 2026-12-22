Shader "Wolf/Knife Aim"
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Pixel { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; float3 view:TEXCOORD1; };
            Pixel vert(float4 p:POSITION,float3 normal:NORMAL)
            {
                Pixel o;
                o.pos=TransformObjectToHClip(p.xyz);
                o.normal=TransformObjectToWorldNormal(normal);
                o.view=GetWorldSpaceViewDir(TransformObjectToWorld(p.xyz));
                return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float facing=saturate(dot(normalize(i.view),normalize(i.normal)));
                float r=sqrt(1-facing*facing);
                float aa=max(.015,fwidth(r)*.45);
                float ring=1-smoothstep(.105-aa,.105+aa,abs(r-.72));
                float centre=1-smoothstep(.16-aa,.16+aa,r);
                float opacity=max(smoothstep(.43-aa,.43+aa,r),1-smoothstep(.3-aa,.3+aa,r));
                return half4(lerp(half3(.016,.009,.005),half3(1,.92,.57),max(ring,centre)),opacity);
            }
            ENDHLSL
        }
    }
}