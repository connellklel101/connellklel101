#ifndef WOLF_TREE_FORM
#define WOLF_TREE_FORM
// How a tree stands and moves, the same in every pass. One mesh holds an oak and a birch (uv2.y 1 and 2); where it stands
// says which is drawn. Colour: R how far it sways, G when, B moss on bark or flutter on leaf, A open to the sky.
bool Stand(inout float4 os,float2 kind,half4 colour,out half chance)
{
    float3 root=UNITY_MATRIX_M._m03_m13_m23;
    float size=length(UNITY_MATRIX_M._m00_m10_m20)*.01;   // the models import at a hundredth
    chance=frac(sin(dot(floor(root.xz*8+.5),float2(12.9898,78.233)))*43758.5453);
    float which=floor(kind.y+.02);
    // The great trees are all oaks.
    if(which>0 && (which>1.5)!=(chance<.36 && size<2.3)) return false;
    float3 p=TransformObjectToWorld(os.xyz);
    float t=_Time.y,high=max(0,(p.y-root.y)/size);
    float gust=.5+.5*sin(t*.37+dot(root.xz,float2(.05,.031)))*cos(t*.23+root.x*.017);
    float3 wind=float3(.93,0,.36);
    float bough=sin(t*1.7+colour.g*6.28+chance*9)*.6+sin(t*3.1+colour.g*17)*.25;
    p+=wind*(high*high*.0011*(.6+.4*sin(t*.9+chance*6.3))*gust+bough*colour.r*.022*(.3+gust))*size;
    p.y+=bough*colour.r*.016*(.3+gust)*size;
    #ifdef _ALPHATEST_ON
    p+=float3(sin(t*7.3+p.x*9),cos(t*8.1+p.z*8),sin(t*6.7+p.y*9))*colour.b*.006*(.25+gust)*size;
    #endif
    os.xyz=TransformWorldToObject(p);
    return true;
}
#define OUT_OF_SIGHT float4(0,0,-9,1)
// A thin twig's cutout averages away in the smaller mips; this gives it back. A card seen edge on is a hard line and no
// twig, so it goes. Included before URP's pass, so that every pass cuts alike.
#if !defined(TREE_SHADOW) && defined(_ALPHATEST_ON)
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"
float4 _WolfSubject;   // FocusPuller: whoever must be seen, and whether there is anyone
// Leaves against the lens, or between it and whoever the shot is about, dissolve; the wood stays.
bool InTheWay(float3 p,float2 pixel)
{
    float3 eye=_WorldSpaceCameraPos,ray=_WolfSubject.xyz-eye,to=p-eye;
    float keep=smoothstep(.7,2.4,length(to));
    float along=dot(to,ray)/max(dot(ray,ray),.01);
    float off=length(to-ray*along);
    float open=lerp(.55,1.05,saturate(along));
    float clear=smoothstep(open*1.75,open,off)*smoothstep(1.0,.86,along)*step(0,along)*_WolfSubject.w;
    return keep*(1-clear)<InterleavedGradientNoise(pixel,0)*.98+.01;
}
#endif
half Thicken(half alpha,float2 uv,float4 at)
{
    float2 a=ddx(uv)*_BaseMap_TexelSize.zw,b=ddy(uv)*_BaseMap_TexelSize.zw;
    alpha*=1+max(0,.5*log2(max(dot(a,a),dot(b,b)))-.8)*.10*_OcclusionStrength;
    #ifndef TREE_SHADOW
    float3 p=ComputeWorldSpacePosition(at.xy*(_ScreenParams.zw-1),at.z,UNITY_MATRIX_I_VP);
    float facing=abs(dot(normalize(cross(ddx(p),ddy(p))),GetWorldSpaceNormalizeViewDir(p)));
    alpha*=lerp(1,smoothstep(.04,.30,facing),_OcclusionStrength);
    #ifdef _ALPHATEST_ON
    if(unity_OrthoParams.w<.5 && InTheWay(p,at.xy)) alpha=0;
    #endif
    #endif
    return alpha;
}
#define AlphaDiscard(alpha,cutoff) AlphaDiscard(Thicken(alpha,TREE_UV,TREE_AT),cutoff)
#endif
