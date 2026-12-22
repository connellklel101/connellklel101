using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    internal static partial class Wardrobe
    {
        static void Portrait(Carving c, Material skin,Material hair,bool braids,bool beard,bool monk,bool grey)
        {
            var iris=grey || braids ? Mat("M_SlateEyes",new Color(.165f,.247f,.29f),.54f):
                Mat("M_HazelEyes",new Color(.235f,.15f,.07f),.53f);
            var ink=Mat("M_Lashes",new Color(.086f,.047f,.032f),.11f);
            var lips=Mat("M_Lip",new Color(.51f,.225f,.166f),.33f);
            var eye=Mat("M_Sclera",new Color(.60f,.558f,.51f),.47f);
            var highlight=Mat("M_EyeLight",Color.white,.71f);
            var strand=Mat("M_Locks_"+hair.name,Color.Lerp(hair.GetColor("_BaseColor"),new Color(.167f,.076f,.041f),.41f),.21f);
            var shade=Mat("M_Socket",new Color(.537f,.299f,.214f),.23f);
            float Bell(float t)=>Exp(-t*t);
            // A single smooth surface per strand avoids the hard joint at every bend.
            void Lock(Material m,int steps,System.Func<float,V> path,float root,float tip)
            {
                c.Surface(m,8,steps,(a,t)=>{
                    float u=1-t;
                    float r=Lerp(root,tip,u*u);
                    return path(u)+new V(Cos(a)*r,0,Sin(a)*r);
                });
            }
            // The jaw narrows below the cheekbones. The eye sockets sit behind the brow.
            c.Surface(skin,64,56,(a,t)=>{
                float y=1.641f-.146f*Cos(PI*t),r=Sin(PI*t);
                float front=Sin(a);
                float x=.117f*r*Cos(a)*Lerp(braids?.73f:beard?.945f:.84f,1,SmoothStep(0,1,InverseLerp(1.52f,1.62f,y)));
                float z=.132f*r*front;
                if(front>0)
                {
                    float side=Abs(x);
                    float sculpt=.032f*Bell((y-1.533f)/.052f)+.013f*Bell((y-1.596f)/.039f)
                        +.009f*Bell((y-1.66f)/.013f)-.014f*Bell((y-1.636f)/.018f)*Bell((side-.045f)/.028f)
                        +.008f*Bell((y-1.607f)/.02f)*Bell((side-.064f)/.024f)
                        +.005f*Bell((y-1.563f)/.024f)*Bell(x/.041f)
                        +.012f*Bell((y-1.632f)/.026f)*Bell(x/.014f);
                    z+=sculpt*front*SmoothStep(0,1,InverseLerp(1.495f,1.52f,y));
                }
                return new V(x,y,z);
            });
            c.Surface(skin,24,24,(a,t)=>{
                float tip=Bell((t-.175f)/.156f);
                float width=(.011f+.007f*tip)*(braids?.83f:1)*SmoothStep(0,1,Min(1,t*9));
                return new V(width*Cos(a),1.583f+.083f*t,
                    .135f-.017f*t+.012f*tip+(.017f+.006f*tip)*Sin(a));
            });
            for(int row=-1;row<=1;row++)
            {
                int line=row;
                c.Surface(line==0?ink:lips,12,30,(a,t)=>{
                    float x=2*t-1, w=1-x*x;
                    float bow=.0017f*Bell((Abs(x)-.34f)/.23f);
                    float y=1.564f-.0019f*x*x+line*.0033f*w+(line>0?bow:0);
                    float z=.146f-.010f*x*x;
                    return new V(.031f*x,y-Cos(a)*w*(line==0?.0009f:.0042f),
                        z+Sin(a)*w*(line==0?.0048f:.004f));
                });
            }
            for(int s=-1;s<=1;s+=2)
            {
                c.Oval(skin,new V(s*.013f,1.593f,.146f),.011f,.009f,.011f);
                c.Oval(ink,new V(s*.012f,1.589f,.155f),.004f,.0024f,.003f);
                c.Oval(skin,new V(s*.112f,1.61f,-.008f),.018f,.037f,.022f,16);
                c.Oval(lips,new V(s*.122f,1.611f,.003f),.008f,.019f,.012f);
                var p=new V(s*.041f,1.634f,.117f);
                c.Oval(eye,p,.022f,.009f,.012f,20);
                c.Oval(iris,p+V.forward*.011f,.0078f,.0081f,.0036f,16);
                c.Oval(ink,p+V.forward*.014f,.0037f,.0042f,.0016f);
                c.Oval(highlight,p+new V(-.002f,.0024f,.016f),.0013f,.0013f,.001f,8);
                V Lid(float u)=>p+new V(s*.022f*u,.009f*(1-u*u)+u*.002f,.009f-.007f*u*u-.003f*u);
                for(int i=-4;i<4;i++)
                    c.Tube(ink,Lid(i*.25f),Lid((i+1)*.25f),.0015f,.0015f,6);
                V Lower(float u)=>p+new V(s*.022f*u,-.008f*(1-u*u)+u*.002f,.009f-.007f*u*u-.003f*u);
                for(int i=-4;i<4;i++)
                {
                    c.Tube(skin,Lower(i*.25f),Lower((i+1)*.25f),.0022f,.0022f,6);
                    if(grey) c.Tube(shade,Lower(i*.25f)-V.up*.006f,Lower((i+1)*.25f)-V.up*.006f,.0008f,.0008f,5);
                }
                var peak=new V(.052f*s,1.662f,.129f);
                c.Tube(strand,new V(.019f*s,1.655f,.139f),peak,.0032f,.0039f,9);
                c.Tube(strand,peak,new V(.083f*s,1.65f,.105f),.0039f,.001f);
                if(beard)
                {
                    for(int j=0;j<6;j++)
                    {
                        float f=j/5f;
                        Lock(j%2==0?hair:strand,10,t=>new V(s*(.002f+.04f*Sin(1.48f*t)+f*.009f),
                            1.574f+.007f*f-.034f*t*t,.146f+.006f*Sin(PI*t)-.018f*t*t),.005f,.001f);
                    }
                    for(int j=0;j<19;j++)
                    {
                        float f=j/19f;
                        var upper=new V(s*(.003f+.096f*f),1.551f+.054f*f*f,.129f-.069f*f*f);
                        var lower=new V(s*.046f*f,1.433f+.057f*f+.009f*Cos(17*j),.148f-.025f*f);
                        Lock(j%3==0?hair:strand,10,t=>V.Lerp(upper,lower,t)+Sin(PI*t)*
                            new V(.0035f*Sin(9*t+j),0,.009f+.004f*Sin(11*t+j)),.012f,.001f);
                    }
                }
                if(braids)
                {
                    V Plait(float t)=>new V(s*(.102f+.124f*Sin(t*1.95f)),
                        1.694f-.455f*t,.041f+.24f*Sin(t*1.88f));
                    for(int j=0;j<3;j++)
                        Lock(j==1?strand:hair,92,t=>{
                            float phase=t*37+j*2.094f;
                            return Plait(t)+new V(.014f*Sin(phase),0,.009f*Sin(2*phase));
                        },.015f,.002f);
                    c.Tube(PlaceholderFigures.Gold,Plait(.861f),Plait(.904f),.024f,.023f,16);
                }
            }
            c.Surface(hair,36,15,(a,t)=>{
                float end=1.73f-.63f*Sin(a)+.052f*Sin(5*a);
                float angle=Lerp(monk?.72f:0,end,1-t);
                return new V(.126f*Cos(a)*Sin(angle),1.636f+.165f*Cos(angle),.148f*Sin(a)*Sin(angle));
            });
            for(int j=0;j<72;j++)
            {
                float a=j*PI/36;
                float end=1.73f-.63f*Sin(a)+.052f*Sin(5*a);
                V Sweep(float f)
                {
                    float t=Lerp(monk?.73f:.15f,end+.047f*Sin(j*4.6f),f);
                    return new V(.126f*Cos(a+.18f*f)*Sin(t),1.637f+.165f*Cos(t),.148f*Sin(a+.18f*f)*Sin(t));
                }
                for(int k=0;k<7;k++) c.Tube(j%3==0?strand:hair,Sweep(k/7f),Sweep((k+1)/7f),.0032f,k==6?.0006f:.0032f,6);
            }
            for(int j=0;j<42;j++)
            {
                float a=j*PI/21;
                if(Sin(a)>.55f) continue;
                V p=new V(.119f*Cos(a),1.684f,.142f*Sin(a));
                c.Tube(j%3==1?strand:hair,p,p+new V(.008f*Cos(a),-.074f+.067f*Sin(a),-.034f),.014f,.004f,7);
            }
        }
    }
}
