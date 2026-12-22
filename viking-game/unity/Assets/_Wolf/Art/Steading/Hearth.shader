Shader "Wolf/Hearth"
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
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float fog:TEXCOORD1;float phase:TEXCOORD2;};
            Render vert(Vertex v)
            {
                Render o;
                o.pos=TransformObjectToHClip(v.position.xyz);
                o.color=v.color;
                o.uv=v.uv;
                o.fog=ComputeFogFactor(o.pos.z);
                o.phase=dot(TransformObjectToWorld(v.position.xyz),float3(4,3,5))-_Time.y*9;
                return o;
            }
            half4 frag(Render i):SV_Target
            {
                float h=i.uv.y;
                float x=i.uv.x*2-1;
                float w=sin(i.phase+h*6)+.43*sin(i.phase*1.6-h*9);
                x+=w*h*.26;
                float y=h*2-1;
                float r=x*x*(1.4+3*h*h)+y*y;
                float ripple=sin(x*11+4*i.phase+7*h)*sin(11*h-i.phase);
                float flame=smoothstep(0,1,saturate((1-r)*1.35+ripple*.19));
                flame*=saturate((1-abs(y))*6);
                float core=saturate(1-r*1.9)*i.color.g;
                half3 light=lerp(half3(1,.087,.008),half3(1.55,.86,.17),i.color.g*flame);
                light+=core*half3(.6,.92,.48);
                return half4(MixFog(light,i.fog),i.color.a*flame*(.21+.8*i.color.g));
            }
            ENDHLSL
        }
    }
}
