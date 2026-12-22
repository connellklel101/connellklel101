Shader "Wolf/Standard Cloth"
{
    Properties
    {
        _BaseMap("Wool",2D)="white"{}
        _BaseColor("Dye",Color)=(1,1,1,1)
        [Normal] _BumpMap("Weave",2D)="bump"{}
        _DetailAlbedoMap("Micro shadows",2D)="gray"{}
        _DetailMask("Detail coverage",2D)="white"{}
        [Normal] _DetailNormalMap("Surface",2D)="bump"{}
        _DetailNormalMapScale("Depth",Float)=.6
        _BumpScale("Relief",Float)=.94
        _Smoothness("Smoothness",Float)=.21
        _Cull("Cull",Float)=2
        [NoScaleOffset] _Stitch("Embroidery: ochre, linen, light",2D)="black"{}
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "DisableBatching"="True"}
        HLSLINCLUDE
        #define _NORMALMAP 1
        #define _DETAIL_MULX2 1
        #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
        float3 Wind(float3 p)
        {
            // The eleven sewn loops sit 3.61 m above the foot of each pole.
            float3 pole=TransformObjectToWorld(float3(0,0,0));
            float3 v=TransformObjectToWorld(p)-pole;
            float drop=saturate((3.56-v.y)/2.08);
            float gust=dot(pole.xz,float2(.41,.22))-1.68*_Time.y;
            float wave=gust+5.1*drop-2.6*v.x;
            float roll=sin(wave)+.29*sin(wave*2.4+v.x);
            float bend=drop*(.58+.42*drop);
            v.z-=bend*(.177+.102*roll+.031*sin(gust));
            v.x+=bend*(.089+.065*sin(gust+.85*drop));
            v.y+=bend*(.032+.026*cos(wave));
            return TransformWorldToObject(pole+v);
        }
        ENDHLSL
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Flap
            #pragma fragment LitPassFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            TEXTURE2D(_Stitch); SAMPLER(sampler_Stitch);
            // The wolf is sewn over the wool: thread by thread, across the whole cloth.
            void Embroidered(float2 uv,out SurfaceData s)
            {
                InitializeStandardLitSurfaceData(uv,s);
                float2 cloth=(uv-_BaseMap_ST.zw)/_BaseMap_ST.xy;
                float3 sewn=SAMPLE_TEXTURE2D(_Stitch,sampler_Stitch,float2(cloth.x/1.45,(cloth.y+.36)/2.81)).rgb;
                if(sewn.b<=0)return;
                float thread=saturate(sewn.r+sewn.g);
                float3 dye=(float3(.93,.38,.036)*sewn.r+float3(.80,.68,.44)*sewn.g)/max(thread,.001);
                s.albedo=lerp(s.albedo,dye*.82,thread)*sewn.b;
                s.smoothness=lerp(s.smoothness,.34,thread);
                s.normalTS=normalize(lerp(s.normalTS,float3(0,0,1),thread*.6));
            }
            #define InitializeStandardLitSurfaceData Embroidered
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            Varyings Flap(Attributes input)
            {
                input.positionOS.xyz=Wind(input.positionOS.xyz);
                return LitPassVertex(input);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            Cull [_Cull]
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Flap
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            Varyings Flap(Attributes input)
            {
                input.positionOS.xyz=Wind(input.positionOS.xyz);
                return ShadowPassVertex(input);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthOnly"}
            Cull [_Cull]
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Flap
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_fragment _ _WRITE_RENDERING_LAYERS
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            Varyings Flap(Attributes input)
            {
                input.position.xyz=Wind(input.position.xyz);
                return DepthOnlyVertex(input);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthNormals"}
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Flap
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            Varyings Flap(Attributes input)
            {
                input.positionOS.xyz=Wind(input.positionOS.xyz);
                return DepthNormalsVertex(input);
            }
            ENDHLSL
        }
    }
}
