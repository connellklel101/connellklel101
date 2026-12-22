Shader "Wolf/Drift"
{
    // Snowflakes, rain, motes and drops: small things lit by the sky and the sun, going out of focus beside the lens.
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_vertex _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            // The roofs under this sky (World.Roofs): middle and half size on the ground; the eaves' height and the pitch above them.
            float4 _Roof[16],_Eaves[16];
            float _Roofs;
            bool Indoors(float3 at)
            {
                for(int i=0;i<(int)_Roofs;i++)
                {
                    float2 off=_Roof[i].zw-abs(at.xz-_Roof[i].xy);
                    if(min(off.x,off.y)>0 && at.y<_Eaves[i].x+off.x*_Eaves[i].y) return true;
                }
                return false;
            }
            struct Vertex {float4 position:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0;};
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float3 uv:TEXCOORD0; float fog:TEXCOORD1;};
            Render vert(Vertex v)
            {
                Render o;
                float3 at=TransformObjectToWorld(v.position.xyz);
                o.pos=TransformWorldToHClip(at);
                Light sun=GetMainLight(TransformWorldToShadowCoord(at));
                float through=dot(normalize(at-_WorldSpaceCameraPos),sun.direction);
                half3 light=SampleSH(half3(0,1,0))+sun.color*sun.shadowAttenuation*(.42+.9*pow(saturate(through),8));
                o.color=half4(v.color.rgb*light,v.color.a*smoothstep(.25,.9,o.pos.w));
                o.uv=float3(v.uv*2-1,smoothstep(2.4,.7,o.pos.w));
                o.fog=ComputeFogFactor(o.pos.z);
                if(Indoors(at)) o.pos=asfloat(0x7fc00000u);   // not a number: the flake is not drawn
                return o;
            }
            half4 frag(Render i):SV_Target
            {
                float2 p=i.uv.xy;
                float r=length(p),a=atan2(p.y,p.x);
                r*=1+.06*sin(a*3+1)+.05*sin(a*5);
                half sharp=1-smoothstep(.12,.86,r),blurred=(1-smoothstep(.55,.98,r))*.34;
                return half4(MixFog(i.color.rgb,i.fog),lerp(sharp,blurred,i.uv.z)*i.color.a);
            }
            ENDHLSL
        }
    }
}
