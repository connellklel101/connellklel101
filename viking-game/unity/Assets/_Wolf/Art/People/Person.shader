Shader "Wolf/Person"
{
    // URP's Lit, and three things it lacks for people: light that carries on under the skin, the nap of wool, and a
    // little fill from the lens's side when someone stands near it, so a face with the sun behind it can still be read.
    Properties
    {
        [MainTexture] _BaseMap("Albedo",2D)="white"{}
        [MainColor] _BaseColor("Color",Color)=(1,1,1,1)
        _SkinMask("Skin (PeopleBaker)",2D)="black"{}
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
            TEXTURE2D(_SkinMask); SAMPLER(sampler_SkinMask);

            // What skin shows beyond plain cloth-like shading: red light travels furthest under it, past the shadow's edge.
            half3 Under(Light light,half3 n)
            {
                half nl=dot(n,light.direction);
                const half3 reach=half3(.34,.19,.13);
                half3 soft=saturate((nl+reach)/((1+reach)*(1+reach)))-saturate(nl)*(1-reach*.5);
                return light.color*light.distanceAttenuation*pow(saturate(light.shadowAttenuation),half3(.70,.88,1))*max(0,soft);
            }

            half4 Person(InputData inputData,SurfaceData s,float2 uv)
            {
                half skin=SAMPLE_TEXTURE2D(_SkinMask,sampler_SkinMask,uv).r;
                s.smoothness=lerp(s.smoothness,min(s.smoothness,.47),skin);
                half4 colour=UniversalFragmentPBR(inputData,s);
                half3 n=inputData.normalWS,v=inputData.viewDirectionWS;
                half3 broad=normalize(lerp(n,inputData.geometricNormalWS,.65));   // pores do not show in light from below them
                Light sun=GetMainLight(inputData.shadowCoord,inputData.positionWS,inputData.shadowMask);
                half3 under=Under(sun,broad);
                #if defined(_ADDITIONAL_LIGHTS)
                if(skin>.01)
                {
                    uint count=GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(count)
                        under+=Under(GetAdditionalLight(lightIndex,inputData.positionWS,inputData.shadowMask),broad);
                    LIGHT_LOOP_END
                }
                #endif
                half3 sky=SampleSH(half3(0,1,0));
                half edge=pow(1-saturate(dot(n,v)),4);
                half3 nap=(sky+sun.color*sun.shadowAttenuation*saturate(.35+dot(n,sun.direction)))*edge*.30*(1-s.metallic)*(1-skin*.55);
                half near=1-smoothstep(4,11,distance(inputData.positionWS,_WorldSpaceCameraPos));
                half fill=saturate(.30+.70*dot(broad,normalize(v+half3(0,.45,0))))*near*lerp(.16,.42,skin)*s.occlusion;
                half3 extra=under*skin+nap+sky*fill*lerp(1,half3(1.05,1,.95),skin);
                colour.rgb+=s.albedo*extra;
                return colour;
            }
            #define UniversalFragmentPBR(a,b,c,d,e,f,g,h,i) Person(a,b,input.uv)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
