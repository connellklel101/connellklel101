Shader "Wolf/Current"
{
    Properties
    {
        _BaseMap("Ripples",2D)="gray"{}
        [Normal] _BumpMap("Fine ripples",2D)="bump"{}
        _Foam("Foam: lace, bubbles",2D)="white"{}
        _BumpScale("Ripple strength",Range(0,1))=.41
        _BaseColor("Depth",Color)=(.1,.2,.3,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-50" }
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "../Title/SeaMirror.hlsl"
            #include "NorthSky.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_Foam); SAMPLER(sampler_Foam);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _BumpScale;
            CBUFFER_END
            float4 _Longship, _HallFire, _Blades[6], _Moorings[3], _Ford, _Wing, _Shallows;
            struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; float fog:TEXCOORD1; float3 channel:TEXCOORD2; float3 swell:TEXCOORD3; float2 current:TEXCOORD4; };
            Pixel vert(float4 p:POSITION)
            {
                Pixel o;
                o.pos=TransformObjectToWorld(p.xyz);

                // The water volumes are scaled unit boxes. Flow along their longer axis.
                float2 span=float2(length(TransformObjectToWorldDir(float3(1,0,0),false)),
                                   length(TransformObjectToWorldDir(float3(0,0,1),false)));
                float flip=step(span.x,span.y);
                float2 local=p.xz*span;
                o.channel=float3(lerp(local,local.yx,flip),min(span.x,span.y)*.5);
                o.current=lerp(float2(1,0),float2(0,1),flip);
                o.swell=0;
                if(o.channel.z>50)
                {
                    // Deep-water dispersion, with short chop riding the longer cross swell.
                    float3 angle=o.pos.x*float3(.19,-.45,.71)+o.pos.z*float3(.34,.37,.59)-_Time.y*float3(1.95,2.39,3.01);
                    float3 amplitude=float3(.138,.068,.037);
                    float2 hull=(o.pos.xz-_Longship.xy)*float2(1,.38);
                    float shelter=_Longship.z>0 ? smoothstep(1.6,6,length(hull)) : .54;
                    amplitude*=lerp(.20,1,shelter)*smoothstep(0,12,o.channel.z-abs(o.channel.y));
                    float3 dh=cos(angle)*amplitude;
                    o.swell=float3(-dot(dh,float3(.19,-.45,.71)),-dot(dh,float3(.34,.37,.59)),dot(sin(angle),amplitude));
                    o.pos.y+=o.swell.z;
                }
                o.p=TransformWorldToHClip(o.pos);
                o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            float wave(float2 uv) { return SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).r; }
            float bootDistance(float2 q,float lo,float hi)
            {
                float slot=clamp(round(q.x/.84),lo,hi);
                float x=abs(q.x-slot*.84)-.175;
                return length(float2(x,q.y*.81));
            }
            half4 frag(Pixel i):SV_Target
            {
                float2 p=i.channel.xy;
                // The trough is sheltered from the current and has no breaking waves.
                float fetch=smoothstep(.5,2,i.channel.z);
                float t=_Time.y*lerp(.14,1,fetch);
                float sea=step(50,i.channel.z);
                float bank=i.channel.z-abs(p.y);
                float stream=fetch*(1-sea);
                // Only uniform travel accumulates. A velocity gradient times level age stretches ripples into stripes.
                float shear=.24*sin(p.y*1.24+.79*t)+.38*sin(.61*t+bank)*(1-smoothstep(.15,2.6,bank));
                float travel=stream*(.76*t+shear);
                float2 drift=float2(p.x-travel,p.y);
                float a=wave(mul(float2x2(.33,.17,-.071,.064),drift)+float2(-.047,.009)*t);
                float b=wave(mul(float2x2(.29,-.31,.072,.12),drift)+float2(-.057,-.019)*t+a*.023);
                // World-space wave slopes keep the sky reflection continuous across pixel quads.
                float2 surfaceXZ=i.pos.xz;
                float2 downstream=surfaceXZ-i.current*travel;
                float2 phase=float2(dot(downstream,float2(1.13,3.37))-.86*t,dot(downstream,float2(-2.61,1.72))+.73*t);
                phase+=float2(a,b)*3.2+float2(b,a)*1.1;
                float2 slopes=cos(phase)*float2(.054,.038);
                float2 tilt=slopes.x*float2(.32,.95)+slopes.y*float2(-.83,.55);
                float3 v=GetWorldSpaceNormalizeViewDir(i.pos);
                float2 uv=mul(float2x2(.39,.23,-.11,.16),downstream)+float2(-.054,.018)*t+b*.019;
                float2 ripple=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,uv)).xy;
                float2 crossWind=mul(float2x2(.29,-.34,.13,.09),downstream)+float2(.036,-.023)*t;
                float2 chop=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,crossWind)).xy;
                ripple=float2(.83*ripple.x-.55*ripple.y,.55*ripple.x+.83*ripple.y)*.67
                    +float2(.54*chop.x+.84*chop.y,-.84*chop.x+.54*chop.y)*.58;
                float footprint=max(length(ddx(surfaceXZ)),length(ddy(surfaceXZ)));
                float detail=1-smoothstep(.025,.24,footprint);
                // Close to, the skin of the water is all small ripples.
                float close=1-smoothstep(.004,.035,footprint);
                if(close>0)
                {
                    float2 fine=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,downstream*1.31+float2(.09,-.05)*t)).xy
                        +UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,mul(float2x2(.81,-.59,.59,.81),downstream)*1.93-float2(.06,.11)*t)).xy;
                    ripple+=fine*.62*close*fetch;
                }
                tilt=tilt*(1-smoothstep(.18,.9,footprint))+ripple*_BumpScale*(.09+.32*detail);
                tilt+=i.swell.xy;
                float churn=0;
                if(_Ford.z>0 && abs(surfaceXZ.x)<11)
                {
                    float end=_Ford.z==3?4:7;
                    float d=bootDistance(surfaceXZ-float2(0,_Ford.y),-_Ford.z,end);
                    d=min(d,bootDistance(surfaceXZ-float2(0,_Ford.x),-_Ford.z,_Ford.z==3?4:0));
                    if(_Ford.z>3)
                    {
                        float2 q=surfaceXZ-_Wing.xy;
                        d=min(d,bootDistance(float2(dot(q,_Wing.zw),dot(q,float2(-_Wing.w,_Wing.z))),1,7));
                    }
                    float spread=d+.102*(a-b);
                    float ring=sin(42*spread-7*t+1.5*b);
                    float pulse=1-smoothstep(.036,.33+.19*_Ford.w,d);
                    tilt+=pulse*ring*float2(.07,.118)*detail;
                    churn=pulse*(.28+.22*ring+.24*_Ford.w)*smoothstep(.57,1.48,a+b+.38*ripple.x);
                }
                float eddy=0;
                if(_Shallows.w>0)
                {
                    float2 d=surfaceXZ-_Shallows.xy;
                    d.x*=.68;
                    float r=length(d)+.024*(a-b);
                    float pulse=sin(80*r-6*t);
                    eddy=(1-smoothstep(.05,.4,r))*(.55+.45*pulse);
                    tilt+=normalize(d+.00001)*eddy*.058;
                }
                float3 n=normalize(float3(tilt.x*lerp(.12,1,fetch),1,tilt.y*lerp(.12,1,fetch)));
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                float3 ray=reflect(-v,n);
                float fresnel=.05+.68*pow(1-saturate(dot(v,n)),5);
                float3 mist=unity_FogColor.rgb;
                float day=SkyDay();
                ray.y=abs(ray.y);
                float3 zenith=SkyAir(float3(0,1,0),day);
                float3 sky=SkyAir(ray,day);
                // Broader reflected light underneath the sharp glints, broken by the wave slope.
                float haze=pow(saturate(dot(ray,sun.direction)),34)*sun.shadowAttenuation;
                sky+=sun.color*haze*(.15+.26*fetch);
                if(fresnel>.07)
                {
                    // Banks, ships and people mirrored in the water, off a calmer slope than the glints use.
                    float3 still=normalize(float3(tilt.x*.38,1,tilt.y*.38));
                    float3 up=reflect(-v,still); up.y=max(up.y,.02);
                    float4 seen=Mirror(i.pos+float3(0,.02,0),normalize(up),.5);
                    sky=lerp(sky,seen.rgb*1.15,seen.a*.86);
                }
                // A river carries silt: darker and greener than the sea.
                float3 body=_BaseColor.rgb*lerp(1,float3(.60,.66,.50),stream);
                // Silt shows only what light falls on it: by night a river is black with the sky in it.
                float lit=saturate(dot(SampleSH(float3(0,1,0))+sun.color*.4*saturate(sun.direction.y+.1),float3(.3,.5,.2))/.62);
                body=lerp(dot(body,.333)*float3(.72,.98,1.35),body,lit)*lerp(.06,1,lit);
                float3 water=lerp(body*(.52+.16*(a+b)),sky*.87,fresnel);
                // Break up the foam along exposed banks, with occasional flecks on high crests.
                float wash=(1-smoothstep(.08,.86,bank+.45*(b-.5)))*fetch;
                float froth=fetch*smoothstep(1.64,1.94,a+b+.54*wash);
                float crest=smoothstep(.105,.21,i.swell.z)*smoothstep(.71,1.44,a+b);
                float threads=wave(float2(drift.x*.19,drift.y*.19+.032*sin(p.x*.82)+a*.044));
                float streak=stream*smoothstep(.64,.87,threads)*smoothstep(.68,1.4,a+b);
                froth=saturate(froth+crest*.81+streak*.42);
                // The volume is a box: down its sides there is only dark water.
                float3 flank=cross(ddy(i.pos),ddx(i.pos));
                float top=step(.4*length(flank),abs(flank.y));
                froth*=top;
                // Bubbles gather into strings and tear apart; two layers drift over each other so the lace never repeats.
                float2 slide=downstream*lerp(.57,.26,sea)+a*.05;
                float web=SAMPLE_TEXTURE2D(_Foam,sampler_Foam,slide).r*.62+SAMPLE_TEXTURE2D(_Foam,sampler_Foam,slide.yx*2.7+float2(.013,-.02)*t).r*.38;
                froth*=lerp(smoothstep(.50,.78,web+.22*froth),smoothstep(.30,.62,web+.30*froth),sea);
                if(_Moorings[0].w>0)
                {
                    float edge=100;
                    [unroll] for(int k=0;k<3;k++)
                    {
                        float2 d=abs(i.pos.xz-_Moorings[k].xy);
                        // The clinker strakes narrow to a point over the last metre.
                        edge=min(edge,max(d.x-1.5,d.x*1.15+d.y-6.75));
                    }
                    float lap=abs(edge+.13*(a-b)+.032*sin(t*2+p.x*3));
                    float foam=(1-smoothstep(.025,.24,lap))*smoothstep(.22,.6,web);
                    water=lerp(water*.60,water,smoothstep(0,.53,lap));
                    water=lerp(water,float3(.64,.75,.78),foam*.64);
                }
                if(_Longship.z>0)
                {
                    float2 hull=i.pos.xz-_Longship.xy;
                    float aft=6.6-hull.y;
                    float dist=abs(hull.x)-min(1.5,.95*aft)-.095*aft;
                    float edge=abs(dist+.49*(a-b)+.15*sin(hull.y*4.6+t*3));
                    float washLine=1-smoothstep(.04,.47+.042*max(0,aft),edge);
                    float foam=washLine*(1-smoothstep(6,17,aft))*smoothstep(-.05,.3,aft);
                    [loop] for(int j=0;j<(int)_Longship.w;j++)
                    {
                        float4 blade=_Blades[j];
                        float2 q=i.pos.xz-blade.xy;
                        float age=blade.w;
                        float ring=length(q*float2(1,.8))+.16*(a-b);
                        float splash=1-smoothstep(.04,.4,abs(ring-.12-age*.48));
                        foam+=splash*blade.z*(1-smoothstep(0,1.5,age));
                    }
                    float lace=smoothstep(.8,1.57,a+b+.41*ripple.x+.26*(threads-.5));
                    water=lerp(water,lerp(float3(.12,.21,.32),float3(.69,.82,.84),day),saturate(foam)*lace);
                }
                water=lerp(water,.16*zenith+.84*mist,froth*.63);
                water=lerp(water,float3(.64,.76,.78),churn);
                water=lerp(water,float3(.61,.71,.73),eddy*.12);
                water*=lerp(.52+.48*smoothstep(0,.14,bank),1,fetch);
                float glint=saturate(dot(ray,sun.direction));
                float spread=saturate(12*fwidth(glint));
                float shine=pow(glint,lerp(180,38,spread))*(1-.78*spread);
                water=water*(.78+.22*sun.shadowAttenuation)+shine*sun.color*sun.shadowAttenuation;
                if(_HallFire.w>0 && ray.z>.12)
                {
                    // Intersect the reflected ray with the burning eaves.
                    float3 hit=i.pos-_HallFire.xyz;
                    hit-=ray*(hit.z/ray.z);
                    float glow=(1-smoothstep(.53,1.15,abs(hit.x)/_HallFire.w))*(1-smoothstep(.4,4.7,abs(hit.y)));
                    water+=float3(1,.245,.04)*glow*(.12+.69*fresnel)*saturate(a+b);
                }
                float2 screen=GetNormalizedScreenSpaceUV(i.p);
                float eyeDepth=LinearEyeDepth(i.p.z,_ZBufferParams);
                float depth=max(0,LinearEyeDepth(SampleSceneDepth(screen),_ZBufferParams)-eyeDepth);
                float edge=top*fetch*(1-smoothstep(.012,.105,depth))*smoothstep(.81,1.46,a+b);
                float opacity=saturate(.14+.68*fresnel+.65*churn+.46*froth+edge*.6);
                float transmit=(1-opacity)*exp2(-.82*depth);
                // Reject bent rays that would pull a foreground limb or boat over the surface.
                float2 bent=saturate(screen+tilt*.052*saturate(depth*2.8));
                float bentDepth=LinearEyeDepth(SampleSceneDepth(bent),_ZBufferParams);
                float bend=smoothstep(.018,.18,bentDepth-eyeDepth)*.86;
                float3 bed=SampleSceneColor(bent);
                float caustic=pow(saturate(1-abs(a+b-1)*3.7),5)*detail*sun.shadowAttenuation;
                bed*=float3(.72,.93,.94)+.22*caustic;
                water=lerp(water,float3(.59,.72,.71),edge*(.08+.37*day));
                float3 color=MixFog(water,i.fog)*(1-transmit)+bed*(bend*transmit);
                return half4(color,1-transmit*(1-bend));
            }
            ENDHLSL
        }
    }
}