Shader "Wolf/Vapour"
{
    // Smoke, dust, breath, stains, splinters and rings: a 2x2 sheet (RG normal, B depth, A cover), lit by the scene.
    Properties
    {
        _Sheet("Shapes",2D)="white"{}
        _Density("Density",Float)=1
        _Wrap("Light passing through",Range(0,1))=.7
        _Gloss("Wet shine",Range(0,1))=0
        _Soft("Softness at surfaces (m)",Float)=.35
        _Near("Gone by, whole from (m)",Vector)=(.3,1,0,0)
        _Bias("Depth offset",Float)=0
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Blend One OneMinusSrcAlpha
            Cull Off ZWrite Off Offset [_Bias],[_Bias]
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_Sheet); SAMPLER(sampler_Sheet);
            CBUFFER_START(UnityPerMaterial)
                float4 _Near;
                float _Density,_Wrap,_Gloss,_Soft,_Bias;
            CBUFFER_END
            struct Vertex {float4 position:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0;};
            struct Render {float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float3 at:TEXCOORD1; half2 air:TEXCOORD2;};
            Render vert(Vertex v)
            {
                Render o;
                o.at=TransformObjectToWorld(v.position.xyz);
                o.pos=TransformWorldToHClip(o.at);
                o.color=v.color;
                o.uv=v.uv;
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                o.air.y=1;
                #else
                o.air.y=MainLightRealtimeShadow(TransformWorldToShadowCoord(o.at));
                #endif
                o.air.x=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(Render i):SV_Target
            {
                half4 s=SAMPLE_TEXTURE2D(_Sheet,sampler_Sheet,i.uv);
                float eye=i.pos.w;
                half a=saturate(s.a*_Density*i.color.a)*smoothstep(_Near.x,_Near.y,eye);
                clip(a-.003);
                float2 screen=GetNormalizedScreenSpaceUV(i.pos);
                if(_Soft>0) a*=saturate((LinearEyeDepth(SampleSceneDepth(screen),_ZBufferParams)-eye)/_Soft);
                float3 px=ddx(i.at),py=ddy(i.at),v=GetWorldSpaceNormalizeViewDir(i.at);
                float2 ux=ddx(i.uv),uy=ddy(i.uv);
                float turn=ux.x*uy.y-ux.y*uy.x<0?-1:1;
                float3 across=normalize((px*uy.y-py*ux.y)*turn),up=normalize((py*ux.x-px*uy.x)*turn),face=normalize(cross(px,py));
                face*=dot(face,v)<0?-1:1;
                half2 lean=s.rg*2-1;
                float3 n=normalize(across*lean.x+up*lean.y+face*sqrt(saturate(1-dot(lean,lean))+.02));
                Light sun=GetMainLight();
                half3 light=SampleSH(n)+sun.color*i.air.y*saturate((dot(n,sun.direction)+_Wrap)/(1+_Wrap)+_Wrap*.5*pow(saturate(-dot(v,sun.direction)),6));
                half3 shine=pow(saturate(dot(n,normalize(sun.direction+v))),70)*sun.color*i.air.y;
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.at;
                inputData.normalizedScreenSpaceUV=screen;
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light fire=GetAdditionalLight(lightIndex,i.at);
                    half3 lit=fire.color*fire.distanceAttenuation;
                    lit=lerp(dot(lit,half3(.4,.45,.15)),lit,.38)*half3(1.06,.98,.92); lit*=.55/(1+.7*max(lit.r,max(lit.g,lit.b)));   // a fire warms its smoke; it never paints it
                    light+=min(lit*saturate((dot(n,fire.direction)+_Wrap)/(1+_Wrap)),2);
                    shine+=min(lit,3)*pow(saturate(dot(n,normalize(fire.direction+v))),70);
                LIGHT_LOOP_END
                #endif
                shine+=SampleSH(reflect(-v,n))*(.04+.5*pow(1-saturate(dot(n,v)),4));
                half3 c=i.color.rgb*light*lerp(1,s.b*.7+.45,.8)+shine*_Gloss;
                return half4(MixFog(c,i.air.x)*a,a);
            }
            ENDHLSL
        }
    }
}
