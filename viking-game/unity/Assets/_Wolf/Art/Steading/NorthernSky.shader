Shader "Wolf/Northern Sky"
{
    Properties { _Clouds("Clouds", 2D) = "gray" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Clouds);
            SAMPLER(sampler_Clouds);
            struct Sky { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            Sky vert(float4 p:POSITION)
            {
                Sky o;
                o.pos=TransformObjectToHClip(p.xyz);
                o.ray=p.xyz;
                return o;
            }
            half4 frag(Sky i):SV_Target
            {
                float3 d=normalize(i.ray);
                float3 mist=unity_FogColor.rgb;
                float day=smoothstep(.025,.2,max(mist.r,mist.b));
                float h=saturate(d.y);
                float3 zenith=lerp(float3(.004,.009,.036),float3(.055,.17,.32),day);
                float3 sky=lerp(mist,zenith,saturate(sqrt(h)*1.45));
                float2 uv=d.xz/(h+.095)*.099+float2(.00064,0)*_Time.y;
                float cloud=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,uv).r;
                cloud+=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,uv*2.67+float2(.01,.0008*_Time.y)).r*.39;
                float veil=smoothstep(.49,.93,cloud)*smoothstep(0,.14,h);
                float disc=length(d-normalize(float3(.41,.37,1)));
                float3 light=lerp(float3(.65,.83,1),float3(1,.74,.39),day);
                sky+=light*(.19*exp(-disc*6)+.65*(1-smoothstep(.031,.033,disc)));
                float2 grid=d.xz/(h+.32)*240;
                float star=frac(sin(dot(floor(grid),float2(12.9898,78.233)))*43758.5453);
                sky+=step(.993,star)*(1-smoothstep(.025,.19,length(frac(grid)-.5)))*(1-day)*saturate(h*6);
                float3 clouds=lerp(mist,light*.76,cloud*day);
                clouds+=light*(.34*day*(1-veil)*exp(-disc*3));
                return half4(lerp(sky,clouds,veil*.78),1);
            }
            ENDHLSL
        }
    }
}
