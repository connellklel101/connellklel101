Shader "Wolf/Tree"
{
    // Bark, twig and leaf. Leaves are lit from both sides by the crown's own rounded normals, and let the sun through.
    Properties
    {
        _BaseMap("Colour, cutout",2D)="white"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
        [Normal] _BumpMap("Normal",2D)="bump"{}
        [NoScaleOffset] _Light("Light through, shelter, gloss",2D)="black"{}
        [NoScaleOffset] _Snow("Snow and mottle",2D)="gray"{}
        _BumpScale("Relief",Float)=1
        _Smoothness("Smoothness",Float)=.3
        _Cutoff("Cutoff",Range(0,1))=.4
        _Cull("Cull",Float)=2
        _OcclusionStrength("Hide cards seen edge on",Range(0,1))=0
        [HideInInspector] _AlphaToMask("",Float)=0
        [HideInInspector] _AlphaClip("",Float)=0
        [Toggle(_WINTER)] _Winter("Winter",Float)=0
    }
    HLSLINCLUDE
    #pragma target 3.5
    #pragma multi_compile_instancing
    ENDHLSL
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest"}
        Cull [_Cull]
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            AlphaToMask [_AlphaToMask]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _WINTER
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
            #define _NORMALMAP 1
            #define _ENVIRONMENTREFLECTIONS_OFF 1
            #define REQUIRES_WORLD_SPACE_POS_INTERPOLATOR 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define TREE_UV uv
            #define TREE_AT spot
            static float4 spot;
            #include "TreeForm.hlsl"
            TEXTURE2D(_Light); TEXTURE2D(_Snow); SAMPLER(sampler_Snow);
            static half4 grown;     // moss or flutter, open sky, papery bark, the tree's own number
            void Skin(float2 uv,float3 p,half3 n,half4 tangent,out SurfaceData s)
            {
                s=(SurfaceData)0;
                float2 across=ddx(uv),along=ddy(uv);
                #ifndef _ALPHATEST_ON
                // Two barks share a sheet, half each. A bigger tree has more ridges, not wider ones.
                float more=clamp(round(length(UNITY_MATRIX_M._m00_m10_m20)*.0075),1,3),side=uv.x<.5?0:.5;
                uv=float2(side+.5*frac((uv.x-side-.004)/.492*more),uv.y*more); across*=more; along*=more;
                #endif
                half4 c=SAMPLE_TEXTURE2D_GRAD(_BaseMap,sampler_BaseMap,uv,across,along);
                s.alpha=AlphaDiscard(c.a*_BaseColor.a,_Cutoff);
                half3 light=SAMPLE_TEXTURE2D_GRAD(_Light,sampler_BaseMap,uv,across,along).rgb;
                s.normalTS=UnpackNormalScale(SAMPLE_TEXTURE2D_GRAD(_BumpMap,sampler_BumpMap,uv,across,along),_BumpScale);
                n=normalize(n);
                half3 worn=normalize(tangent.xyz*s.normalTS.x+cross(n,tangent.xyz)*tangent.w*s.normalTS.y+n*s.normalTS.z);
                half leaf=smoothstep(.04,.2,light.r),sky=grown.y;
                half3 snow=SAMPLE_TEXTURE2D(_Snow,sampler_Snow,p.xz*.58+p.y*.21).rgb;
                half3 albedo=c.rgb*_BaseColor.rgb*lerp(1,lerp(half3(.84,.90,.88),half3(1.16,1.08,.92),grown.w),leaf);
                albedo=lerp(albedo,dot(albedo,.333)*half3(2.35,1.12,.52)+half3(.03,.008,0),grown.z*(1-leaf));
                half moss=smoothstep(.40,.72,grown.x*(.86+4*(snow.g-.385))+.16*worn.y+.22*(light.g-.8))*(1-leaf)*(1-grown.z);
                #ifndef _WINTER
                albedo=lerp(albedo,lerp(half3(.018,.036,.006),half3(.078,.128,.018),saturate(light.g*.8+7*(snow.g-.385))),moss*.88);
                #endif
                Light sun=GetMainLight(TransformWorldToShadowCoord(p));
                half3 v=GetWorldSpaceNormalizeViewDir(p);
                // The far side of a crown, seen from within, has its normals turned away: no gloss there.
                s.smoothness=light.b*_Smoothness*(1-moss*.7)*lerp(1,saturate(dot(worn,v)*3),leaf);
                #ifdef _WINTER
                // Snow lies on what faces up and is seen from above; under the bough it is still green.
                half ice=SAMPLE_TEXTURE2D(_Snow,sampler_Snow,p.zx*3.1+p.y*.75).g;
                half3 lie=normalize(cross(ddy(p),ddx(p))); lie*=lie.y<0?-1:1;
                half rise=lerp(worn.y*.8+n.y*.2,lie.y*.50+n.y*.42+worn.y*.14,leaf);
                rise+=.62*saturate(dot(worn,half3(-.93,0,-.36)))*smoothstep(.355,.41,SAMPLE_TEXTURE2D(_Snow,sampler_Snow,float2(p.x-p.z,p.y*.6)*.37).g*.5+ice*.5)*(1-leaf);   // driven onto the weather side
                half layer=smoothstep(.36,.70,rise+(snow.r-.385)*3)*lerp(smoothstep(.25,.8,sky),1,leaf);
                layer*=lerp(1,lerp(.16,1,smoothstep(-.08,.22,dot(lie,v)))*smoothstep(.30,.75,sky),leaf);
                layer=saturate(layer+(ice-.6)*layer*(1-layer))*lerp(1,smoothstep(.10,.46,rise+(ice-.385)*3+(snow.g-.385)*4),leaf);
                albedo=lerp(albedo,dot(albedo,half3(.3,.55,.15))*half3(.94,.98,1),.38);
                half3 lying=lerp(half3(.50,.56,.635),half3(.745,.76,.775),saturate(snow.g*(.88+.19*ice)*1.15));
                albedo=lerp(albedo,lying,layer); leaf*=1-layer; sky=lerp(sky,saturate(sky*1.3),layer);
                s.normalTS=lerp(s.normalTS,half3(0,0,1),layer*.6);
                #endif
                s.albedo=albedo*lerp(.80,1,sky)*lerp(1,light.g*.55+.45,leaf);
                s.occlusion=lerp(.45,1,sky)*lerp(.4,1,light.g);
                // Sun through the leaf: strongest looking toward it, and on the side of the crown it does not reach.
                half ahead=saturate(dot(-v,sun.direction)*.5+.5);
                half through=leaf*light.r*light.r*(.20+.95*ahead*ahead*ahead)*saturate(.75-.45*dot(worn,sun.direction));
                s.emission=albedo*half3(1.20,1.32,.42)*sun.color*(through*sun.shadowAttenuation*smoothstep(.2,.9,sky)+leaf*light.g*(.05+.09*sky));   // and what the leaves pass on into the shade
            }
            #define InitializeStandardLitSurfaceData(uv,data) Skin(uv,input.positionWS,input.normalWS,input.tangentWS,data)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            struct Grown { Varyings v; half4 k:TEXCOORD12; };
            Grown vert(Attributes a,half4 colour:COLOR)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                Grown o; half chance;
                bool here=Stand(a.positionOS,a.staticLightmapUV,colour,chance);
                o.v=LitPassVertex(a);
                if(!here) o.v.positionCS=OUT_OF_SIGHT;
                o.k=half4(colour.b,colour.a,saturate(frac(a.staticLightmapUV.y+.02)/.9-.022),chance);
                return o;
            }
            half4 frag(Grown i):SV_Target { half4 c; grown=i.k; spot=i.v.positionCS; LitPassFragment(i.v,c); return c; }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment ShadowPassFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #define TREE_SHADOW 1
            #define TREE_UV input.uv
            #define TREE_AT input.positionCS
            #include "TreeForm.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            Varyings vert(Attributes a,float2 kind:TEXCOORD1,half4 colour:COLOR)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                half chance; bool here=Stand(a.positionOS,kind,colour,chance);
                Varyings o=ShadowPassVertex(a); if(!here) o.positionCS=OUT_OF_SIGHT; return o;
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment DepthOnlyFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #define TREE_UV input.uv
            #define TREE_AT input.positionCS
            #include "TreeForm.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            Varyings vert(Attributes a,float2 kind:TEXCOORD1,half4 colour:COLOR)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                half chance; bool here=Stand(a.position,kind,colour,chance);
                Varyings o=DepthOnlyVertex(a); if(!here) o.positionCS=OUT_OF_SIGHT; return o;
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthNormalsOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment DepthNormalsFragment
            #pragma shader_feature_local _ALPHATEST_ON
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #define TREE_UV input.uv
            #define TREE_AT input.positionCS
            #include "TreeForm.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            Varyings vert(Attributes a,float2 kind:TEXCOORD1,half4 colour:COLOR)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                half chance; bool here=Stand(a.positionOS,kind,colour,chance);
                Varyings o=DepthNormalsVertex(a); if(!here) o.positionCS=OUT_OF_SIGHT; return o;
            }
            ENDHLSL
        }
    }
}
