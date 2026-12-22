Shader "Wolf/Meadow"
{
    // Living turf: every blade is made here from its tile and number, so nothing is stored but the map of where it grows.
    Properties
    {
        [NoScaleOffset] _Ground("Where it grows, ground height",2D)="black"{}
        [NoScaleOffset] _Drifts("Noise: bodies, wisps",2D)="gray"{}
    }
    HLSLINCLUDE
    #pragma target 4.5
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    TEXTURE2D(_Ground); SAMPLER(sampler_Ground);
    TEXTURE2D(_Drifts); SAMPLER(sampler_Drifts);
    CBUFFER_START(UnityPerMaterial)
        float4 _Field;      // map corner, metres to map
        float4 _Level;      // lowest ground, range, season's dryness, flowers
        float4 _Ring;       // grows in from x to y, dies out from z to w
        float4 _Blade;      // rungs, tile size, width, full height
        float4 _Eye;
        float4 _Tiles[512];
        float4 _Walkers[16];
    CBUFFER_END

    uint3 Scramble(uint3 v)
    {
        v=v*1664525u+1013904223u;
        v.x+=v.y*v.z; v.y+=v.z*v.x; v.z+=v.x*v.y;
        v^=v>>16u;
        v.x+=v.y*v.z; v.y+=v.z*v.x; v.z+=v.x*v.y;
        return v;
    }
    float3 Chance(uint3 v) { return (Scramble(v)&0xffffu)/65535.0; }

    struct Leaf { float3 pos,normal,tint; float up,keep; };

    Leaf Grow(uint vertex,uint tile)
    {
        Leaf o=(Leaf)0;
        uint verts=(uint)_Blade.x*2+1,blade=vertex/verts,k=vertex%verts;
        float up=(k/2)/_Blade.x,side=k==verts-1?0:(k%2)*2.0-1;
        float2 corner=_Tiles[tile].xy;
        uint3 key=uint3((uint2)((int2)round(corner*2)+40000),blade);
        float3 r=Chance(key),q=Chance(key+uint3(977,131,57));
        float2 root=corner+r.xy*_Blade.y;
        float2 nest=(floor(root*5.2)+.5+(Chance(uint3((uint2)((int2)floor(root*5.2)+40000),11)).xy-.5)*.9)/5.2;
        root=lerp(root,nest,.52*step(r.z,.72));
        float2 at=(root-_Field.xy)*_Field.zw;
        float2 ground=SAMPLE_TEXTURE2D_LOD(_Ground,sampler_Ground,at,0).rg;
        float grow=all(at>0&&at<1)?ground.r:0;
        float3 base=float3(root.x,_Level.x+ground.g*_Level.y,root.y);

        float broad=SAMPLE_TEXTURE2D_LOD(_Drifts,sampler_Drifts,root*.021,0).r;
        float2 clump=SAMPLE_TEXTURE2D_LOD(_Drifts,sampler_Drifts,root*.137+.3,0).rg;
        float dist=length(base-_Eye.xyz);
        // Each blade has its own threshold, so the rings hand over blade by blade and never as a line.
        float ring=smoothstep(0,.12,(dist-_Ring.x)/max(_Ring.y-_Ring.x,.01)-q.z*.88)*(1-smoothstep(.88,1,(dist-_Ring.z)/max(_Ring.w-_Ring.z,.01)+q.z*.88));
        float lush=saturate(.44+1.25*(broad-.42)+1.05*(clump.r-.45));
        float height=_Blade.w*(.34+.98*lush)*(.55+.75*q.x)*grow;
        height*=ring*smoothstep(.04,.16,grow-.10*q.y);
        o.keep=step(.012,height);

        // Trodden down and away from whoever stands in it.
        float2 lean=float2(cos(r.z*6.2832),sin(r.z*6.2832));
        float2 facing=lean;
        float bow=.25+.55*q.y;
        float2 pushed=0; float flat=0;
        [loop] for(int w=0;w<16;w++)
        {
            float2 off=root-_Walkers[w].xz;
            float len=length(off),press=(1-smoothstep(.14,.52,len))*_Walkers[w].w*step(abs(base.y-_Walkers[w].y),.7);
            pushed+=off/max(len,.05)*press; flat=max(flat,press);
        }
        height*=1-.62*flat;

        // Gusts cross the field in fronts, and each blade shivers on its own.
        float t=_Time.y; float2 wind=normalize(float2(.93,.36));
        float gust=SAMPLE_TEXTURE2D_LOD(_Drifts,sampler_Drifts,root*.017-wind*t*.052,0).r;
        gust=smoothstep(.36,.70,gust);
        float shiver=sin(t*(3.1+2.2*q.x)+r.z*40+dot(root,wind)*1.7);
        float2 blown=wind*(.10+.72*gust+.10*shiver*(.35+gust));
        float2 bend=lean*bow+blown+pushed*1.7;
        float reach=length(bend);
        bend*=height*up*up*.62;
        float rise=height*up*(1-.20*saturate(reach)*up);

        float2 across=float2(-facing.y,facing.x);
        float width=_Blade.z*(.85+.75*q.z)*(1-pow(up,1.7)*.93);
        // Never thinner than a pixel can hold, or a far field sparkles.
        width=max(width,dist*.00062*(1-.55*up));
        float bloom=step(1-_Level.w*smoothstep(.45,.62,clump.g),q.x*.5+r.y*.5)*step(dist,16);
        float head=bloom*smoothstep(.70,1,up);
        width=lerp(width,.013,head*(1-step(.99,up)));
        o.pos=base+float3(bend.x+across.x*side*width,rise-.012,bend.y+across.y*side*width);
        float3 stem=normalize(float3(bend.x*2,height*.9+.001,bend.y*2));
        float3 flatNormal=normalize(cross(stem,float3(across.x,0,across.y)));
        flatNormal*=flatNormal.y<0?-1:1;
        flatNormal=normalize(flatNormal+float3(across.x,0,across.y)*side*.55);
        o.normal=normalize(lerp(flatNormal,float3(0,1,0),.52+.30*saturate(dist/40)));
        o.up=up;

        // Fresh in the hollows, straw on the dry rises.
        float dry=saturate(_Level.z+.75*(.52-broad)+.45*(q.y-.5)+.25*(clump.g-.5));
        float3 fresh=lerp(float3(.050,.098,.018),float3(.090,.150,.030),q.x);
        float3 straw=lerp(float3(.205,.165,.062),float3(.300,.235,.098),q.z);
        o.tint=lerp(fresh,straw,dry*dry*.9+.06)*(.62+.85*up);
        o.tint=lerp(o.tint,q.y>.4?float3(.72,.70,.62):float3(.70,.50,.05),head);
        return o;
    }
    ENDHLSL
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+40"}
        Cull Off
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Pixel { float4 p:SV_POSITION; float3 pos:TEXCOORD0; float4 normal:TEXCOORD1; float4 tint:TEXCOORD2; };
            Pixel vert(uint v:SV_VertexID,uint i:SV_InstanceID)
            {
                Leaf l=Grow(v,i); Pixel o;
                o.p=l.keep>0?TransformWorldToHClip(l.pos):float4(0,0,-9,1);
                o.pos=l.pos; o.normal=float4(l.normal,l.up); o.tint=float4(l.tint,ComputeFogFactor(o.p.z));
                return o;
            }
            half4 frag(Pixel i):SV_Target
            {
                float3 n=normalize(i.normal.xyz),v=GetWorldSpaceNormalizeViewDir(i.pos);
                float up=i.normal.w,shut=lerp(.42,1,smoothstep(0,.6,up));
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.pos));
                float shade=sun.shadowAttenuation;
                float lit=saturate((dot(n,sun.direction)+.28)/1.28);
                // Light through the blade, strongest looking toward the sun.
                float through=pow(saturate(dot(-v,sun.direction)*.55+.45),4)*up;
                float gloss=pow(saturate(dot(n,normalize(sun.direction+v))),26)*.10*up;
                float3 light=sun.color*shade*(lit+through*float3(1.05,1.15,.45));
                light+=SampleSH(lerp(n,float3(0,1,0),.5));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.pos; inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light lamp=GetAdditionalLight(lightIndex,i.pos);
                    light+=lamp.color*lamp.distanceAttenuation*saturate(dot(n,lamp.direction)*.6+.4);
                LIGHT_LOOP_END
                #endif
                float3 colour=i.tint.rgb*light*shut+gloss*sun.color*shade;
                return half4(MixFog(colour,i.tint.w),1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthNormalsOnly"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Pixel { float4 p:SV_POSITION; float3 n:TEXCOORD0; };
            Pixel vert(uint v:SV_VertexID,uint i:SV_InstanceID)
            {
                Leaf l=Grow(v,i); Pixel o; o.n=float3(0,1,0);
                o.p=l.keep>0?TransformWorldToHClip(l.pos):float4(0,0,-9,1);
                return o;
            }
            // Up, not the blade's own way: occlusion then darkens between tufts and not every edge.
            half4 frag(Pixel i):SV_Target { return half4(normalize(i.n),0); }
            ENDHLSL
        }
    }
}
