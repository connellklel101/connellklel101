Shader "Wolf/Horn Pane"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Pixel {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float seed:TEXCOORD1;float fog:TEXCOORD2;};
            Pixel vert(float4 pos:POSITION,float2 uv:TEXCOORD0)
            {
                Pixel o;
                float3 p=TransformObjectToWorld(pos.xyz);
                o.seed=sin(round(p.x+uv.x-.395)*17+round(p.z)*25);
                o.p=TransformWorldToHClip(p);
                o.fog=ComputeFogFactor(o.p.z);
                o.uv=uv/float2(.79,.77);
                return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float2 q=i.uv-.5;
                float t=_Time.y+i.seed*8;
                float flame=.92+.045*sin(t*4.4)+.03*sin(t*7.8);
                float edge=saturate(5*(.5-max(abs(q.x),abs(q.y))));
                float grain=.92+.055*sin(47*q.x+sin(q.y*8))+.025*sin(119*q.x+11*q.y);
                float2 d=q-float2(.21*i.seed,-.14);
                float heat=exp2(-7*dot(d,d))*flame*grain*(.32+.68*edge);
                float light=smoothstep(-.84,.54,i.seed);
                half3 color=half3(.027,.019,.012)+heat*lerp(half3(.07,.04,.02),half3(1.2,.41,.085),light);
                return half4(MixFog(color,i.fog),1);
            }
            ENDHLSL
        }
    }
}
