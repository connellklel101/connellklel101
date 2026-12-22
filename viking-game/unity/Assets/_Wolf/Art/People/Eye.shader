Shader "Wolf/Eye"
{
    // The painted eye with its lids: the iris follows the gaze, and the ball is wet. Iris.png's alpha is where it is wet.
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
            #include "Eye.hlsl"

            half4 Eye(InputData inputData,SurfaceData s,float2 uv)
            {
                half3 v=inputData.viewDirectionWS;
                float2 ddxUV=ddx(uv),ddyUV=ddy(uv);
                EyeFrame f=FrameOf(inputData.positionWS,uv,v);
                // One of 8 x 4 pictures: lids and eye together, 30.9 mm by 10.5 mm. The iris slides and the lids give a
                // little with it, as they do over the bulge of a real one; the corners stay where they are.
                float2 cell=(uv-_BaseMap_ST.zw)/_BaseMap_ST.xy;
                float2 from=cell-float2(.4766,.527);
                float hold=(1-smoothstep(.22,.47,abs(from.x)))*(1-smoothstep(.2,.5,abs(from.y)));
                float2 slide=float2(_Gaze.x*f.side*.00662,-_Gaze.y*.01935);
                float2 at=uv-slide*hold*_BaseMap_ST.xy;
                half4 eye=SAMPLE_TEXTURE2D_GRAD(_BaseMap,sampler_BaseMap,at,ddxUV,ddyUV);
                half wet=eye.a;
                s.albedo=eye.rgb*_BaseColor.rgb;
                s.alpha=1;
                s.metallic=0;
                s.smoothness=lerp(.38,.86,wet);
                // The clear front of the eye stands proud of the white.
                float2 mm=(from-slide)*float2(30.9,10.5);
                half cornea=1-smoothstep(5.2,6.6,length(mm));
                half3 n=normalize(inputData.normalWS+(f.along*mm.x+f.up*mm.y)*(cornea*.115));
                inputData.normalWS=normalize(lerp(inputData.normalWS,n,wet));
                half4 colour=UniversalFragmentPBR(inputData,s);
                half3 sky=SampleSH(half3(0,1,0));
                // The same little fill the face gets from the lens's side.
                half near=1-smoothstep(4,11,distance(inputData.positionWS,_WorldSpaceCameraPos));
                colour.rgb+=s.albedo*sky*(near*.30*s.occlusion);
                colour.rgb+=Gleam(inputData.normalWS,v,sky*.8+_MainLightColor.rgb*.05,inputData.positionWS)*(wet*cornea);
                return colour;
            }
            #define UniversalFragmentPBR(a,b,c,d,e,f,g,h,i) Eye(a,b,input.uv)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
