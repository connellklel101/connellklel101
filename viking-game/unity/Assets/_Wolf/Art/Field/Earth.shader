Shader "Wolf/Earth"
{
    // Trodden earth: URP's Lit, but where it meets turf the turf breaks into it. MeadowBaker maps how far in that is.
    Properties
    {
        [MainTexture] _BaseMap("Albedo",2D)="white"{}
        [MainColor] _BaseColor("Color",Color)=(1,1,1,1)
        _Cutoff("Alpha Cutoff",Range(0,1))=.5
        _Smoothness("Smoothness",Range(0,1))=.5
        _SmoothnessTextureChannel("Smoothness texture channel",Float)=1
        _Metallic("Metallic",Range(0,1))=0
        _BumpScale("Scale",Float)=1
        [Normal] _BumpMap("Normal Map",2D)="bump"{}
        _OcclusionStrength("Strength",Range(0,1))=1
        _DetailMask("Detail Mask",2D)="white"{}
        _DetailAlbedoMapScale("Scale",Range(0,2))=1
        _DetailAlbedoMap("Detail Albedo x2",2D)="linearGrey"{}
        _DetailNormalMapScale("Scale",Range(0,2))=1
        [Normal] _DetailNormalMap("Normal Map",2D)="bump"{}
        _Turf("Turf",2D)="white"{}
        [Normal] _TurfBump("Turf normal",2D)="bump"{}
        [HideInInspector] _Surface("__surface",Float)=0
        _Cull("__cull",Float)=2
        [HideInInspector] _ZWrite("__zw",Float)=1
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
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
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
            TEXTURE2D(_Turf);
            TEXTURE2D(_TurfBump);
            TEXTURE2D(_EarthMap); SAMPLER(sampler_EarthMap);
            float4 _EarthArea;   // x, z, one over width and depth; no width, no map
            half4 _EarthTurf;

            void Earth(float3 p,half3 up,float2 uv,out SurfaceData s)
            {
                InitializeStandardLitSurfaceData(uv,s);
                float2 at=(p.xz-_EarthArea.xy)*_EarthArea.zw;
                if(_EarthArea.z<=0 || any(at!=saturate(at))) return;
                float inside=SAMPLE_TEXTURE2D_LOD(_EarthMap,sampler_EarthMap,at,0).r*1.6;   // metres from the turf
                // Clods stand proud and stay bare; the hollows between them grow over first.
                half coarse=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,p.xz*.13).g,fine=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,p.zx*.71+.37).g;
                half mean=SAMPLE_TEXTURE2D_LOD(_BaseMap,sampler_BaseMap,uv,9).g;
                half rough=(coarse-mean)*2.6+(fine-mean)*2.2;
                half cover=(1-smoothstep(-.16,.20,inside-.36-rough*.62))*smoothstep(.75,.93,up.y);
                half3 turf=SAMPLE_TEXTURE2D(_Turf,sampler_BaseMap,p.zx/3.6).rgb*_EarthTurf.rgb;
                s.albedo*=lerp(.80,1,smoothstep(0,.9,inside));   // damp under the overhang
                s.albedo=lerp(s.albedo,turf,cover);
                // The field's own relief and gloss, or a low sun picks the patch out.
                half3 lawn=UnpackNormalScale(SAMPLE_TEXTURE2D(_TurfBump,sampler_BaseMap,p.zx/3.6),.94);
                s.normalTS=normalize(lerp(s.normalTS,lawn.yxz,cover));
                s.smoothness=lerp(s.smoothness,.35,cover);
            }
            #define InitializeStandardLitSurfaceData(uv,data) Earth(input.positionWS,input.normalWS,uv,data)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
