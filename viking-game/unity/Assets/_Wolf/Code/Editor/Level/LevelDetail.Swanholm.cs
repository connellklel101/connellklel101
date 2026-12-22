using UnityEngine;
using Wolf.World;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    // Chapter 12: Wide Mere, the island of Swanholm and the props of the truce.
    internal sealed partial class LevelDetail
    {
        void Swanholm(Cyneburh town)
        {
            var swan=town.Swan;
            var frost=FieldArt.Surface("snow_02",new Color(.7f,.77f,.86f),.44f);
            var black=FieldArt.Surface("snow_02",new Color(.17f,.27f,.34f),.88f);
            var deep=FieldArt.Surface("mossy_rock",new Color(.115f,.23f,.33f),.92f);
            var pale=FieldArt.Surface("snow_02",new Color(.42f,.56f,.64f),.7f);
            var down=FieldArt.Surface("snow_02",new Color(.95f,.96f,.98f),.2f);
            var oak=FieldArt.Surface("dark_wooden_planks",new Color(.65f,.49f,.34f),.28f);
            var rawhide=FieldArt.Surface("brown_leather",new Color(.81f,.57f,.37f),.25f);
            void Wall(V at,V size)
            {
                var box=swan.gameObject.AddComponent<BoxCollider>();
                box.center=at;box.size=size;
            }
            Wall(new V(800,-.5f,232),new V(116,1,500));
            foreach(int s in Sides)Wall(new V(800+s*47,2,232),new V(1,5,500));
            foreach(int z in new[]{-9,470})Wall(new V(800,2,z),new V(96,5,1));

            var ice=new Carving();
            for(int i=0;i<12;i++)for(int j=0;j<60;j++)
            {
                V a=new V(752+i*8,-.012f,-16+j*8.2f);
                ice.Patch(black,a,a+new V(0,0,8.2f),a+new V(8,0,8.2f),a+new V(8,0,0));
            }
            // Pressure cracks run with the wind; frost gathers along them.
            for(int j=0;j<520;j++)
            {
                V p=new V(R(754,846),.001f,R(-8,462));
                for(int k=0;k<4;k++)
                {
                    V q=p+new V(R(-2.4f,2.4f),0,R(1,5));
                    ice.Beam(j%4==0?frost:pale,p,q,R(.012f,.045f),.004f);
                    p=q;
                }
                if(j%3==0)ice.Oval(frost,new V(p.x,-.02f,p.z),R(.5f,2.6f),.04f,R(1.4f,6),9);
            }
            foreach(var hole in Wolf.World.Cyneburh.ThinIce)Spring(hole,Wolf.World.Cyneburh.ThinRadius);
            foreach(int z in new[]{112,287})for(int k=0;k<3;k++)Spring(new V(771+k*3.4f,0,z-5+k*5),3.3f);
            void Spring(V p,float r)
            {
                ice.Oval(deep,p+V.up*.004f,r,.012f,r*.93f,17);
                for(int k=0;k<17;k++)
                {
                    float a=k*2.4f;
                    V from=p+new V(Cos(a)*r*R(.1f,.34f),.02f,Sin(a)*r*R(.1f,.34f)),to=p+new V(Cos(a+R(-.3f,.3f))*r*1.12f,.02f,Sin(a+R(-.3f,.3f))*r*1.12f);
                    ice.Beam(frost,from,to,R(.018f,.05f),.006f);
                }
            }
            // The Danes' sledge track crosses the straight line to the island.
            foreach(float off in new[]{-.45f,.45f})
                for(int j=0;j<60;j++)ice.Beam(frost,new V(765+j*1.2f+off,.003f,214+j*2.1f),new V(766.2f+j*1.2f+off,.003f,216.1f+j*2.1f),.09f,.007f);
            for(int j=0;j<46;j++)
            {
                float x=785+j*.7f;
                if(Abs(x-800)<2.6f)continue;
                V p=new V(x+R(-.2f,.2f),R(.02f,.16f),379+1.2f*Sin(j*.6f));
                ice.Box(j%3==0?frost:pale,p,new V(R(.7f,1.7f),R(.09f,.17f),R(.6f,1.3f)),Quaternion.Euler(R(-46,46),R(0,360),R(-34,34)));
            }
            ice.Save("WideMereIce",town.MereIce);

            var water=new Carving();
            for(int i=0;i<12;i++)for(int j=0;j<60;j++)
            {
                V a=new V(752+i*8,-.09f,-16+j*8.2f);
                water.Patch(town.River.sharedMaterial,a,a+new V(0,0,8.2f),a+new V(8,0,8.2f),a+new V(8,0,0));
            }
            for(int j=0;j<150;j++)
            {
                V p=new V(R(756,844),-.07f,R(330,460));
                if((p-new V(800,0,400)).magnitude<23)continue;
                float r=R(.4f,3.4f);
                for(int k=0;k<9;k++)
                {
                    V Edge(int n)=>p+new V(Cos(n*2*PI/9)*r*(.8f+.3f*PerlinNoise(j,n%9*.7f)),.05f,Sin(n*2*PI/9)*r*(.7f+.4f*PerlinNoise(n%9,j*.4f)));
                    water.Patch(frost,p+V.up*.05f,Edge(k+1),Edge(k));
                    water.Patch(pale,Edge(k),Edge(k+1),Edge(k+1)-V.up*.12f,Edge(k)-V.up*.12f);
                }
            }
            water.Save("WideMereThaw",town.MereWater);

            var isle=new Carving();
            V Ground(int i,int j)
            {
                float x=(i-26)*.95f,z=(j-20)*.95f;
                float edge=1-new Vector2(x/20f,z/14.6f).magnitude+.11f*(PerlinNoise(i*.21f,j*.21f)-.5f);
                return new V(800+x,Lerp(-.16f,.018f,SmoothStep(0,1,edge*7+.5f))+.018f*PerlinNoise(i*.6f,j*.6f),400+z);
            }
            for(int i=0;i<52;i++)for(int j=0;j<40;j++)isle.Patch(frost,Ground(i,j),Ground(i,j+1),Ground(i+1,j+1),Ground(i+1,j));
            for(int j=0;j<150;j++)
            {
                float a=j*2*PI/150,r=R(.86f,1.05f);
                V p=new V(800+Cos(a)*20*r,0,400+Sin(a)*14.4f*r);
                bool path=Abs(p.x-800)<2.4f&&p.z<400||Abs(p.x-805.5f)<2.2f&&p.z>400;
                if(path)continue;
                if(j%2==0)Tufts(p,9,.8f,R(.9f,1.75f),true);
                if(j%3==0)isle.Oval(frost,p-V.up*.1f,R(.7f,1.9f),R(.2f,.42f),R(.6f,1.6f),10);
            }
            // The fire-ring, two seats and what has been burned already.
            V fire=new V(800,0,400);
            for(int j=0;j<11;j++)isle.Oval(granite,fire+new V(Cos(j*.571f)*.83f,.07f,Sin(j*.571f)*.83f),R(.17f,.25f),R(.13f,.2f),R(.15f,.23f),9);
            for(int j=0;j<7;j++)
            {
                float a=j*.9f;
                isle.Tube(j%2==0?bark:oak,fire+new V(Cos(a)*.62f,.06f,Sin(a)*.62f),fire+new V(-Cos(a)*.09f,.41f,-Sin(a)*.09f),.071f,.05f,8);
            }
            isle.Oval(deep,fire+V.up*.012f,.71f,.03f,.71f,14);
            void Seat(V p,float w)
            {
                isle.Tube(bark,p-V.right*w+V.up*.24f,p+V.right*w+V.up*.25f,.25f,.235f,14);
                foreach(int s in Sides)isle.Tube(oak,p+V.right*(s*w)+V.up*.245f,p+V.right*(s*(w+.012f))+V.up*.245f,.215f,.21f,14);
                for(int k=0;k<5;k++)isle.Oval(frost,p+new V(R(-w,w),.47f,R(-.05f,.12f)),R(.12f,.32f),.035f,R(.07f,.13f),8);
                Wall(p+V.up*.22f,new V(w*2,.42f,.36f));
            }
            Seat(new V(800.3f,0,402.62f),1.25f);
            Seat(new V(800,0,397.1f),.62f);
            for(int j=0;j<5;j++)isle.Beam(oak,new V(798+j*.13f,.07f+.09f*(j%2),403.6f),new V(798.4f+j*.1f,.07f+.09f*(j%2),404.6f),.09f);
            isle.Save("SwanholmIsle",swan);
            FieldArt.Place("Bare",plants,new V(792,-.1f,408.4f),40,10.5f/4.5f,true);
            FieldArt.Place("Stump0",plants,new V(809.5f,0,408),110,.9f,true);
            FireMotion(Flame(fire+V.up*.14f,.7f,.68f,.98f,swan));
            HaldwickBuilder.Fire("Truce fire",swan,fire+V.up*.7f,15,8);
            Drift("Truce smoke",fire+V.up*1.2f,new V(.42f,.42f,.1f),new Color(.36f,.37f,.39f,.4f),new Color(.63f,.66f,.7f,.05f),7,9,1.15f,4,1.25f,.33f,swan);
            for(int j=0;j<9;j++)
                Drift("Mere snow",new V(800,8,18+j*52),new V(84,54,1),Color.white,new Color(.9f,.95f,1,.3f),j>5?240:120,7,.047f,.7f,-1.7f,.5f,swan);

            // The reed bank the ravens come out of, the western reeds and the far shore.
            for(int j=0;j<230;j++)
            {
                Tufts(new V(R(757,770),0,R(20,372)),7,1.1f,R(1,1.9f),true);
                if(j<120)Tufts(new V(R(812,843),0,R(428,452)),10,1,R(1.3f,2.2f),true);
                if(j<120)Tufts(new V(R(828,845),0,R(10,360)),6,1.1f,R(.8f,1.5f),true);
                if(j<90)Tufts(new V(R(755,808),0,R(444,462)),7,1.1f,R(.9f,1.7f),true);
                if(j%3==0)Tree(new V(800+(j%2==0?1:-1)*R(50,74),0,R(-10,470)),R(5,12),true);
                if(j%5==0)Tree(new V(R(760,840),0,R(466,486)),R(5,12),true);
            }
            Hills(new V(800,0,235),84,275,true,.55f);
            var bird=new Carving();
            bird.Oval(down,new V(0,.21f,-.02f),.21f,.2f,.41f,16);
            foreach(int s in Sides)bird.Oval(down,new V(s*.135f,.29f,-.11f),.085f,.145f,.35f,12);
            bird.Tube(down,new V(0,.27f,-.36f),new V(0,.36f,-.62f),.09f,.01f,8);
            V[] neck={new(0,.27f,.31f),new(0,.46f,.4f),new(0,.63f,.33f),new(0,.76f,.29f),new(0,.85f,.34f)};
            for(int k=1;k<neck.Length;k++){bird.Tube(down,neck[k-1],neck[k],.071f-.008f*k,.065f-.008f*k,10);bird.Oval(down,neck[k],.064f-.008f*k,.064f-.008f*k,.064f-.008f*k,10);}
            bird.Oval(down,new V(0,.865f,.38f),.044f,.044f,.072f,10);
            bird.Tube(red,new V(0,.853f,.43f),new V(0,.836f,.535f),.023f,.012f,8);
            var swanMesh=bird.Save("FrozenSwan",Group("Frozen swan",swan));
            var first=swan.Find("Frozen swan");
            var coat=first.GetComponentInChildren<MeshRenderer>().sharedMaterials;
            first.SetPositionAndRotation(new V(777.4f,-.07f,146),Quaternion.Euler(0,64,0));
            for(int j=1;j<9;j++)
            {
                var other=Group("Frozen swan",swan);
                other.SetPositionAndRotation(new V(775+R(-2,3.4f),R(-.12f,-.05f),146+j*4.2f+(j>4?96:0)),Quaternion.Euler(0,R(0,360),0));
                other.localScale=V.one*R(.9f,1.1f);
                other.gameObject.AddComponent<MeshFilter>().sharedMesh=swanMesh;
                other.gameObject.AddComponent<MeshRenderer>().sharedMaterials=coat;
            }

            // An ice-punt: flat, tarred, on ash runners.
            var skiff=new Carving();
            for(int k=-4;k<=4;k++)skiff.Box(oak,new V(.17f*k,0,0),.166f,.06f,4.2f);
            foreach(int s in Sides)
            {
                for(int j=0;j<3;j++)skiff.Box(timber,new V(s*(.8f+.03f*j),.07f+.1f*j,0),.06f,.1f,4.3f+.07f*j);
                skiff.Beam(bark,new V(s*.55f,-.07f,-2),new V(s*.55f,-.07f,2.1f),.06f);
                skiff.Box(oak,new V(0,.19f,s*2.12f),1.66f,.31f,.08f);
                for(int j=-2;j<=2;j++)skiff.Box(bark,new V(s*.74f,.12f,j*.8f),.06f,.28f,.08f);
                skiff.Box(bark,new V(0,.27f,s*1.1f),1.58f,.06f,.27f);
            }
            skiff.Save("IcePunt",town.Skiff);
            var axe=new Carving();
            axe.Tube(timber,V.back*.34f,V.forward*.5f,.019f,.016f,12);
            for(int k=0;k<9;k++)axe.Tube(rawhide,V.back*(.3f-k*.02f),V.back*(.284f-k*.02f),.022f,.021f,10);
            axe.Save("GreyWolfHaft",town.GreyWolf);
            var head=Group("Axe head",town.GreyWolf);head.localPosition=V.forward*.45f;head.localRotation=Quaternion.Euler(0,0,0);
            YuleBuilder.Axe(head);
            var toy=new Carving();
            toy.Oval(oak,V.up*.021f,.017f,.021f,.043f,12);
            foreach(int s in Sides)foreach(int f in Sides)toy.Tube(oak,new V(s*.011f,.014f,f*.027f),new V(s*.012f,-.038f,f*.03f),.0075f,.0055f,7);
            toy.Tube(oak,new V(0,.029f,.032f),new V(0,.063f,.052f),.0125f,.009f,8);
            toy.Oval(oak,new V(0,.067f,.063f),.0085f,.0095f,.021f,9);
            foreach(int s in Sides)toy.Tube(oak,new V(s*.005f,.073f,.052f),new V(s*.006f,.083f,.05f),.003f,.0008f,5);
            toy.Tube(bark,new V(0,.03f,-.04f),new V(0,-.004f,-.055f),.005f,.0025f,6);
            toy.Save("CarvedHorse",town.Toy);
            var knife=new Carving();
            knife.Tube(rawhide,V.back*.09f,V.zero,.011f,.012f,9);
            knife.Box(iron,V.forward*.05f,.0035f,.017f,.1f);
            knife.Save("WhittlingKnife",town.Whittle);
            var token=Object.Instantiate(town.Signet,town.Token);token.localPosition=V.zero;token.localRotation=Quaternion.identity;
            var pouch=new Carving();
            pouch.Oval(rawhide,V.zero,.063f,.071f,.055f,12);
            pouch.Tube(rawhide,V.up*.05f,V.up*.1f,.022f,.041f,10);
            pouch.Tube(bark,V.up*.058f,V.up*.066f,.027f,.027f,10);
            pouch.Save("SilverPouch",town.Pouch);
            var lamp=new Carving();
            lamp.Box(iron,V.down*.33f,.13f,.015f,.13f);lamp.Box(iron,V.down*.13f,.14f,.02f,.14f);
            foreach(int s in Sides)foreach(int f in Sides)lamp.Beam(iron,new V(s*.058f,-.33f,f*.058f),new V(s*.058f,-.13f,f*.058f),.011f);
            lamp.Beam(iron,V.zero,V.down*.12f,.008f);
            lamp.Tube(gold,V.down*.31f,V.down*.23f,.026f,.012f,8);
            lamp.Save("PosternLantern",town.Lantern);
            HaldwickBuilder.Fire("Lantern light",town.Lantern,V.down*.25f,7,5);
            var cord=new Carving();
            for(int k=0;k<4;k++)foreach(int s in Sides)
                for(int n=0;n<10;n++)
                {
                    V P(int q)=>new V(s*.045f+Cos(q*.628f)*.038f,Sin(q*.628f)*.036f,-.03f+k*.013f);
                    cord.Beam(rawhide,P(n),P(n+1),.011f);
                }
            cord.Save("WristCord",town.Tether);
            town.Splash=Drift("Meltwater",V.zero,new V(1.5f,1.5f,.1f),new Color(.8f,.9f,1,.9f),new Color(.7f,.83f,.93f,.1f),160,.7f,.16f,1.6f,4.2f,0,swan);
            var burst=town.Splash.main;burst.loop=false;burst.duration=.35f;burst.prewarm=false;burst.playOnAwake=false;burst.gravityModifier=1.2f;
        }
    }
}
