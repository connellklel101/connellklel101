Shader "Wolf/Bent Grass"
{
    Properties { _Frost("Frost",Range(0,1))=0 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Frost;
            CBUFFER_END
            struct Pixel {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 tint:TEXCOORD1;float fog:TEXCOORD2;float seed:TEXCOORD3;};
            Pixel vert(float4 pos:POSITION,float2 uv:TEXCOORD0)
            {
                Pixel o;
                float3 p=TransformObjectToWorld(pos.xyz);
                float phase=dot(p.xz,float2(.79,.27));
                float gust=sin(phase+1.84*_Time.y)+.45*sin(2.12*phase+2.61*_Time.y);
                p.xz+=float2(.068,.026)*gust*uv.y*(1-.61*_Frost);
                float dry=.5+.24*sin(.86*p.x+.29*p.z)+.23*cos(.92*p.z-.14*p.x);
                o.tint=lerp(float3(.038,.069,.021),float3(.22,.167,.064),dry);
                o.tint=lerp(o.tint,lerp(float3(.109,.068,.041),float3(.36,.241,.113),dry),_Frost);
                o.p=TransformWorldToHClip(p);
                o.fog=ComputeFogFactor(o.p.z);
                o.seed=phase;
                o.uv=uv;
                return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float h=i.uv.y;
                float u=i.uv.x;
                // Fan outward and split adjacent blade tips as the gust passes.
                float bend=sin(u*23+i.seed*5)*.42+cos(u*54-i.seed)*.17;
                float x=u*8+(.5-u)*h*3.24+h*(bend+.48*h*sin(i.seed*3));
                float id=floor(x);
                float tip=.5+.49*frac(id*.617+sin(i.seed)*.27);
                float width=.235*(1-smoothstep(.02,tip,h));
                clip(min(tip-h,width-abs(frac(x)-.5)));
                float lum=.33+.87*h+.18*sin(id*5.2+i.seed);
                float vein=1-smoothstep(0,.055+fwidth(x),abs(frac(x)-.5));
                lum*=1+.13*vein-.17*smoothstep(.1,.23,abs(frac(x)-.5));
                half frost=_Frost*smoothstep(tip-.23,tip,h)*(.42+.27*cos(id+i.seed));
                half3 blade=lerp(i.tint*lum,half3(.68,.69,.72),frost);
                blade=lerp(blade,half3(.47,.45,.44),_Frost*(1-smoothstep(.025,.38,h))*.63);
                return half4(MixFog(blade,i.fog),1);
            }
            ENDHLSL
        }
    }
}