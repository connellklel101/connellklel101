using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        void JorvikField()
        {
            Hills(new V(0,0,8),89,78,false,.39f);
            var stone=FieldArt.Surface("mossy_stone_wall",new Color(.72f,.68f,.61f),.18f);
            var waterfront=FieldArt.Surface("brown_mud_rocks_01",new Color(.63f,.58f,.49f),.44f);
            for(int i=0;i<3;i++) Rigging(GameObject.Find("Ouse ship "+i).transform);
            for(int i=-56;i<75;i++)
            {
                V Edge(float z)=>new V(30+Sin(.49f*z)*.33f+.47f*Sin(z*.21f),.008f,z);
                var p=Edge(i);
                land.Patch(waterfront,p,Edge(i+1),new V(32,.008f,i+1),new V(32,.008f,i));
                for(int n=0;n<6;n++) Rock(new V(R(30.8f,32.3f),-.08f,i+R(0,1)),R(.08f,.29f));
                bool berthEdge=Abs(i+19)<=2 || Abs(i+4)<=2 || Abs(i-11)<=2;
                if(i%3!=0 && berthEdge)
                {
                    // Keep subsequent trees and paths seeded as before, without reeds through the planks.
                    for(int n=0;n<1+19*7;n++)random.NextDouble();
                }
                else if(i%3!=0) Tufts(p,19,.79f,R(.35f,.88f),true);
                Tree(new V(R(63,78),0,i),R(4,13));
                Tree(new V(R(-60,-34),0,i),R(5,12));
            }
            for(int berth=0;berth<3;berth++)
            {
                float z=-19+15*berth;
                for(int plank=0;plank<16;plank++)random.NextDouble();
                foreach(int s in Sides)
                {
                    V post=new V(31.9f,0,z+s*1.09f);
                    c.Tube(bark,post-V.up*.42f,post+V.up*.84f,.127f,.102f,11);
                    for(int j=0;j<6;j++)
                        c.Tube(straw,post+V.up*(.48f+j*.034f),post+V.up*(.51f+j*.034f),.139f,.139f,14);
                    V rope=post+V.up*.57f;
                    for(int j=1;j<=12;j++)
                    {
                        float t=j/12f;
                        var end=post+new V((1.26f+.43f*berth)*t,.57f+.12f*t-.28f*Sin(PI*t),s*3.34f*t);
                        c.Tube(straw,rope,end,.024f,.024f,6);
                        rope=end;
                    }
                    bool wall=berth==2 && s>0;
                    Cask(new V(29.4f,0,wall?12.55f:z+3.6f*s),R(.84f,1.14f));
                    Cask(new V(28.6f,0,wall?13.1f:z+4.15f*s),R(.61f,.84f));
                }
            }
            HouseFinish.OuseBerths(GameObject.Find("Ouse meadow").transform);
            HouseFinish.OuseCargo(GameObject.Find("Ouse meadow").transform);
            for(int i=0;i<105;i++)
            {
                Tree(new V(R(-42,31),0,R(-55,-40)),R(4,10));
                Tufts(new V(R(-29,27),0,R(-36,11)),12,.91f,.22f);
            }
            // The Roman arch is faced on both sides. The old gate lintel carries the weight.
            foreach(int side in Sides)
            {
                for(int i=0;i<25;i++)
                {
                    float a=PI*(i+.5f)/25;
                    c.Box(i%4==0?granite:stone,new V(3.36f*Cos(a),2.17f+2.77f*Sin(a),15+side*1.08f),
                        new V(.44f,.83f,.42f),Quaternion.Euler(0,0,a*Rad2Deg-90));
                }
                for(int i=0;i<7;i++)
                    c.Box(stone,new V(side*3.12f,.18f+i*.354f,15),.61f,.337f,3.44f);
                Standard(new V(side*3.76f,2,12.17f),side>0?red:blue);
                for(int i=0;i<5;i++)
                {
                    float x=side*(8+i*5.42f);
                    c.Box(stone,new V(x,2.45f,13.66f),1.11f,4.9f,.87f);
                    c.Box(granite,new V(x,4.94f,13.66f),1.35f,.27f,1.1f);
                    for(int j=0;j<22;j++) Tufts(new V(x+R(-2,2),0,R(12.8f,13.8f)),6,.44f,R(.19f,.63f));
                    if(i%2==1) Standard(new V(x,1.2f,13.05f),red);
                }
                c.Box(bark,new V(side*19,4.66f,13.94f),24,.16f,.21f);
                for(int i=0;i<29;i++)
                    c.Box(stone,new V(side*(i+.5f),i<7?7.91f:5.44f,15),.72f,R(.62f,.93f),1.42f);
                for(int i=0;i<7;i++)
                {
                    var p=new V(side*8.41f,0,19+i*4.8f);
                    float h=R(1.5f,4.7f);
                    c.Box(stone,p+V.up*.21f,1.28f,.42f,1.28f);
                    for(float y=.42f;y<h;y+=.61f)
                        c.Tube(granite,p+V.up*y,p+V.up*(y+.59f),.48f-y*.021f,.47f-y*.021f,14);
                    for(int j=0;j<14;j++) Rock(p+new V(R(-1.36f,1.36f),-.061f,R(-1,1)),R(.11f,.37f));
                }
                for(int i=0;i<9;i++)
                {
                    var p=new V(side*R(17,29),0,22+i*5.9f);
                    HouseFinish.Burgh(GameObject.Find("Ouse meadow").transform,p,side,i);
                }
            }
            for(int i=0;i<28;i++)
            {
                float a=2*PI*i/28;
                if(Abs(Sin(a))<.29f || Abs(Cos(a))<.22f) continue;
                V p=new V(6.47f*Sin(a),0,6+5.48f*Cos(a));
                var high=p+new V(R(-.19f,.19f),R(2.34f,3.12f),R(-.17f,.17f));
                c.Tube(bark,p,high,.031f,.024f);
                c.Tube(iron,high,high+V.up*.29f,.068f,.003f,5);
                c.Tube(gold,high-V.up*.063f,high,.036f,.036f);
            }
            HouseFinish.OuseMarket(GameObject.Find("Ouse meadow").transform);
            for(int i=0;i<5;i++)
            {
                var p=new V(17,0,-22+i*6);
                // Keep the original seed progression of valances and vessels for the rest of the city.
                for(int n=0;n<(i==3?18:19);n++)random.NextDouble();
                Cask(p+new V(1.1f,0,2.16f),R(.74f,1.14f));
            }
            HouseFinish.WestCamp(GameObject.Find("Ouse meadow").transform);
            for(int i=0;i<12;i++)
            {
                V p=new V(-20-8*(i/6),0,-31+i%6*7.4f);
                Cask(p+V.right*2.65f,.81f);
            }
            foreach(var p in new[]{new V(-6,0,-16),new V(6,0,-20),new V(2,0,47),new V(-10,0,-7)})
            {
                for(int i=0;i<14;i++) Rock(p+new V(.78f*Sin(i*.449f),0,.78f*Cos(i*.449f)),.214f);
                for(int i=0;i<5;i++) c.Box(bark,p+V.up*(.1f+i*.069f),new V(1.13f,.13f,.17f),Quaternion.Euler(0,i*69,0));
                Flame(p+V.up*.31f,.78f,.62f,.85f);
                Drift("Woodsmoke",p+V.up*.91f,new V(.67f,.5f,.5f),new Color(.35f,.31f,.25f,.18f),new Color(.53f,.54f,.57f,0),5,5,.46f,3,.91f,.31f);
                HaldwickBuilder.Fire("Hearth",plants,p+V.up*.79f,6,7);
            }
            Standard(new V(-16,0,-10),red);
            Logs(new V(-9,0,-18));
        }
    }
}
