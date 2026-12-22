Shader "Wolf/Town"
{
    // Timber, daub, thatch and stone. UVs are in metres. Painted per corner: R sky seen, G moss (or rushes), B soot and mud, A the board's own tone.
    Properties
    {
        [NoScaleOffset] _BaseMap("Colour",2D)="white"{}
        [NoScaleOffset][Normal] _BumpMap("Relief",2D)="bump"{}
        [NoScaleOffset] _Finish("Occlusion, height, -, smoothness",2D)="white"{}
        _BaseColor("Tint",Color)=(1,1,1,1)
        _Size("Metres a repeat",Vector)=(2,2,0,0)
        _BumpScale("Relief",Float)=1
        _Shine("Smoothness",Float)=1
        _Metallic("Metal",Range(0,1))=0
        _Cutoff("Cut",Float)=0
        [NoScaleOffset] _Over("Moss or rushes (A cover)",2D)="black"{}
        [NoScaleOffset][Normal] _OverBump("Its relief",2D)="bump"{}
        _OverSize("Metres a repeat",Float)=1
        _Stain("Soot, mud",Color)=(.028,.021,.016,1)
        _Weave("Woven thread",Float)=0
        _Bounce("Firelight off the walls",Color)=(0,0,0,0)
        _Roofed("Kept under a roof",Range(0,1))=0
        _Frost("Snow lying",Float)=0
        [NoScaleOffset] _GlowMap("Coals",2D)="black"{}
        _Glow("Heat",Float)=0
        _Cull("Cull",Float)=2
    }
    HLSLINCLUDE
    #pragma target 4.5
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
    TEXTURE2D(_BumpMap); TEXTURE2D(_Finish); TEXTURE2D(_Over); TEXTURE2D(_OverBump); TEXTURE2D(_GlowMap);
    CBUFFER_START(UnityPerMaterial)
        half4 _BaseColor,_Stain,_Bounce; float4 _Size;
        half _BumpScale,_Shine,_Metallic,_Cutoff,_OverSize,_Weave,_Roofed,_Frost,_Glow,_Cull;
    CBUFFER_END
    struct Corner { float3 p:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; half4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct Pixel { float4 h:SV_POSITION; float3 pos:TEXCOORD0; half3 n:TEXCOORD1; half4 t:TEXCOORD2; float2 uv:TEXCOORD3; half4 c:TEXCOORD4; half fog:TEXCOORD5; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
    Pixel vert(Corner i)
    {
        Pixel o; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        o.pos=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.pos); o.n=TransformObjectToWorldNormal(i.n);
        o.t=half4(TransformObjectToWorldDir(i.t.xyz),i.t.w*GetOddNegativeScale()); o.uv=i.uv; o.c=i.c; o.fog=ComputeFogFactor(o.h.z);
        return o;
    }
    void Cut(Pixel i) { if(_Cutoff>0) clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv/_Size.xy).a-_Cutoff); }
    half Speck(float3 p) { p=frac(p*float3(.1031,.1030,.0973)); p+=dot(p,p.yxz+33.33); return frac((p.x+p.y)*p.z); }
    half Patch(float3 p)
    {
        float3 k=floor(p),f=p-k; f=f*f*(3-2*f); half2 a,b;
        half4 q=lerp(half4(Speck(k),Speck(k+float3(1,0,0)),Speck(k+float3(0,1,0)),Speck(k+float3(1,1,0))),half4(Speck(k+float3(0,0,1)),Speck(k+float3(1,0,1)),Speck(k+float3(0,1,1)),Speck(k+float3(1,1,1))),f.z);
        a=lerp(q.xz,q.yw,f.x); return lerp(a.x,a.y,f.y);
    }
    ENDHLSL
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Cull [_Cull]
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            half4 frag(Pixel i,bool front:SV_IsFrontFace):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); Cut(i);
                float2 uv=i.uv/_Size.xy; half3 N=normalize(i.n)*(front?1:-1),T=normalize(i.t.xyz),B=cross(N,T)*i.t.w;
                half4 fin=SAMPLE_TEXTURE2D(_Finish,sampler_BaseMap,uv);
                half3 col=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb*_BaseColor.rgb*(.62+.76*i.c.a);
                half3 nt=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BaseMap,uv),_BumpScale);
                half occ=fin.r,shine=fin.a*_Shine; float dist=distance(i.pos,_WorldSpaceCameraPos); half near=saturate(1.6-dist*.22);
                if(_Weave>0)
                {
                    // Weft floats over warp, a step along with each pick: seen close to, a twill.
                    float2 w=i.uv*_Weave; float pick=floor(w.y),run=frac(w.x*.5+pick*.25); half2 rib=half2(cos(run*6.2832),cos(frac(w.y)*6.2832));
                    half up=saturate(sin(run*3.1416))*saturate(sin(frac(w.y)*3.1416)*1.4); col*=lerp(1,.60+.62*up,near); nt.xy+=half2(rib.x*.30,rib.y*.42)*near; occ*=lerp(1,.75+.25*up,near);
                }
                half rag=Patch(i.pos*3.1)*.55+Patch(i.pos*11.7)*.45;
                half4 over=SAMPLE_TEXTURE2D(_Over,sampler_BaseMap,i.uv/_OverSize); half4 far=SAMPLE_TEXTURE2D(_Over,sampler_BaseMap,i.uv.yx/_OverSize*.37+.21); over.rgb=lerp(over.rgb,over.rgb*.5+far.rgb*.5,.6);
                half lie=smoothstep(.10,.34,i.c.g*1.35-rag*.62-(1-fin.g)*.22)*over.a*step(.02,i.c.g);
                col=lerp(col,over.rgb,lie); nt=lerp(nt,UnpackNormal(SAMPLE_TEXTURE2D(_OverBump,sampler_BaseMap,i.uv/_OverSize)),lie); shine=lerp(shine,.10,lie);
                half soot=saturate(i.c.b*(.72+.75*rag)); col=lerp(col,_Stain.rgb*(1+fin.g),soot*.93); shine=lerp(shine,.13,soot);
                half3 n=normalize(T*nt.x+B*nt.y+N*max(nt.z,.05));
                if(_Frost>0)
                {
                    half snow=smoothstep(.34,.60,n.y*.62+N.y*.38+rag*.26-.17+.10*fin.g)*_Frost*smoothstep(.18,.5,i.c.r);
                    snow=max(snow,_Frost*.16*smoothstep(.30,.95,rag+.30*(1-fin.g))*smoothstep(.35,.8,i.c.r)*(1-abs(N.y)));   // rime, not patches
                    col=lerp(col,half3(.80,.85,.92),snow); n=normalize(lerp(n,N,snow*.7)); shine=lerp(shine,.32,snow); occ=lerp(occ,1,snow*.6);
                }
                half3 V=GetWorldSpaceNormalizeViewDir(i.pos);
                InputData d=(InputData)0; d.positionWS=i.pos; d.positionCS=i.h; d.normalWS=n; d.viewDirectionWS=V; d.shadowCoord=TransformWorldToShadowCoord(i.pos); d.fogCoord=i.fog;
                d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.h); d.shadowMask=1;
                half sky=i.c.r*i.c.r*(1-_Roofed);
                // What a wall can't see of the sky, it sees of other walls the fire has lit.
                d.bakedGI=SampleSH(n)*sky+_Bounce.rgb*(1-sky)*(.62+.38*n.y*-1);
                SurfaceData s=(SurfaceData)0; s.albedo=col; s.metallic=_Metallic*(1-soot)*(1-lie); s.smoothness=shine; s.occlusion=occ*lerp(.35,1,i.c.r); s.alpha=1; s.normalTS=nt;
                if(_Glow>0) { half beat=.72+.28*sin(_Time.y*1.7+Patch(i.pos*4)*9)*Patch(i.pos*2+_Time.y*.23); s.emission=SAMPLE_TEXTURE2D(_GlowMap,sampler_BaseMap,uv).rgb*_Glow*beat*i.c.g; }
                half4 c=UniversalFragmentPBR(d,s); c.rgb=MixFog(c.rgb,i.fog); return half4(c.rgb,1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex cast
            #pragma fragment none
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection,_LightPosition;
            Pixel cast(Corner i)
            {
                Pixel o=vert(i);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l=normalize(_LightPosition-o.pos);
                #else
                float3 l=_LightDirection;
                #endif
                o.h=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.pos,o.n,l))); return o;
            }
            half4 none(Pixel i):SV_Target { Cut(i); return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment depth
            #pragma multi_compile_instancing
            half depth(Pixel i):SV_Target { Cut(i); return i.h.z; }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthNormals"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment facing
            #pragma multi_compile_instancing
            half4 facing(Pixel i,bool front:SV_IsFrontFace):SV_Target { Cut(i); return half4(normalize(i.n)*(front?1:-1),0); }
            ENDHLSL
        }
    }
}
