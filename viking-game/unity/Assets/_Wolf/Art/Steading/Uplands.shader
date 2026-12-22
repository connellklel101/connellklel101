Shader "Wolf/Uplands"
{
    Properties
    {
        _Rock("Rock",2D)="gray"{}
        _Trees("Tree profiles",Float)=0
        _Winter("Snow",Float)=0
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma geometry shape
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Rock); SAMPLER(sampler_Rock);
            CBUFFER_START(UnityPerMaterial)
                float _Trees;
                float _Winter;
            CBUFFER_END
            struct Point {float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 fir:TEXCOORD1;};
            Point vert(float4 p:POSITION)
            {
                Point o=(Point)0;
                o.world=TransformObjectToWorld(p.xyz);
                o.p=TransformWorldToHClip(o.world);
                return o;
            }
            // A far tree is one triangle in the level: its highest corner is the tip, and boughs are cut from the rest.
            [maxvertexcount(3)]
            void shape(triangle Point t[3],inout TriangleStream<Point> made)
            {
                float3 y=float3(t[0].world.y,t[1].world.y,t[2].world.y);
                int tip=y.x>y.y?(y.x>y.z?0:2):(y.y>y.z?1:2);
                float own=frac(sin(dot(t[tip].world.xz,float2(12.9898,78.233)))*43758.5453);
                for(int k=0;k<3;k++)
                {
                    Point o=t[k];
                    o.fir=k==tip?float3(0,1,own):float3(k==(tip+1)%3?1:-1,0,own);
                    made.Append(o);
                }
            }
            half4 frag(Point i):SV_Target
            {
                float3 p=i.world;
                float2 uv=p.xz+float2(.35,.63)*p.y;
                float detail=SAMPLE_TEXTURE2D(_Rock,sampler_Rock,uv*.054).g;
                float mottle=SAMPLE_TEXTURE2D(_Rock,sampler_Rock,uv*.013).r;
                if(_Trees>.5)
                {
                    float needles=SAMPLE_TEXTURE2D(_Rock,sampler_Rock,float2(p.x+p.z,p.y*2.6)*.31).g;
                    float up=i.fir.y*lerp(6,10,i.fir.z)+i.fir.z*7+.7*needles*sign(i.fir.x);
                    float bough=lerp(1-frac(up),.5,saturate(1.4*fwidth(up)));
                    clip((1-i.fir.y)*lerp(.26,1,bough)*(.8+needles)-abs(i.fir.x)+.02);
                    detail=needles*lerp(.5,1.35,bough);
                }
                float3 mist=unity_FogColor.rgb;
                float day=smoothstep(.025,.2,max(mist.r,mist.b));
                float3 n=normalize(cross(ddy(p),ddx(p)));
                float direct=.55+.45*saturate(dot(n*sign(n.y),GetMainLight().direction));
                float3 rock=lerp(float3(.054,.085,.06),float3(.15,.146,.115),saturate(.84-abs(n.y)+mottle*2));
                float3 forest=lerp(float3(.014,.036,.026),float3(.061,.088,.06),saturate(3*mottle));
                float3 base=lerp(rock*direct,forest,_Trees)*(.66+detail*1.44);
                float strata=SAMPLE_TEXTURE2D(_Rock,sampler_Rock,float2(uv.x*.095,p.y*.33+mottle)).r;
                base*=lerp(.89+min(strata,.5)*.74,1,_Trees);
                float snow=saturate(.26+mottle*1.7+detail*.86+.013*p.y-.55*_Trees);
                base=lerp(base,float3(.45,.51,.57)*lerp(direct,.67,_Trees),snow*_Winter);
                float distanceToEye=distance(_WorldSpaceCameraPos,p);
                float haze=1-exp2(-.0075*distanceToEye);
                haze=saturate(haze+.09*saturate((7-p.y)*.12));
                return half4(lerp(base*lerp(.032,1,day),mist,haze),1);
            }
            ENDHLSL
        }
    }
}