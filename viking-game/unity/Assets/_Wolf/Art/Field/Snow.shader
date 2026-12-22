Shader "Wolf/Snow"
{
    // Lying snow: laid over the world and not over each mesh, so patches, drifts and footprints share one surface.
    Properties
    {
        _BaseMap("Snow",2D)="white"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
        [Normal] _BumpMap("Crust",2D)="bump"{}
        _BumpScale("Relief",Float)=.94
        _Smoothness("Wetness",Float)=.39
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
            #pragma vertex LitPassVertex
            #pragma fragment LitPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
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
            #include "SnowLie.hlsl"
            void Lie(float3 p,inout half3 n,out SurfaceData s)
            {
                InitializeStandardLitSurfaceData(p.xz,s);
                half open,heap;
                SnowLie(p,_BaseColor.rgb,_Smoothness,n,s.albedo,s.emission,open,heap);
                s.normalTS=half3(0,0,1);
                s.metallic=0; s.smoothness=_Smoothness*.55+.10*heap; s.occlusion=lerp(.78,1,open);
            }
            // Keep URP's lighting, fog and shadow sampling in step with the Lit ground beside it.
            #define InitializeStandardLitSurfaceData(uv,data) Lie(input.positionWS,input.normalWS,data)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
