Shader "Wolf/Tallow"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Flame { float4 pos:SV_POSITION; half height:TEXCOORD0; half fog:TEXCOORD1; half3 normal:TEXCOORD2; half3 view:TEXCOORD3; };
            Flame vert(float4 vertex:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                Flame o;
                float3 p=TransformObjectToWorld(vertex.xyz);
                float phase=_Time.y*7+p.x*8+p.z*5;
                // The flame occupies the fourth row of the feast texture.
                float h=saturate((4*uv.y-3.035)/.93);
                float gust=sin(phase)+.42*sin(2.37*phase);
                p.xy+=float2(.009,.006)*gust*h*h;
                o.height=h;
                o.normal=TransformObjectToWorldNormal(normal);
                o.view=GetWorldSpaceViewDir(p);
                o.pos=TransformWorldToHClip(p);
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(Flame i):SV_Target
            {
                half h=i.height;
                // How deep the eye looks through the flame: 1 on its axis, 0 at its edge.
                half deep=saturate(dot(normalize(i.normal.xz+1e-4),normalize(i.view.xz+1e-4)));
                half body=smoothstep(.12+.5*h*h,.8+.2*h,deep)*(1-smoothstep(.72,1,h));
                half core=smoothstep(.5,1,deep)*smoothstep(.08,.3,h)*(1-smoothstep(.45,.85,h));
                half3 color=lerp(half3(1.9,.62,.10),half3(3.1,1.75,.62),core);
                color=lerp(half3(.16,.24,.72),color,smoothstep(0,.2,h));   // the blue foot round the wick
                half fade=ComputeFogIntensity(i.fog);
                return half4(color*body*fade,body*(.35+.4*core)*fade);
            }
            ENDHLSL
        }
    }
}
