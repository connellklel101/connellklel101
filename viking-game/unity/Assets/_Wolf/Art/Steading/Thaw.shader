Shader "Wolf/Thaw"
{
    Properties
    {
        _BaseMap("Road",2D)="white"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
        _BumpMap("Mud normal",2D)="bump"{}
        _DetailAlbedoMap("Micro shadows",2D)="gray"{}
        _DetailMask("Detail coverage",2D)="white"{}
        [Normal] _DetailNormalMap("Surface",2D)="bump"{}
        _DetailNormalMapScale("Depth",Float)=.6
        _BumpScale("Relief",Float)=.94
        _Bank("Verge",2D)="white"{}
        _BankBump("Verge normal",2D)="bump"{}
        _Smoothness("Wetness",Float)=.76
        _Cull("Cull",Float)=2
        _ZWrite("Depth",Float)=1
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma shader_feature_local_fragment _ MEADOW PUDDLE ASHBY HALDWICK
            #pragma vertex LitPassVertex
            #pragma fragment LitPassFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile _ _EXPOSURE
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define _NORMALMAP 1
        #define _DETAIL_MULX2 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            TEXTURE2D(_Bank);
            TEXTURE2D(_BankBump);
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define SNOW_MAP _Bank
            #define SNOW_BUMP _BankBump
            #include "../Field/SnowLie.hlsl"
            void Thaw(float3 p,float2 rim,inout half3 up,out SurfaceData s)
            {
                #if defined(PUDDLE)
                // Sediment shows through the shallows. Break the sky reflection
                // with a light crosswind and an occasional pair of expanding rings.
                InitializeStandardLitSurfaceData(p.xz*.512,s);
                half2 wind=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,
                    p.xz*.79+float2(.023,-.016)*_Time.y)).xy;
                float age=frac(_Time.y*.245+rim.y)*3.2;
                float r=rim.x;
                float front=r-age;
                float rings=sin(49*front)*exp2(-51*front*front)*(1-smoothstep(.34,1,age));
                half depth=1-smoothstep(.59,1,r+.11*wind.y);
                float2 a=ddx(p.xz), b=ddy(p.xz);
                float2 radial=ddx(r)*float2(b.y,-b.x)+ddy(r)*float2(-a.y,a.x);
                half2 slope=wind*.041+rings*.085*normalize(radial+.0000001);
                half3 waterNormal=normalize(half3(slope,1));
                s.normalTS=normalize(lerp(s.normalTS*.68,waterNormal,depth));
                s.albedo=lerp(s.albedo*.56,s.albedo*.15+half3(.016,.014,.011),depth);
                float3 view=GetWorldSpaceNormalizeViewDir(p);
                float grazing=1-saturate(dot(view,waterNormal.xzy));
                float3 sky=lerp(float3(.19,.29,.42),unity_FogColor.rgb,.65);
                s.emission=sky*depth*(.068+.52*pow(grazing,3));
                s.smoothness=lerp(.73,.945,depth);
                #else
                // Roads run north. Project the raised slush and flat lane together.
                float grove=step(p.x,-9);
                float2 local=p.xz-float2(-18*grove,lerp(-69,68,grove));
                float width=3-grove;
                float2 uv=local/3.66;
                InitializeStandardLitSurfaceData(uv,s);
                #if defined(MEADOW)
                const float spring=1;
                #else
                const float spring=0;
                #endif
                float2 bankUV=(p.zx-float2(20,-27.25*spring))/lerp(4.3,3.6,spring);
                #if defined(ASHBY)
                bankUV=(p.zx+float2(32,0))/3.6;
                #elif defined(HALDWICK)
                bankUV=(p.zx+float2(20,10))/3.66;
                #endif
                half3 turf=SAMPLE_TEXTURE2D(_Bank,sampler_BaseMap,bankUV).rgb;
                #if defined(MEADOW) || defined(ASHBY)
                turf*=half3(.479,.748,.233);   // the open turf's own tint, so the verge runs into it
                #endif
                half3 n=UnpackNormalScale(SAMPLE_TEXTURE2D(_BankBump,sampler_BumpMap,bankUV),.94);
                float inset=min(width-abs(local.x),lerp(69,78,grove)-abs(local.y));
                #if defined(ASHBY)
                float lane=abs(p.x-.14*sin(.26*p.z)-.21*sin(.079*p.z));
                inset=max(min(2.84-lane,48.8-abs(p.z+56)),min(2.51-lane,14.45-abs(p.z-23)));
                float well=3.02-length((p.xz-float2(4.39,-70.1))*float2(1,.92));
                float ruts=min(1.42-abs(p.z+69.8-.44*(p.x-4)),min(p.x,7.56-p.x));
                inset=max(inset,max(well,ruts));
                #elif defined(HALDWICK)
                // The main road forks around the well and meets the narrow postern track.
                float well=length(p.xz-float2(0,-42));
                float track=abs(p.x)-2.26*(1-smoothstep(0,5,abs(p.z+42)));
                float road=min(2.08-abs(track),23.2-abs(p.z+42.5));
                float bend=smoothstep(-32,-15,p.x)*2.16-smoothstep(-12,-2,p.x)*7;
                float postern=min(1.52-abs(p.z+50+bend),min(p.x+60,1-p.x));
                inset=max(road,max(postern,3.62-well));
                #elif defined(MEADOW)
                // The quay road follows the cart prints, with a spur through the pen gate.
                float quay=min(2.2-abs(p.z+31-1.4*sin(.093*p.x)),min(p.x,48-p.x));
                float gate=min(1.64-abs(p.x-30),5.8-abs(p.z+26));
                float pen=min(5.62-abs(p.x-30),4.54-abs(p.z+22));
                inset=max(inset,max(quay,max(gate,pen)));
                #endif
                float wave=.17*sin(.81*p.z+local.x)+.08*sin(2.8*p.z);
                float grain=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,p.xz*.81).r;
                float scatter=clamp((grain-.115)*2.9+(s.albedo.r-.115)*2,-.36,.42);
                float cover=1-smoothstep(.025,1.37,inset+wave+scatter)*smoothstep(0,.49,inset);
                #if !defined(MEADOW) && !defined(ASHBY) && !defined(HALDWICK)
                // Winter road: its verge is the same snow as the field beside it.
                half open,heap; half3 lie=up,glow;
                SnowLie(p,1,.39,lie,turf,glow,open,heap);
                s.albedo=lerp(s.albedo,turf,cover);
                s.emission+=glow*cover; up=normalize(lerp(up,lie,cover)); n=half3(0,0,1);
                #else
                s.albedo=lerp(s.albedo,turf,cover);
                #endif
                #if defined(HALDWICK)
                s.normalTS=normalize(lerp(s.normalTS.yxz,n,cover));
                s.smoothness=lerp(.81,.39,cover);
                #else
                s.normalTS=normalize(lerp(s.normalTS,n.yxz,cover));
                s.smoothness=lerp(.78,lerp(.39,.35,spring),cover);
                #endif
                #endif
            }
            // Keep URP's lighting, fog and shadow sampling in sync with adjacent Lit ground.
            #define InitializeStandardLitSurfaceData(uv,data) Thaw(input.positionWS,uv,input.normalWS,data)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
