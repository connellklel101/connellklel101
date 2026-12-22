Shader "Wolf/Open Sea"
{
    Properties
    {
        [Normal] _Ripples("Ripples",2D)="bump"{}
        _Foam("Foam",2D)="black"{}
        _Deep("Deep water",Color)=(.014,.072,.098,1)
        _Glow("Light through a crest",Color)=(.055,.37,.33,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-50" }
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            ZWrite On Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "SeaSky.hlsl"
            TEXTURE2D(_Ripples); SAMPLER(sampler_Ripples);
            TEXTURE2D(_Foam); SAMPLER(sampler_Foam);
            TEXTURE2D(_SeaWake); SAMPLER(sampler_SeaWake);
            CBUFFER_START(UnityPerMaterial)
                float4 _Deep, _Glow;
            CBUFFER_END
            #define WAVES 9
            float4 _SeaWaves[WAVES];     // direction, wave number, amplitude
            float4 _SeaRates[WAVES];     // phase, choppiness
            float4 _SeaHullProfile[17];
            float4 _SeaHullSpan;         // stern z, 1/length, wake side, 1 when a ship floats here
            float4 _SeaDrift;            // how far the water has streamed aft
            float4x4 _SeaToShip;

            struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; float2 rest:TEXCOORD1; };

            float4 Wake(float2 at)
            {
                float2 uv=at/_SeaHullSpan.z+.5;
                float2 rim=min(uv,1-uv);
                float inside=smoothstep(0,.08,min(rim.x,rim.y))*_SeaHullSpan.w;
                return SAMPLE_TEXTURE2D_LOD(_SeaWake,sampler_SeaWake,uv,0)*inside;
            }

            float Fine(float k,float cell) { return smoothstep(2.2,6,6.2832/(k*max(cell,1e-4))); }

            Pixel vert(float4 v:POSITION)
            {
                Pixel o;
                float3 w=TransformObjectToWorld(v.xyz);
                o.rest=w.xz;
                float cell=length(w.xz)*.0218;
                [loop] for(int i=0;i<WAVES;i++)
                {
                    float4 q=_SeaWaves[i]; float s,c;
                    sincos(dot(q.xy,o.rest)*q.z+_SeaRates[i].x,s,c);
                    float a=q.w*Fine(q.z,cell);
                    w.xz+=q.xy*(a*_SeaRates[i].y*c);
                    w.y+=a*s;
                }
                w.y+=Wake(w.xz).x;
                o.pos=w;
                o.p=TransformWorldToHClip(w);
                return o;
            }

            float Inside(float3 w)
            {
                if(_SeaHullSpan.w<.5) return -1;
                float3 q=mul(_SeaToShip,float4(w,1)).xyz;
                float s=(q.z-_SeaHullSpan.x)*_SeaHullSpan.y;
                if(s<=0||s>=1||q.y>.75) return -1;
                s*=32; int i=min((int)s,31),j=i+1; float f=s-i;
                float a=(i&1)?_SeaHullProfile[i>>1].z:_SeaHullProfile[i>>1].x;
                float b=(j&1)?_SeaHullProfile[j>>1].z:_SeaHullProfile[j>>1].x;
                return lerp(a,b,f)-.07-abs(q.x);
            }

            // The ship's own reflection, found by walking the mirrored ray through the depth buffer.
            float4 Mirror(float3 from,float3 ray,float noise)
            {
                float reach=.10+.12*noise;
                [loop] for(int i=0;i<22;i++)
                {
                    float3 at=from+ray*reach;
                    float4 clip=TransformWorldToHClip(at);
                    if(clip.w<=.1) return 0;
                    float2 uv=clip.xy/clip.w*float2(.5,_ProjectionParams.x*.5)+.5;
                    if(any(uv<=0)||any(uv>=1)) return 0;
                    float scene=LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
                    float behind=clip.w-scene;
                    if(behind>.02 && behind<.35+reach*.16)
                    {
                        float2 e=min(uv,1-uv);
                        float2 px=_ScreenSize.zw*(2+reach);
                        float3 seen=(SampleSceneColor(uv)*2+SampleSceneColor(uv+px*float2(1,.4))+SampleSceneColor(uv-px*float2(1,.4))+SampleSceneColor(uv+px*float2(-.4,1))+SampleSceneColor(uv-px*float2(-.4,1)))/6;
                        return float4(seen,smoothstep(0,.07,min(e.x,e.y))*smoothstep(22,9,reach));
                    }
                    reach=reach*1.27+.05;
                    if(reach>24) return 0;
                }
                return 0;
            }

            half4 frag(Pixel i,bool front:SV_IsFrontFace):SV_Target
            {
                clip(-Inside(i.pos));
                float3 v=GetWorldSpaceNormalizeViewDir(i.pos);
                float dist=length(_WorldSpaceCameraPos-i.pos);
                float cell=max(length(ddx(i.rest)),length(ddy(i.rest)));

                float3 tx=float3(1,0,0),tz=float3(0,0,1); float lift=0;
                [loop] for(int n=0;n<WAVES;n++)
                {
                    float4 q=_SeaWaves[n]; float s,c;
                    sincos(dot(q.xy,i.rest)*q.z+_SeaRates[n].x,s,c);
                    float a=q.w*Fine(q.z,cell),ka=q.z*a,b=_SeaRates[n].y;
                    tx+=float3(-b*ka*q.x*q.x*s,ka*q.x*c,-b*ka*q.x*q.y*s);
                    tz+=float3(-b*ka*q.x*q.y*s,ka*q.y*c,-b*ka*q.y*q.y*s);
                    lift+=a*s;
                }
                float fold=tx.x*tz.z-tx.z*tz.x;
                float3 swell=normalize(cross(tz,tx));

                float2 at=i.pos.xz,flow=at+float2(0,_SeaDrift.x);
                float t=_Time.y;
                float4 wake=Wake(at);
                float e=_SeaHullSpan.z/384.0*1.5;
                float2 tilt=float2(Wake(at+float2(e,0)).x-Wake(at-float2(e,0)).x,
                                   Wake(at+float2(0,e)).x-Wake(at-float2(0,e)).x)/(2*e);
                float near=1-smoothstep(16,120,dist);
                float2 r1=UnpackNormal(SAMPLE_TEXTURE2D(_Ripples,sampler_Ripples,flow*.0625+float2(.011,-.017)*t)).xy;
                float2 r2=UnpackNormal(SAMPLE_TEXTURE2D(_Ripples,sampler_Ripples,flow.yx*.171875+float2(-.031,.023)*t)).xy;
                float2 r3=UnpackNormal(SAMPLE_TEXTURE2D(_Ripples,sampler_Ripples,flow*.46875+float2(.043,.061)*t)).xy;
                float2 chop=r1*.42+r2.yx*.36+r3*.27*near;
                float3 N=normalize(float3(swell.x/swell.y-tilt.x*.85+chop.x*.62,1,swell.z/swell.y-tilt.y*.85+chop.y*.62));
                if(!front) N=-N;
                // Far off, one pixel holds many facets facing the eye: lift the mean slope.
                N=normalize(lerp(N,float3(0,1,0),saturate(dist/900)*.75));
                float nv=saturate(dot(N,v));

                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                float shade=sun.shadowAttenuation;
                float3 S=_SeaSun.xyz;

                float2 screen=GetNormalizedScreenSpaceUV(i.p);
                float eye=LinearEyeDepth(i.p.z,_ZBufferParams);
                float2 bent=saturate(screen+N.xz*.045*saturate(4/dist));
                float below=LinearEyeDepth(SampleSceneDepth(bent),_ZBufferParams)-eye;
                if(below<.02) { bent=screen; below=LinearEyeDepth(SampleSceneDepth(screen),_ZBufferParams)-eye; }
                float3 murk=exp2(-max(below,0)*float3(2.9,1.35,1.15));
                float skyLight=.55+.45*saturate(N.y);
                float3 body=_Deep.rgb*skyLight*(.75+.5*saturate(lift*1.1+.35));
                // Sun coming through the thin top of a wave toward the eye.
                float through=pow(saturate(dot(v,-normalize(S+N*.55))),3)*saturate(lift*1.25+wake.x*2+.22)
                             +.22*saturate(lift*.9+.1)*pow(saturate(1-nv),2);
                body+=_Glow.rgb*_SeaSunColor.rgb*through*(.35+.65*shade)*.95;
                body=lerp(body,SampleSceneColor(bent)*float3(.80,.95,.94),murk*step(below,60));

                float3 R=reflect(-v,N); R.y=abs(R.y)+.004; R=normalize(R);
                float fresnel=.02+.98*pow(1-nv,5);
                fresnel*=1-.35*saturate(dist/500);
                float3 mirror=DawnSky(R,0);
                if(dist<45)
                {
                    // Mirror off the calmer slope: every tiny facet would flicker between hull and sky.
                    float3 calm=normalize(lerp(float3(swell.x/swell.y-tilt.x*.4,1,swell.z/swell.y-tilt.y*.4),N,.22));
                    float3 ray=reflect(-v,calm); ray.y=max(ray.y,.02);
                    float4 hit=Mirror(i.pos+float3(0,.02,0),normalize(ray),.5);
                    mirror=lerp(mirror,hit.rgb,hit.a*.8);
                }
                float3 water=lerp(body,mirror,fresnel);

                // Sun glitter: a rough microfacet lobe that widens as the ripples shrink below a pixel.
                float rough=lerp(.085,.30,saturate(cell*2.2)); float a2=rough*rough;
                float3 H=normalize(S+v); float nh=saturate(dot(N,H));
                float den=nh*nh*(a2*a2-1)+1;
                float D=a2*a2/(3.14159*den*den);
                water+=_SeaSunColor.rgb*min(D*.055,9)*shade*saturate(dot(N,S)*3+.1)*(.25+.75*fresnel);

                // Foam: white horses where the surface folds, and whatever the hull and oars have churned.
                float3 lace=SAMPLE_TEXTURE2D(_Foam,sampler_Foam,flow*.140625+N.xz*.02).rgb;
                float3 lace2=SAMPLE_TEXTURE2D(_Foam,sampler_Foam,flow.yx*.421875+float2(.013,-.02)*t).rgb;
                float web=lace.r*.62+lace2.r*.38;
                float crest=saturate((.66-fold)*1.7)*smoothstep(-.05,.35,lift);
                float churn=saturate(wake.z);
                float amount=max(crest*(1-smoothstep(60,420,dist)*.5),churn);
                float cover=smoothstep(1-amount*1.02,1.30-amount*.72,web+.18*amount);
                cover=max(cover*saturate(amount*2.4),smoothstep(.95,1.6,wake.z)*(.25+.75*lace2.g*lace.g*1.6));
                float edge=1-smoothstep(.0,.16,max(below,0));
                cover=max(cover,edge*smoothstep(.35,.75,web)*.75);
                float3 white=(.27*DawnAir(float3(0,1,0))+.20*DawnAir(normalize(float3(-S.x,.35,-S.z)))+.10)*1.25
                    +_SeaSunColor.rgb*(.30+.42*saturate(dot(N,S)*2.2))*shade*.55;
                white*=.80+.34*lace2.b;
                water=lerp(water,white,saturate(cover)*.93);
                // Bubbles under the surface leave a pale green bloom round the wake.
                water+=_Glow.rgb*saturate(wake.z*.5)*(1-saturate(cover))*.11;

                // Melt into the sky at the horizon, in the horizon's own colour.
                float haze=1-exp(-pow(dist*.0021,1.55));
                float3 far=DawnAir(normalize(float3(-v.x,.012,-v.z)));
                water=lerp(water,far,saturate(haze));
                return half4(water,1);
            }
            ENDHLSL
        }
    }
}
