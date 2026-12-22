Shader "Wolf/Hair"
{
    // URP's Lit for hair: light runs along a strand and not across a surface, so the gleam lies in two bands over the head,
    // one pale, one in the hair's own colour, and light from behind comes through the loose ends. Every hair mesh here has
    // its texture's v running from root to tip, which gives the strand's direction without tangents.
    Properties
    {
        [MainTexture] _BaseMap("Albedo",2D)="white"{}
        [MainColor] _BaseColor("Color",Color)=(1,1,1,1)
        _Cutoff("Alpha Cutoff",Range(0,1))=.5
        _Smoothness("Smoothness",Range(0,1))=.5
        _SmoothnessTextureChannel("Smoothness texture channel",Float)=0
        _Metallic("Metallic",Range(0,1))=0
        _MetallicGlossMap("Metallic",2D)="white"{}
        _SpecColor("Specular",Color)=(.2,.2,.2)
        _SpecGlossMap("Specular",2D)="white"{}
        _BumpScale("Scale",Float)=1
        _BumpMap("Normal Map",2D)="bump"{}
        _Parallax("Scale",Range(.005,.08))=.005
        _ParallaxMap("Height Map",2D)="black"{}
        _OcclusionStrength("Strength",Range(0,1))=1
        _OcclusionMap("Occlusion",2D)="white"{}
        [HDR] _EmissionColor("Color",Color)=(0,0,0)
        _EmissionMap("Emission",2D)="white"{}
        _DetailMask("Detail Mask",2D)="white"{}
        _DetailAlbedoMapScale("Scale",Range(0,2))=1
        _DetailAlbedoMap("Detail Albedo x2",2D)="linearGrey"{}
        _DetailNormalMapScale("Scale",Range(0,2))=1
        [Normal] _DetailNormalMap("Normal Map",2D)="bump"{}
        [HideInInspector] _ClearCoatMask("_ClearCoatMask",Float)=0
        [HideInInspector] _ClearCoatSmoothness("_ClearCoatSmoothness",Float)=0
        [HideInInspector] _Surface("__surface",Float)=0
        [HideInInspector] _Blend("__blend",Float)=0
        _Cull("__cull",Float)=2
        [HideInInspector] _AlphaClip("__clip",Float)=0
        [HideInInspector] _ZWrite("__zw",Float)=1
        [HideInInspector] _MainTex("BaseMap",2D)="white"{}
        [HideInInspector] _Color("Base Color",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "UniversalMaterialType"="Lit"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex LitPassVertex
            #pragma fragment LitPassFragment
            #pragma multi_compile_instancing
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _ _DETAIL_MULX2 _DETAIL_SCALED
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature_local_fragment _OCCLUSIONMAP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile _ _EXPOSURE
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #define REQUIRES_WORLD_SPACE_POS_INTERPOLATOR 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            half Band(half3 strand,half3 h,half power)
            {
                half along=dot(strand,h);
                return smoothstep(-1,0,along)*pow(saturate(1-along*along),power*.5);
            }

            half3 Strand(Light light,half3 pale,half3 deep,half3 n,half3 v,half3 albedo,half fine)
            {
                half3 l=light.direction;
                half3 h=normalize(l+v);
                half nl=dot(n,l);
                half3 lit=light.color*light.distanceAttenuation*light.shadowAttenuation;
                half facing=saturate(nl*1.6+.25);
                half3 gleam=Band(pale,h,60)*lerp(albedo,sqrt(albedo),.5)*.42*fine+Band(deep,h,14)*.62*albedo;
                // Past the shadow's edge, and from straight behind.
                half3 wrap=albedo*(saturate((nl+.42)/2.02)-saturate(nl)*.85);
                half3 through=sqrt(albedo)*albedo*pow(saturate(dot(-v,l)),5)*.55*saturate(1-abs(dot(n,v))*.8);
                return lit*(gleam*facing+max(0,wrap)+through);
            }

            half4 Hair(InputData inputData,SurfaceData s,float2 uv)
            {
                s.smoothness=min(s.smoothness,.18);
                s.metallic=0;
                half3 n=inputData.normalWS,v=inputData.viewDirectionWS;
                float3 px=ddx(inputData.positionWS),py=ddy(inputData.positionWS);
                float3 face=normalize(cross(px,py)+float3(0,1e-20,0));
                float2 dv=float2(ddx(uv.y),ddy(uv.y));
                float3 run=cross(face,px)*dv.y-cross(face,py)*dv.x;
                run-=n*dot(run,n);
                float size=dot(run,run);
                // Hair does not begin on a line: over its first few millimetres it thins out, no two locks alike. Only near
                // by, where that is more than a pixel or two.
                float steep=sqrt(max(size,1e-18))/max(length(cross(px,py)),1e-12);   // of v, for a metre
                float stem=(uv.y-.05)/steep;
                float reach=min(.015,.24/steep)*(1-smoothstep(3,6,distance(inputData.positionWS,_WorldSpaceCameraPos)));
                float odd=frac(sin(floor(uv.x*613)*78.233)*43758.5453);
                half grown=saturate((stem-reach*.45*odd)/max(reach*.8,1e-5));
                clip(reach<1e-4?1:grown-InterleavedGradientNoise(inputData.positionCS.xy,0)*.96);
                half4 colour=UniversalFragmentPBR(inputData,s);
                half3 strand=size>1e-18?run*rsqrt(size):normalize(cross(n,half3(0,0,1))+half3(0,1e-3,0));
                // Neighbouring locks do not lie quite alike, which breaks the band up.
                half stray=frac(sin(floor(uv.x*173)*12.9898)*43758.5453)-.5;
                half3 pale=normalize(strand+n*(.10+.22*stray)),deep=normalize(strand+n*(-.14+.22*stray));
                half fine=1-smoothstep(3,14,distance(inputData.positionWS,_WorldSpaceCameraPos));
                Light sun=GetMainLight(inputData.shadowCoord,inputData.positionWS,inputData.shadowMask);
                half3 extra=Strand(sun,pale,deep,n,v,s.albedo,fine);
                #if defined(_ADDITIONAL_LIGHTS)
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    extra+=Strand(GetAdditionalLight(lightIndex,inputData.positionWS,inputData.shadowMask),pale,deep,n,v,s.albedo,fine);
                LIGHT_LOOP_END
                #endif
                // The sky gleams along it too, and near the lens a little of it fills the dark side as it does the face.
                half3 sky=SampleSH(half3(0,1,0));
                extra+=sky*(Band(deep,normalize(v+half3(0,1,0)),12)*.40+.20*(1-smoothstep(4,11,distance(inputData.positionWS,_WorldSpaceCameraPos))))*s.albedo*s.occlusion;
                // White and flaxen hair is bright already; what it gains is shape, not light.
                colour.rgb+=extra*lerp(1,.28,smoothstep(.12,.55,Luminance(s.albedo)));
                return colour;
            }
            #define UniversalFragmentPBR(a,b,c,d,e,f,g,h,i) Hair(a,b,input.uv)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
