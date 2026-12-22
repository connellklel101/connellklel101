#ifndef WOLF_EYE_INCLUDED
#define WOLF_EYE_INCLUDED
// Where someone looks, in degrees from straight ahead: x to their own right, y down. UlfrPose sets it on each renderer.
float4 _Gaze;

struct EyeFrame { float side; float3 along,up; };

// The two eyes share one picture, turned over between them, with u running outward. The turning over tells which eye this is.
EyeFrame FrameOf(float3 position,float2 uv,half3 view)
{
    float3 px=ddx(position),py=ddy(position);
    float2 ux=ddx(uv),uy=ddy(uv);
    float det=ux.x*uy.y-ux.y*uy.x;
    EyeFrame f;
    f.side=dot(cross(px,py),view)*det>0?1:-1;
    float turn=det<0?-1:1;
    float3 a=(px*uy.y-py*ux.y)*turn,b=(py*ux.x-px*uy.x)*turn;
    f.along=a*rsqrt(max(dot(a,a),1e-20));
    f.up=b*rsqrt(max(dot(b,b),1e-20));
    return f;
}

// The gleam of a wet eye: the bright sky over the viewer's shoulder, small and sharp, in the same place in both eyes.
half3 Gleam(half3 n,half3 v,half3 light,float3 position)
{
    half3 across=normalize(cross(v,half3(0,1,0))+half3(1e-4,0,0));
    half3 from=normalize(v+half3(0,.62,0)+across*.42);
    half3 mirrored=reflect(-v,n);
    half spot=smoothstep(.945,.985,dot(mirrored,from));
    half low=smoothstep(.90,1,dot(mirrored,normalize(v-half3(0,.55,0)-across*.35)))*.10;
    return light*(spot+low)*(1-smoothstep(4,9,distance(position,_WorldSpaceCameraPos)));
}
#endif
