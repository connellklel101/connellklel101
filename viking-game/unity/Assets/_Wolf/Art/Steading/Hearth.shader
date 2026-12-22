Shader "Wolf/Hearth"
{
    Properties { _Noise("Curl, threads, sway",2D)="gray"{} _Power("Brightness",Float)=1 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"}
        Blend One OneMinusSrcAlpha
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise);
            CBUFFER_START(UnityPerMaterial)
                float _Power;
            CBUFFER_END
            struct Vertex {float4 position:POSITION; float4 color:COLOR; float4 uv:TEXCOORD0;};   // zw: age, a number of its own
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float4 uv:TEXCOORD0; float fog:TEXCOORD1;};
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
                float age=i.uv.z,own=i.uv.w,h=i.uv.y,t=_Time.y;
                float2 q=float2(i.uv.x*2-1,h);
                // One tongue: the sway grows with height, the threads tear holes in it, and age eats it from the top down.
                float3 slow=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,float2(q.x*.10+own*7.3,h*.24-t*.50+own*3.1)).rgb;
                q.x+=((slow.r-.5)*1.25+(slow.b-.5)*.7)*smoothstep(.02,.85,h);
                float3 fast=SAMPLE_TEXTURE2D(_Noise,sampler_Noise,float2(q.x*.23+own*11.7,h*.30-t*.86+slow.b*.12)).rgb;
                float wide=.58*(.55+.45*smoothstep(0,.22,h))*pow(saturate(1-h),.72)+.012;
                float body=1-abs(q.x)/wide;
                float eaten=(1-fast.g)*(.16+.62*h)+(1-fast.r)*(.10+.46*h)+saturate(age*1.5-.55)*(.35+.9*h)+.7*saturate(1-age*8)+(1-smoothstep(0,.24,h))*(.18+.75*(1-slow.b));
                float thick=saturate((body*1.16-eaten)*1.35);
                float heat=thick*(1.12-.62*h)*lerp(1,.62,age);
                float scene=LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.pos)),_ZBufferParams),eye=i.pos.w;
                float edge=saturate((scene-eye)*7)*smoothstep(.12,.5,eye)*i.color.a*smoothstep(0,.12,h);
                half3 light=pow(heat,half3(1.05,1.95,3.7))*half3(3.1,1.75,.92)*_Power*i.color.rgb;
                light+=half3(.01,.025,.07)*saturate(body)*saturate(1-h*5)*(1-thick);
                light*=edge;
                half a=pow(thick,.5)*edge*.74;
                return half4(MixFogColor(light,unity_FogColor.rgb*a,i.fog),a);
            }
            ENDHLSL
        }
    }
}
