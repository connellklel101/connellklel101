Shader "Wolf/Northern Sky"
{
    Properties { _Clouds("Clouds: bodies, wisps", 2D) = "gray" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "NorthSky.hlsl"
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
            float Heap(float2 uv)
            {
                float2 big=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv,0).rg;
                float fine=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv*3.7+.31,0).r;
                float curl=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv*11.3+.17,0).g;
                return big.r*.62+big.g*.14+fine*.17+curl*.07;
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453); }
            half4 frag(Sky i):SV_Target
            {
                float3 d=normalize(i.ray);
                float day=SkyDay(),h=saturate(d.y);
                float3 S=SkySun(),hue=SkyHue(day),mist=unity_FogColor.rgb;
                float3 sky=SkyAir(d,day);
                float c=saturate(dot(d,S));
                float low=1-smoothstep(.12,.52,S.y);

                // Stars of different sizes and colours, thickest along one band.
                float night=1-day;
                if(night>.01)
                {
                    float band=exp(-pow(dot(d,normalize(float3(.52,.45,-.72)))*3.4,2));
                    float2 at=d.xz/(h+.32)*230; float2 cell=floor(at);
                    float seed=hash(cell),size=hash(cell+7.7);
                    float2 off=float2(hash(cell+3.1),hash(cell+5.3))*.5-.25;
                    float dot0=1-smoothstep(.03,.06+.17*size*size,length(frac(at)-.5-off));
                    float twinkle=.72+.28*sin(_Time.y*(1.6+3*size)+seed*400);
                    float star=step(.9935-.006*band,seed)*dot0*twinkle*(.35+1.1*size*size);
                    sky+=lerp(float3(1,.80,.62),float3(.70,.83,1),hash(cell+9.4))*star*night*saturate(h*6-.3);
                    float haze=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,d.xz/(h+.5)*.21,0).r;
                    sky+=float3(.018,.023,.040)*band*haze*night*saturate(h*3);
                }

                // High ice cloud, drawn out along the wind.
                float2 dome=d.xz/(h+.12);
                float2 far=float2(dome.x*.72+dome.y*.69,dome.y*.72-dome.x*.69);
                float wisp=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,far*float2(.021,.085)+float2(.0005,0)*_Time.y,0).r;
                float comb=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,far*float2(.055,.31)+wisp*.05,0).g;
                float ice=smoothstep(.46,.92,wisp*.66+comb*.40)*smoothstep(.03,.34,h);
                sky=lerp(sky,lerp(mist,hue,.45)*lerp(.05,.98,day)+hue*.35*pow(c,24)*day,ice*lerp(.16,.42,day));

                // Heaped cloud, thin edges toward the sun lit and the bellies in their own shade.
                float2 uv=d.xz/(h+.105)*.058+float2(.00085,.0005)*_Time.y;
                float2 toward=normalize(S.xz+1e-5)*lerp(.010,.016,low);
                float body=Heap(uv);
                float cover=smoothstep(.455,.60,body);
                float thick=smoothstep(.52,.78,body);
                float lit=saturate((body-Heap(uv+toward))*6.4+.60-.44*thick);
                float3 shade=lerp(mist*lerp(.55,.80,day),float3(.36,.43,.52)*day+mist*.18,.55);
                shade=lerp(shade,shade*hue+float3(.05,.01,.03)*day,low);
                float3 bright=lerp(hue*float3(.085,.105,.15),hue*lerp(1.02,1.22,low)+mist*.05,day);
                bright=lerp(bright,dot(bright,.3333),.45*(1-low)*day);
                float3 heap=lerp(shade,bright,lit*lit*(3-2*lit));
                heap+=hue*pow(c,10)*(1-thick)*lerp(.05,.42,day);
                // Distance puts every cloud behind the same air as the hills.
                heap=lerp(SkyAir(d,day),heap,smoothstep(.02,.30,h));
                float veil=cover*smoothstep(.012,.11,h)*lerp(.80,.94,thick);

                // The disc itself: a small hard sun by day, a larger scarred moon by night.
                float edge=length(d-S);
                float sun=1-smoothstep(.0105,.0125,edge);
                float moon=1-smoothstep(.0225,.0240,edge);
                float3 side=normalize(cross(float3(0,1,0),S)),up=cross(S,side);
                float2 face=float2(dot(d,side),dot(d,up))/.0235;
                float seas=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,face*.085+.63,2).r;
                float3 stone=float3(.86,.91,1)*lerp(.62,1.12,smoothstep(.34,.62,seas))*(1-.35*dot(face,face));
                sky=lerp(sky,stone,moon*night);
                sky+=hue*sun*day*7;

                sky=lerp(sky,heap,veil);
                // Under the horizon only mist, for the gap between the last hill and the ground.
                return half4(lerp(sky,mist,smoothstep(.0,-.02,d.y)),1);
            }
            ENDHLSL
        }
    }
}
