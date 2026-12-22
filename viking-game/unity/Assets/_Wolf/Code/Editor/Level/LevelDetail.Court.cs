using UnityEngine;
using Wolf.World;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        void Cyneburh()
        {
            var town=Object.FindAnyObjectByType<Cyneburh>();
            var ground=Mat("M_SpringGrass",new Color(.36f,.46f,.22f),.1f);
            var thatch=FieldArt.Surface("thatch_roof_angled",new Color(.68f,.54f,.36f),.19f);
            var plaster=FieldArt.Surface("mossy_rock",new Color(.94f,.86f,.71f),.21f);
            GameObject Solid(string name,V p,V size,Material mat)=>Block(PrimitiveType.Cube,name,plants,p,size,mat);
            Solid("Water meadows",new V(0,-.51f,-62),new V(180,1,265),ground);
            town.River=Block(PrimitiveType.Cube,"River",plants,new V(47,.22f,-49),new V(66,.52f,17),Mat("M_Ford",new Color(.17f,.34f,.39f),.82f),false).GetComponent<MeshRenderer>();
            void Barrier(V at,V size)
            {
                var wall=town.gameObject.AddComponent<BoxCollider>();
                wall.center=at;wall.size=size;
            }
            void CrossAt(Carving mesh,V foot,float h)
            {
                mesh.Tube(timber,foot,foot+V.up*h,.058f,.04f);
                V centre=foot+V.up*(h-.32f);
                mesh.Box(gold,centre,.75f,.104f,.11f);
                mesh.Box(gold,centre,.103f,.79f,.109f);
                mesh.Oval(red,centre+V.back*.067f,.074f,.074f,.045f);
            }
            var processional=new Carving();
            CrossAt(processional,V.zero,2.8f);
            processional.Save("CyneburhCross",town.Cross);
            void Shelter(V p,float w,float d,float h,bool open=false,bool stone=false)
            {
                float rise=w*.28f;
                var wall=stone?plaster:timber;
                Solid("Back wall",p+new V(0,h/2,d/2),new V(w,h,.24f),wall);
                foreach(int s in Sides)
                {
                    Solid("Side wall",p+new V(s*w/2,h/2,0),new V(.24f,h,d),wall);
                    if(!open)Solid("Front",p+new V(s*w*.25f,h/2,-d/2),new V(w/2,h,.24f),wall);
                    else if(w>10) Solid("Hall front",p+new V(s*(w+5)/4,h/2,-d/2),new V((w-5)/2,h,.24f),wall);
                    for(float z=-d/2;z<=d/2+.01f;z+=d/5)
                    {
                        V a=p+new V(s*(w/2+.14f),0,z);
                        c.Tube(bark,a,a+V.up*h,.145f,.118f);
                        c.Beam(bark,a+V.up*h,p+new V(0,h+rise,z),.19f);
                    }
                    if(!open)
                    {
                        var sill=p+new V(s*w*.31f,1.45f,-d*.5f-.14f);
                        c.Box(bark,sill,1.18f,1.25f,.1f);
                        for(int k=-2;k<=2;k++) c.Box(timber,sill+new V(k*.21f,0,-.08f),.095f,1.3f,.1f);
                        c.Box(timber,sill+new V(0,-.7f,-.06f),1.4f,.1f,.24f);
                    }
                    float half=w/2+.65f;
                    c.Box(stone?shale:thatch,p+new V(s*half/2,h+rise/2-.14f,0),new V(half*1.16f,.24f,d+1.5f),Quaternion.Euler(0,0,-s*29.25f));
                    for(float z=-d/2-.68f;z<=d/2+.7f;z+=1.26f)
                        c.Beam(bark,p+new V(s*half,h-.22f,z),p+new V(0,h+rise+.05f,z),.084f);
                }
                Gable(p+V.up*h,w,rise,d);
                c.Beam(bark,p+new V(0,h+rise+.15f,-d/2-1),p+new V(0,h+rise+.15f,d/2+1),.28f);
                if(!open)
                {
                    Solid("Door",p+new V(0,1.05f,-d*.5f-.23f),new V(1.4f,2.12f,.18f),timber);
                    Cask(p+new V(1.5f,0,-d/2-1),1);
                    if(R(0,1)>.55f) RoofSmoke(plants,p+new V(0,h+rise,1));
                }
            }
            void Table(V p,int servings)
            {
                Solid("Trestle",p+V.up*.82f,new V(3.1f,.13f,1),timber);
                foreach(int s in Sides)
                    foreach(int j in Sides)
                        c.Beam(bark,p+new V(1.22f*s,0,.4f*j),p+new V(1.22f*s,.79f,.25f*j),.106f);
                if(servings>0) Feast(p+V.up*.89f,V.right,servings);
            }
            void Lamp(V p)
            {
                c.Tube(bone,p,p+V.up*.29f,.049f,.043f);
                c.Oval(glow,p+V.up*.34f,.028f,.064f,.027f);
                var light=Group("Tallow light",plants).gameObject.AddComponent<Light>();
                light.transform.position=p+V.up*.43f;
                light.type=LightType.Point;light.range=4;light.intensity=2.7f;light.color=new Color(1,.59f,.28f);
            }
            Shelter(new V(0,0,21),16,16,5,true);
            Solid("Oak floor",new V(0,0,21),new V(15.8f,.055f,15.9f),timber);
            Table(new V(0,0,24),0);
            c.Box(bone,new V(0,.901f,24),.51f,.02f,.38f);
            for(int i=0;i<10;i++)c.Box(iron,new V(.012f,.913f,23.88f+.027f*i),R(.26f,.43f),.004f,.005f);
            foreach(int s in Sides)
            {
                Lamp(new V(s*1.23f,.89f,24));
                Standard(new V(s*3.7f,0,27),red);
                for(int j=0;j<5;j++)
                {
                    V p=new V(6.8f*s,0,14+j*3.2f);
                    Solid("Carved oak",p+V.up*2.5f,new V(.43f,5,.43f),bark);
                    c.Beam(timber,p+V.up*3.42f,p+new V(-1.42f*s,5,0),.22f);
                    c.Beam(timber,p+V.up*4.94f,p+new V(-6.8f*s,4.94f,0),.23f);
                    Diamond(p+new V(0,2.45f,-.24f),.19f,gold);
                    if(j<4)PropModels.Shield("Thegn shield",plants,p+new V(-.29f*s,1.6f,0),Quaternion.Euler(0,-90*s,0),red,bone);
                }
                Standard(new V(s*3.2f,0,12),red);
                Barrier(new V(s*34,2,-58),new V(.5f,4,187));
                Barrier(new V(s*19,2,-150),new V(32,4,.4f));
                for(int j=0;j<72;j++)
                {
                    V p=new V(s*(3+j*.44f),0,-150);
                    float h=R(3.3f,3.87f);
                    c.Tube(bark,p,p+V.up*h,.252f,.224f,9);
                    c.Tube(timber,p+V.up*h,p+V.up*(h+.47f),.222f,.017f,9);
                }
                var leafGate=town.Gates[s<0?0:1];
                leafGate.position=new V(s*3,0,-150);
                var door=new Carving();
                for(int k=0;k<12;k++)door.Box(timber,new V(-s*(k+.5f)*.25f,1.95f,0),.244f,3.9f,.19f);
                foreach(float y in new[]{.54f,1.92f,3.26f})door.Box(iron,new V(-s*1.5f,y,0),2.98f,.13f,.23f);
                door.Save(s<0?"CourtWest":"CourtEast",leafGate);
                Standard(new V(3.5f*s,4,-150),red);
                for(int i=0;i<7;i++)
                {
                    var p=new V(s*R(9,12),0,-135+i*11);
                    Shelter(p,R(5,7),R(6,8),R(2.46f,3.42f));
                    Logs(p+new V(0,0,4.1f));
                }
                for(int i=0;i<56;i++)
                {
                    V p=new V(s*R(34,52),0,R(-169,39));
                    if(s>0 && p.z> -60 && p.z< -38)p.z-=26;
                    Tree(p,R(5,13));
                    V rim=new V(s*33,0,-149+i*3.31f);
                    if(s>0 && rim.z>=-61 && rim.z<=-40)continue;
                    c.Beam(bark,rim,rim+V.up*2.2f,.19f);
                    foreach(float y in new[]{.56f,1.58f})
                        c.Beam(timber,rim+V.up*y,rim+new V(0,y,3.32f),.16f);
                }
                for(int j=0;j<90;j++)Tufts(new V(s*R(3,5),0,R(-143,-65)),3,.53f,.28f);
            }
            Barrier(new V(0,2,34),new V(68,4,.52f));
            Barrier(new V(0,2,-150),new V(6,4,.4f));
            c.Box(bark,new V(0,4,-150),8,.38f,.59f);
            Shelter(new V(23,0,13),10,14,6,true,true);
            CrossAt(c,new V(23,8.8f,6),1.68f);
            Shelter(new V(-18,0,-4),9,7,3.2f,true);
            Shelter(new V(-18,0,-17),9,8,3.4f,true);
            Table(new V(-20,0,-7.5f),0);
            Lamp(new V(-20,.89f,-7.6f));
            CrossAt(c,new V(-20.5f,.89f,-7.38f),.95f);
            for(int j=0;j<6;j++)c.Box(j%2==0?red:bone,new V(-19.1f,.93f+.061f*j,-7.4f),.44f,.057f,.34f);
            Table(new V(-20.6f,0,-21),2);
            Lamp(new V(-21.8f,.89f,-21));
            Shelter(new V(8,0,-17),8,7,3,true);
            for(int j=0;j<4;j++)
            {
                V p=new V(-8,0,-33-j*9);
                Table(p,3);
                foreach(int s in Sides)c.Tube(bark,p+V.right*1.55f*s,p+new V(s*1.55f,2.65f,0),.064f,.056f);
                for(int k=0;k<9;k++)c.Box(k%2==0?bone:j%2==0?red:blue,p+new V((k-4)*.39f,2.62f,0),new V(.388f,.06f,2.4f),Quaternion.Euler(-9,0,0));
                Cask(p+V.right*2,1.14f);
                Shelter(p+V.left*10,7,6,3);
            }
            V well=new V(7,0,-45);
            Barrier(well+V.up*.48f,new V(2,.96f,2));
            for(int k=0;k<20;k++)
            {
                float a=k*PI/10;
                c.Box(granite,well+new V(Sin(a),.46f,Cos(a)),new V(.3f,.92f,.26f),Quaternion.Euler(0,k*18,0));
            }
            foreach(int s in Sides)c.Beam(bark,well+V.right*s,well+new V(s,2.3f,0),.14f);
            c.Tube(timber,well+new V(-1.2f,2,0),well+new V(1.2f,2,0),.097f,.097f);
            c.Tube(straw,well,well+V.up*2,.019f,.019f);
            CrossAt(c,new V(-10,0,-36),3);
            var gravel=FieldArt.Surface("brown_mud_rocks_01",new Color(.68f,.64f,.52f),.54f);
            c.Box(gravel,new V(24,.008f,-49),20,.024f,17.6f);
            for(int j=0;j<320;j++)
            {
                float x=R(14,34),z=R(-57,-40.6f),r=R(.033f,.204f);
                c.Oval(j%4==0?shale:granite,new V(x,.027f,z),r,.55f*r,r*.71f,7);
            }
            for(int j=0;j<80;j++)
            {
                float x=14+j*.25f;
                foreach(int s in Sides)
                {
                    V p=new V(x,.14f,-49+s*(8.42f+.28f*Sin(x*1.73f)));
                    if(s==1 && Abs(x-23)<2.38f)continue;
                    c.Oval(granite,p,R(.44f,.75f),R(.32f,.54f),R(.46f,.85f),9);
                    if(j%3==0)Tufts(p+V.up*.26f,6,.38f,.81f,true);
                }
                c.Oval(granite,new V(14+.21f*Cos(j*.4f),.2f,-57.49f+j*.214f),.67f,R(.34f,.53f),.44f,8);
            }
            for(int j=0;j<48;j++)
            {
                float x=R(14,34);
                if(Abs(x-23)<4.6f)continue;
                Tufts(new V(x,.24f,-41+R(-.3f,.3f)),5,.31f,.65f,true);
                Rock(new V(x,.16f,-41),R(.17f,.51f));
            }
            for(int i=0;i<8;i++)c.Box(granite,new V(23,.033f,-37-i*.45f),4.6f,.09f,.43f);
            Hills(new V(0,0,-60),54,112,false,1.17f);
            Shelter(new V(15,0,-60),8,9,3.4f,true);
            Shelter(new V(-14,0,10),8,11,3.8f,true);
            Shelter(new V(-13,0,23),8,9,3.5f,true);
            Table(new V(-13,0,22.4f),3);
            Lamp(new V(-14.4f,.89f,22.4f));
            for(int k=0;k<5;k++)
            {
                V p=new V(-17+k,0,11);
                c.Box(straw,p+V.up*.14f,.95f,.28f,2);
                c.Box(k%2==0?red:blue,p+new V(0,.305f,-.2f),.94f,.065f,1.52f);
                c.Oval(bone,p+new V(0,.33f,.71f),.36f,.106f,.26f);
            }
            foreach(int side in Sides)
            {
                for(int i=0;i<32;i++)
                {
                    V p=new V(side*R(5,21),0,R(-181,-153));
                    if(i%4==0) Tree(p,R(4,10)); else Tufts(p,7,1.6f,.5f);
                    Rock(p,R(.14f,.63f));
                }
                for(int i=0;i<8;i++)
                {
                    V a=new V(side*3.81f,0,-153-i*3);
                    c.Tube(bark,a,a+V.up*1.17f,.097f,.068f);
                    for(int j=1;j<3;j++)c.Beam(timber,a+V.up*(.43f*j),a+new V(0,.43f*j,-3),.084f);
                }
                for(int j=0;j<3;j++)
                {
                    V bench=new V(side*5,.51f,16+j*3);
                    c.Box(timber,bench+V.right*side*.82f,.53f,.13f,2.78f);
                    foreach(int end in Sides)c.Box(bark,bench+new V(side*.82f,-.27f,end*1.02f),.4f,.54f,.2f);
                }
                for(int j=0;j<6;j++)
                {
                    V p=new V(side*(12+j*2),0,-33);
                    Tree(p,R(4.2f,7.6f));
                    Tufts(p,7,2,.53f);
                }
                for(int j=0;j<12;j++)Tree(new V(side*R(6,28),0,R(-189,-181)),R(6,13));
                V lamp=new V(side*3.3f,1.6f,-150.8f);
                c.Tube(bark,lamp-V.up*1.62f,lamp,.123f,.087f);
                c.Tube(iron,lamp,lamp+V.up*.25f,.17f,.29f);
                Flame(lamp+V.up*.28f,.37f,.32f,.73f);
            }
            for(int i=0;i<8;i++)
            {
                V p=new V(-24.4f+i*.31f,.1f,-24.5f);
                c.Box(granite,p,.28f,.16f,1.4f);
                c.Box(iron,p+V.up*.095f,.052f,.045f,1.37f);
                Tufts(p+V.back,5,.36f,.34f);
            }
            for(int j=0;j<12;j++)c.Box(bone,new V(-12.2f,1+j*.075f,4.32f),R(.1f,.23f),.012f,.028f);
            c.Tube(gold,new V(-6,.035f,-61),new V(-6,.062f,-61),.094f,.093f,18);
            Table(new V(3.6f,0,27.3f),0);
            for(int j=0;j<11;j++)
            for(int k=0;k<11;k++)
            {
                V p=new V(3.6f+(k-5)*.084f,.895f,27.3f+(j-5)*.084f);
                c.Box((j+k)%2==0?timber:bark,p,.081f,.023f,.081f);
                if(Abs(j-5)+Abs(k-5)<3 || (j==0 && Abs(k-5)<3)) c.Tube(j==0?iron:bone,p,p+V.up*.082f,.027f,.018f);
            }
            c.Tube(gold,new V(20,3.77f,5.41f),new V(20,4.59f,5.41f),.42f,.23f,18);
            c.Oval(iron,new V(20,3.72f,5.41f),.087f,.135f,.087f);
            c.Box(timber,new V(20,4.65f,5.73f),.2f,.21f,.96f);
            foreach(float x in new[]{-3f,3f})
            {
                V p=new V(x,0,28.7f);
                for(int i=0;i<5;i++) c.Box(i%2==0?bark:timber,p+V.up*(.43f+.8f*i),5.7f,.78f,.13f);
                for(int i=-2;i<=2;i++) Diamond(p+new V(i,2.3f,-.09f),.39f,gold);
            }
            for(int i=0;i<6;i++)
            {
                V p=new V(-19.1f,.93f+.061f*i,-7.4f);
                c.Box(straw,p+V.back*.177f,.405f,.035f,.015f);
                foreach(int sign in Sides)c.Box(bark,p+new V(.157f*sign,0,-.187f),.021f,.062f,.021f);
            }
            c.Tube(iron,new V(-20,.893f,-7.6f),new V(-20,.95f,-7.6f),.154f,.12f,20);
            for(int j=0;j<3;j++) Diamond(new V(-20.5f,1.52f+j*.12f,-7.46f),.046f,iron);
            town.Chains=Group("Prisoner's irons",plants);
            var chain=new Carving();
            foreach(int sign in Sides)
            {
                V centre=V.right*(sign*.105f);
                for(int j=0;j<16;j++)
                {
                    V Ring(int a)=>centre+new V(.054f*Cos(a*PI/8),.054f*Sin(a*PI/8),0);
                    chain.Beam(iron,Ring(j),Ring(j+1),.016f,.044f);
                }
            }
            for(int link=-2;link<=2;link++)
            {
                V p=new V(.026f*link,.009f*link*link-.04f,0);
                for(int k=0;k<10;k++)
                {
                    V Edge(int a)=>p+V.right*(.023f*Cos(a*PI/5))+(link%2==0?V.up:V.forward)*(.014f*Sin(a*PI/5));
                    chain.Beam(iron,Edge(k),Edge(k+1),.006f);
                }
            }
            chain.Save("CourtIrons",town.Chains);
            var horn=new Carving();
            town.Horn=Group("Yule toast",town.Memory.transform);
            for(int j=0;j<10;j++)
            {
                V Point(int n)=>new V(0,n*.042f-.24f,.0019f*(n-8)*(n-8));
                horn.Tube(j==9 || j==0?gold:bone,Point(j),Point(j+1),.011f+.007f*j,.018f+.007f*j,16);
            }
            horn.Save("CourtHorn",town.Horn);
            var blade=new Carving();
            town.PracticeBlade=Group("Wooden sword",plants);
            blade.Box(timber,V.forward*.28f,.049f,.023f,.72f);
            blade.Box(bark,V.forward*.076f,.22f,.038f,.043f);
            blade.Oval(bark,V.back*.09f,.04f,.033f,.046f);
            blade.Save("CourtToy",town.PracticeBlade);
            var cart=new Carving();
            town.Wheels=new Transform[4];
            int index=0;
            for(int j=-4;j<=4;j++)cart.Box(timber,new V(j*.181f,.67f,0),.177f,.13f,3.12f);
            foreach(int s in Sides)
            {
                cart.Beam(bark,new V(s*.69f,.68f,1),new V(s*.57f,.94f,3.7f),.09f);
                for(int j=0;j<3;j++)cart.Box(timber,new V(.8f*s,.83f+j*.15f,0),.1f,.14f,3.11f);
                foreach(int end in Sides)
                {
                    V axle=new V(.93f*s,.53f,end*.97f);
                    cart.Tube(iron,axle,axle-V.right*s*.94f,.08f,.08f);
                    var rim=new Carving();
                    var wheel=town.Wheels[index++]=Group("Spoked wheel",town.Cart);
                    wheel.localPosition=axle;
                    for(int j=0;j<16;j++)
                    {
                        V Rim(int k)=>new V(0,.52f*Sin(k*PI/8),.52f*Cos(k*PI/8));
                        rim.Beam(bark,Rim(j),Rim(j+1),.091f);
                        if(j%2==0)rim.Beam(timber,V.zero,Rim(j),.049f);
                    }
                    rim.Tube(iron,V.left*.14f,V.right*.14f,.103f,.103f);
                    rim.Save("CourtWheel"+index,wheel);
                }
            }
            cart.Save("CourtCart",town.Cart);
            var oak=FieldArt.Surface("dark_wooden_planks",new Color(.65f,.49f,.34f),.28f);
            var rawhide=FieldArt.Surface("brown_leather",new Color(.81f,.57f,.37f),.25f);
            var wax=FieldArt.Surface("mossy_rock",new Color(.95f,.74f,.38f),.41f);
            var silt=FieldArt.Surface("brown_mud_03",new Color(.59f,.52f,.47f),.62f);
            var dye=FieldArt.Surface("poly_wool_herringbone",new Color(.12f,.19f,.36f),.21f);
            for(int i=0;i<2;i++)
            {
                var sail=town.Ships.GetChild(i).Find("Passage").GetComponent<MeshRenderer>();
                var cloth=sail.sharedMaterials;cloth[0]=dye;sail.sharedMaterials=cloth;
            }
            for(int i=0;i<5;i++)
            {
                V p=new V(-18-i%2*11,0,-72-12*i);
                Solid("Pitch torch",p+V.up*.85f,new V(.15f,1.7f,.15f),oak);
                c.Tube(iron,p+V.up*1.43f,p+V.up*1.66f,.084f,.156f);
                Flame(p+V.up*1.67f,.17f,.17f,.58f,town.Household);
                HaldwickBuilder.Fire("Pitchlight",town.Household,p+V.up*1.95f,13,8);
                Drift("Lamp smoke",p+V.up*2.03f,new V(.18f,.15f,.1f),new Color(.28f,.22f,.16f,.29f),new Color(.2f,.19f,.2f,.08f),4,2,.28f,3,.55f,.19f,town.Household);
                var crate=new V(i==3?-27:i%2==0?-23:-24,0,-75-10*i);
                Solid("Stacked hides",crate+V.up*.6f,new V(2.1f,1.2f,.84f),oak);
                for(int j=-1;j<=1;j++)
                {
                    var start=crate+new V(-1,1.32f,j*.27f);
                    c.Tube(j==0?rawhide:straw,start,start+V.right*2,.132f,.119f,13);
                    foreach(int s in Sides)c.Box(iron,crate+new V(s*.87f,.61f,j*.44f),.058f,1.23f,.042f);
                }
            }
            V LaneEdge(int j,int side)=>new V(-23.5f+1.7f*Sin(j*.52f)+side*(3.86f+.61f*Cos(j*.93f+side)),.002f,-65-2*j);
            for(int j=0;j<35;j++)c.Patch(silt,LaneEdge(j,-1),LaneEdge(j,1),LaneEdge(j+1,1),LaneEdge(j+1,-1));
            for(int i=0;i<210;i++)
            {
                V p=new V(R(-30,-18),.008f,R(-133,-68));
                float r=R(.09f,.82f);
                V edge=p+V.forward*r;
                for(int j=1;j<=10;j++)
                {
                    float a=j*PI*.2f;
                    V next=j==10?p+V.forward*r:p+new V(Sin(a),0,1.52f*Cos(a))*r*R(.72f,1.16f);
                    c.Patch(i%3==0?gravel:silt,p+V.up*.011f,edge,next);
                    edge=next;
                }
                if(i%7==0)Tufts(p,5,.32f,.34f);
            }
            for(int i=0;i<3;i++)
            {
                V p=new V(-29+i*5,0,-133);
                c.Tube(oak,p,p+V.up*.67f,.99f,1.14f,22);
                c.Tube(iron,p+V.up*.54f,p+V.up*.6f,1.14f,1.15f,22);
                c.Tube(bone,p+V.up*.67f,p+V.up*.68f,1,1,22);
                Barrier(p+V.up*.33f,new V(2,.66f,2));
                Drift("Lime steam",p+V.up*.72f,new V(1.4f,1.4f,.1f),new Color(.75f,.79f,.73f,.19f),new Color(.6f,.64f,.61f,.055f),8,2.4f,.57f,2,.27f,.14f,town.Household);
            }
            for(int j=0;j<18;j++)
            {
                V p=new V(29+j*.3f,.71f,-42);
                c.Box(oak,p,.284f,.091f,3);
                foreach(int s in Sides)
                {
                    if(j%4==0)c.Tube(bark,p+V.forward*s*1.32f-V.up,p+V.forward*s*1.32f+V.up*.48f,.107f,.091f);
                    c.Oval(iron,p+new V(0,.052f,s*1.16f),.026f,.013f,.026f,6);
                }
            }
            V cupboard=new V(-18,0,-26);
            foreach(int s in Sides)
            {
                c.Box(bark,cupboard+new V(s*.8f,1,0),.16f,2.1f,.31f);
                c.Box(oak,cupboard+new V(s*1.9f,1,0),2.1f,2,.24f);
                c.Box(bark,new V(-14+s*.86f,.2f,-26),.095f,.4f,.41f);
            }
            c.Box(oak,cupboard+V.up*2.08f,6,.2f,1.3f);
            c.Oval(wax,new V(-17.91f,1,-26.153f),.04f,.068f,.02f);
            Cask(new V(-16,0,-27),1.16f);
            Cask(new V(-20,0,-27),.87f);
            var pollen=Mat("M_Monkshood",new Color(.37f,.15f,.47f),.22f);
            for(int k=0;k<64;k++)c.Oval(pollen,new V(-14+R(-.16f,.16f),.12f,-26.34f+R(-.105f,.105f)),.009f,.009f,.014f,6);
            for(int j=0;j<11;j++)
            {
                var p=new V(-19+j*.34f,0,-65.6f);
                if(j==0||j==10)c.Beam(bark,p,p+V.up*2.52f,.11f);
                else
                {
                    c.Tube(straw,p+V.up*2.39f,p+V.up*1.7f,.014f,.04f);
                    for(int k=0;k<12;k++)c.Oval(pollen,p+new V(R(-.1f,.1f),R(1.57f,1.98f),R(-.11f,.11f)),.038f,.055f,.04f,6);
                }
            }
            c.Beam(timber,new V(-19,2.4f,-65.6f),new V(-15.6f,2.4f,-65.6f),.09f);
            Drift("Feast dust",new V(0,1,20),new V(10,12,3),new Color(.93f,.7f,.42f,.33f),new Color(.95f,.71f,.54f,.15f),17,6,.018f,.41f,.096f,.054f,town.Household);
            // The road and the spring share the west travel area. Keep the ride clear between the verges.
            Solid("Somerset ground",new V(228,-.51f,527),new V(145,1,1370),ground);
            var loam=FieldArt.Surface("mud_forest",new Color(.67f,.55f,.47f),.45f);
            void WestEdge(V p,V len)=>Barrier(p+V.up*2,len+V.up*4);
            WestEdge(new V(184,0,530),new V(1,0,1290));
            WestEdge(new V(281,0,530),new V(1,0,1290));
            WestEdge(new V(232,0,-24),new V(98,0,1));
            WestEdge(new V(232,0,1168),new V(98,0,1));
            for(int j=0;j<385;j++)
            {
                float z=j*3;
                V Verge(int s,int k)=>new V(220+.96f*Sin(k*.103f)+s*(4.45f+.44f*Sin(k*.57f+s)),.012f,k*3);
                c.Patch(loam,Verge(-1,j),Verge(-1,j+1),Verge(1,j+1),Verge(1,j));
                foreach(int s in Sides)
                {
                    V a=Verge(s,j);
                    c.Patch(silt,new V(220+s*1.09f,.024f,z),new V(220+s*1.09f,.024f,z+3),new V(220+s*1.09f+.17f,.024f,z+3),new V(220+s*1.09f+.17f,.024f,z));
                    if(z>=985&&z<1130)continue;
                    Tufts(a,8,.54f,.5f);
                    if(z>110 && j%37<8)
                    {
                        V post=a+V.right*s*2;
                        c.Beam(bark,post,post+V.up*1.12f,.14f);
                        if(j%37<7)foreach(float h in new[]{.41f,.89f})
                            c.Beam(timber,post+V.up*h,Verge(s,j+1)+V.right*s*2+V.up*h,.1f);
                    }
                    if(j%4==0)Tree(new V(220+s*R(12,29),0,z),R(6,14));
                    if(j%6==0)Rock(a+V.right*s*2,R(.15f,.64f));
                    if(j%11==0)c.Beam(bark,a,a+V.up*1.26f,.15f);
                    if(j%23==0)Standard(a+V.up*2.1f,s==1?red:blue);
                }
            }
            for(int j=0;j<38;j++)
            {
                float z=R(332,369);
                c.Oval(plaster,new V(R(215,217),.032f,z),.18f,.09f,.14f,7);
                Tufts(new V(R(222,226),.04f,R(684,716)),9,.67f,.72f,true);
            }
            for(int i=0;i<70;i++)
            {
                V p=new V(i%2==0?R(244,253):R(268,278),0,R(-6,101));
                Tree(p,R(7,15));Tufts(p,7,.8f,.55f);
            }
            for(int j=0;j<42;j++)
            {
                V p=new V(260+Sin(j*.36f)*.6f,.02f,j*2);
                c.Patch(loam,p+V.left*2,p+new V(-2,0,2.1f),p+new V(2,0,2.1f),p+V.right*2);
                Tufts(p+V.left*2.7f,7,.56f,.48f);
                if(j>9)c.Oval(red,p+V.up*.02f,.063f,.009f,.095f);
            }
            CrossAt(c,new V(258,0,18),2.6f);CrossAt(c,new V(258.5f,0,18),1.3f);
            Cask(new V(263,0,33),1.1f);Logs(new V(254,0,45));
            Shelter(new V(262,0,88),7,7,3,true);
            Shelter(new V(210,0,503),8,7,3);
            Shelter(new V(210,0,1035),7,7,3.25f,true);
            Shelter(new V(230,0,1036),8,8,3);
            for(int i=0;i<4;i++)
            {
                V p=new V(228+i*1.24f,3,1034);
                Flame(p,.88f,1.28f,2.3f,town.West);
                HaldwickBuilder.Fire("Burning eaves",town.West,p,18,9);
                Drift("Peat smoke",p+V.up*1.26f,new V(1,1,.4f),new Color(.13f,.1f,.08f,.74f),new Color(.17f,.15f,.14f,.38f),6,10,2.1f,3.4f,1.35f,.49f,town.West);
            }
            for(int j=0;j<7;j++)
            {
                Cask(new V(212+j*.54f,0,1002),R(.69f,1.25f));
                Logs(new V(227,0,997+j));
            }
            for(int i=0;i<1600;i++)
            {
                V p=new V(R(225,241),0,R(473,524));
                c.Tube(straw,p,p+new V(.08f,.78f,0),.012f,.006f,4);
                c.Oval(gold,p+new V(.08f,.81f,0),.032f,.133f,.031f,5);
            }
            for(int j=0;j<18;j++)foreach(int s in Sides)
            {
                V p=new V(220+s*6,0,1048+j*2.6f);
                c.Beam(bark,p,p+V.up*1.55f,.19f);
                for(int k=0;k<3;k++)c.Beam(timber,p+V.up*(.4f+k*.41f),p+new V(0,.4f+k*.41f,2.6f),.115f);
            }
            for(int j=0;j<16;j++)
            {
                V p=new V(207+j*.5f,0,1099.6f);
                c.Beam(bark,p,p+V.up*1.28f,.12f);
                if(j<11)c.Beam(timber,p+V.up*.8f,p+new V(.5f,.8f,0),.087f);
            }
            town.Gate=Group("Wattle gate",town.West);town.Gate.position=new V(212,0,1095);
            var gate=new Carving();
            for(int k=0;k<9;k++)gate.Box(timber,new V(-k*.29f,.64f,0),.13f,1.27f,.09f);
            foreach(float h in new[]{.25f,.96f})gate.Box(bark,new V(-1.17f,h,0),2.61f,.13f,.14f);
            gate.Save("SomersetGate",town.Gate);
            // Thornford, off the race line.
            FieldArt.Place("Summer",plants,new V(212,-.09f,352),24,3.25f,false);
            for(int j=0;j<54;j++)
            {
                float z=R(305,424);
                Tree(new V(j%2==0?R(184,200):R(249,275),0,z),R(6,15));
                Tufts(new V(j%2==0?R(203,215):R(225,242),0,z),11,.91f,.51f);
            }
            Shelter(new V(204,0,366),8,7,3.6f);
            Shelter(new V(241,0,347),7,7,3.1f);
            Logs(new V(209,0,363));Cask(new V(211,0,362),1.1f);
            Table(new V(211,0,350),3);
            Standard(new V(213,2.6f,349),red);
            for(int j=0;j<6;j++)
                c.Box(oak,new V(211+j*.83f,.32f,354),.76f,.16f,.44f);
            for(int j=0;j<48;j++)
            {
                V bank=new V(204+Sin(j*.21f)*2,0,325+j*.78f);
                Tufts(bank,7,.71f,1.02f,true);
                Rock(bank,R(.16f,.44f));
            }
            Shelter(new V(236,0,397),7,7,3,true);
            Cask(new V(236,0,392),1);
            for(int i=0;i<6;i++)
            {
                V notch=new V(235.85f+i*.061f,1.05f,392);
                c.Beam(i<4?bark:timber,notch,notch+V.forward*.21f,.047f);
            }
            c.Oval(silt,new V(231,0,373),1.6f,.16f,1.12f,12);
            c.Oval(granite,new V(231,.64f,373),.63f,1.19f,.42f,8);
            c.Tube(bark,new V(210,0,338),new V(210,.71f,338),.63f,.41f);
            for(int j=0;j<9;j++)
                c.Beam(bark,new V(210,.32f,338),new V(210+Sin(j*4),.02f,338+Cos(j*4)),.13f);
            for(int i=0;i<12;i++)
            {
                V a=new V(229+i*.73f,0,354);
                c.Beam(silt,a,a+V.forward*16,.15f);
                for(int j=0;j<11;j++)Tufts(a+V.forward*(j*1.4f),6,.24f,.38f);
            }
            for(int j=0;j<8;j++)
            {
                V sack=new V(227+j%3*.63f,.44f,1098+j/3*.68f);
                c.Oval(bone,sack,.33f,.46f,.29f,10);
                c.Tube(bark,sack+V.up*.39f,sack+V.up*.45f,.12f,.09f);
                c.Tube(bone,sack+V.up*.45f,sack+V.up*.55f,.09f,.18f);
            }
            var coffer=new Carving();
            for(int j=0;j<6;j++)coffer.Beam(timber,new V(-.66f,.08f+j*.13f,0),new V(.66f,.08f+j*.13f,0),.16f);
            foreach(int side in Sides)coffer.Beam(bark,new V(side*.42f,0,-.09f),new V(side*.42f,.8f,-.09f),.072f);
            coffer.Oval(granite,new V(0,.48f,-.12f),.1f,.12f,.05f,8);
            coffer.Save("Deed",town.Chest);
            var board=new Carving();
            for(int j=0;j<9;j++)for(int k=0;k<9;k++)
                board.Beam((j+k)%2==0?timber:bark,new V((j-4)*.14f,.84f,(k-4)*.14f-.07f),new V((j-4)*.14f,.84f,(k-4)*.14f+.07f),.14f);
            foreach(int side in Sides)foreach(int edge in Sides)
                board.Beam(timber,new V(side*.5f,0,edge*.5f),new V(side*.5f,.8f,edge*.5f),.11f);
            for(int j=-3;j<=3;j++)board.Oval(j%2==0?granite:bark,new V(j*.14f,.96f,j%2*.14f),.054f,.078f,.054f,8);
            Transform Piece(string id,Material m)
            {
                var piece=new Carving();
                piece.Tube(m,V.down*.046f,V.up*.026f,.06f,.036f,12);
                piece.Oval(m,V.up*.047f,.047f,.046f,.047f,12);
                piece.Save(id,town.Tafl);
                return town.Tafl.Find(id);
            }
            town.BlackPiece=Piece("Black man",bark);
            town.WhitePiece=Piece("White man",bone);
            board.Tube(bone,new V(0,.91f,.51f),new V(0,1.22f,.51f),.046f,.04f);
            board.Oval(glow,new V(0,1.28f,.51f),.039f,.091f,.03f);
            var wick=Group("Tafl candle",town.Tafl).gameObject.AddComponent<Light>();
            wick.transform.localPosition=new V(0,1.38f,.51f);
            wick.type=LightType.Point;wick.range=3;wick.intensity=3.6f;wick.color=new Color(1,.54f,.24f);
            board.Save("Tafl",town.Tafl);
            var rails=new Carving();
            foreach(int side in Sides)for(int j=-8;j<=8;j++)
            {
                V a=new V(side*8,0,j);
                rails.Beam(bark,a,a+V.up*1.12f,.08f);
                if(j<8)rails.Beam(timber,a+V.up*.72f,a+V.up*.72f+V.forward,.05f);
                rails.Oval(plaster,a,.79f,.14f,.92f,9);
            }
            var snow=FieldArt.Surface("snow_02",new Color(.82f,.87f,.94f),.45f);
            for(int j=0;j<175;j++)
            {
                float x=R(-10,10),z=R(-9,12);
                float r=R(.13f,.58f)*(Abs(x)>4?2.65f:.8f);
                for(int k=0;k<4;k++)
                    rails.Oval(snow,new V(x+r*Sin(k*4)*.43f,.018f,z+r*Cos(k*4)*.43f),r*.72f,.032f,r*.49f,9);
            }
            foreach(int side in Sides)
            {
                V basePost=new V(side*7.9f,0,7.8f);
                rails.Tube(bark,basePost,basePost+V.up*3.86f,.13f,.094f);
                rails.Box(red,basePost+V.up*3,.78f,1.61f,.05f);
                rails.Box(gold,basePost+V.up*3,.13f,1.64f,.067f);
                rails.Box(gold,basePost+V.up*3.16f,.8f,.14f,.071f);
            }
            rails.Save("Hazel rods",town.Winter);
            var beacon=new Carving();
            beacon.Oval(loam,V.down,13,5,10,24);
            for(int j=0;j<72;j++)
            {
                float a=j*2.4f,r=R(3.6f,9.4f);
                V p=new V(Sin(a)*r,-1+5*Sqrt(1-r*r/115),Cos(a)*r);
                beacon.Oval(j%3==0?granite:silt,p,R(.3f,1.1f),R(.12f,.57f),R(.32f,.95f),8);
                beacon.Tuft(bark,p,.49f,.31f,a);
            }
            for(int j=0;j<14;j++)
            {
                float a=j*PI/7;
                V radial=new V(Sin(a),0,Cos(a));
                beacon.Tube(bark,radial*2.8f+V.up*3,radial*.63f+V.up*7.6f,.33f,.18f);
                beacon.Oval(granite,radial*5+V.up*3.2f,1,.64f,1,9);
            }
            beacon.Save("Eorlsdun pyre",town.WatchFire);
            Drift("Beacon smoke",V.up*7,new V(2,2,1),new Color(.08f,.07f,.06f,.79f),new Color(.22f,.23f,.24f,.1f),12,8,2.1f,4,2.3f,.92f,town.WatchFire);
            Drift("Winter flurries",new V(0,8,0),new V(27,25,1),Color.white,new Color(1,1,1,.43f),260,6,.035f,.83f,-1.6f,.48f,town.Winter);
            Drift("Beacon fire",V.up*5,new V(3,3,1),new Color(1,.58f,.06f),new Color(1,.12f,0,.1f),65,2,1.1f,.4f,3,.46f,town.WatchFire);
            // Taper both surfaces into the terrain, retaining the local channel axes used by Current.
            MeshRenderer Channel(string id,V p,float width,float depth,float height)
            {
                var water=new Carving();
                V Sample(int i,int j)
                {
                    float x=i/80f-.5f,z=j/22f-.5f;
                    float margin=Min((.5f-Abs(x))*width,(.5f-Abs(z))*depth);
                    float rise=SmoothStep(-.15f,.5f,Clamp01((margin-.31f*PerlinNoise(i*.26f,j*.44f))/Min(1.65f,depth*.24f)));
                    return new V(x,rise,z);
                }
                for(int i=0;i<80;i++)for(int j=0;j<22;j++)
                    water.Patch(town.River.sharedMaterial,Sample(i,j),Sample(i,j+1),Sample(i+1,j+1),Sample(i+1,j));
                water.Save(id,town.West);
                var t=town.West.Find(id);t.position=p;t.localScale=new V(width,height,depth);
                return t.GetComponent<MeshRenderer>();
            }
            Channel("Thornford",new V(200,0,341),9,46,.62f);
            // The siege streets run parallel, with clear central lanes and a shared waterfront.
            Solid("Frozen bank",new V(400,-.51f,63),new V(108,1,162),ground);
            var frost=FieldArt.Surface("snow_02",new Color(.7f,.77f,.86f),.44f);
            var burnt=FieldArt.Surface("medieval_wood",new Color(.28f,.19f,.14f),.25f);
            Channel("ColdAvon",new V(400,0,126),107,24,.96f).transform.SetParent(town.Siege,true);
            Barrier(new V(400,.26f,114),new V(101,.93f,.4f));
            Barrier(new V(400,2,-4),new V(101,5,.4f));
            for(int j=0;j<=3;j++)Barrier(new V(355+30*j,2,54),new V(.4f,5,120));
            void Blaze(Transform parent,V p)
            {
                FireMotion(Flame(p,1.21f,.72f,2.46f,parent));
                var firelight=Group("Burning eaves",parent).gameObject.AddComponent<Light>();
                firelight.transform.localPosition=p+V.up*.5f;
                firelight.range=10;firelight.intensity=6;firelight.color=new Color(1,.31f,.068f);
                Drift("Thatch sparks",p+V.up*1.22f,new V(1,.8f,.2f),new Color(.12f,.074f,.05f,.67f),new Color(.12f,.1f,.08f,.04f),7,8,1.6f,4.2f,1.7f,.82f,parent);
            }
            for(int j=0;j<5;j++)Blaze(town.RoofFire,new V(-6+3*j,7.23f-Abs(2-j)*.81f,12.66f));
            for(int road=0;road<3;road++)
            {
                float x=370+30*road;
                for(int j=0;j<19;j++)
                {
                    float z=j*6;
                    c.Patch(silt,new V(x-3,.018f,z),new V(x-3,.018f,z+6),new V(x+3,.018f,z+6),new V(x+3,.018f,z));
                    foreach(int s in Sides)
                    {
                        V p=new V(x+s*R(5.9f,8.2f),0,z);
                        c.Oval(frost,p,2.4f,.09f,R(1.1f,3.3f),11);
                        for(int k=0;k<9;k++)
                        {
                            V chip=new V(x+R(-6,6),.034f,z+R(0,6));
                            c.Oval(k%3==0?frost:gravel,chip,R(.08f,.46f),.014f,R(.12f,.55f),7);
                        }
                        if(j%2==0)
                        {
                            V h=new V(x+s*11,0,z);
                            Shelter(h,6.2f,8,3.6f,false,road==2);
                            if((j+road+(s+1))%6==0)
                            {
                                Blaze(town.Siege,h+new V(-s*2.64f,3.73f,0));
                                c.Beam(burnt,h+new V(-s*3.36f,3.9f,1),h+new V(-s*4.4f,0,-2),.21f);
                            }
                            if(j%4==0)Cask(h+new V(-s*4.1f,0,1),1);
                            else Logs(h+new V(-s*4.13f,0,1));
                        }
                    }
                }
                for(int k=0;k<13;k++)
                {
                    int sign=k%2==0?-1:1;
                    V p=new V(x+sign*6.4f,0,k*7.6f+5);
                    if(road==0)
                    {
                        c.Beam(bark,p,p+V.up*3.1f,.16f);
                        c.Box(red,p+V.up*2.3f,.17f,1.46f,1.04f);
                        c.Box(gold,p+V.up*2.51f,.19f,.09f,1.1f);
                        PropModels.Shield("Bower guard",plants,p+new V(-sign*.15f,1.24f,0),Quaternion.Euler(0,-sign*90,0),red,bone);
                    }
                    else if(road==1)
                    {
                        if(k==7)continue;
                        c.Tube(oak,p,p+V.up*.93f,.98f,.97f,16);
                        c.Tube(k%2==0?red:blue,p+V.up*.93f,p+V.up*.946f,.92f,.92f,16);
                        for(int h=0;h<3;h++)c.Tube(iron,p+V.up*(.13f+h*.36f),p+V.up*(.18f+h*.36f),1,1,16);
                        c.Beam(bark,p+V.up*.88f,p+new V(.49f,1.76f,.57f),.07f);
                    }
                    else
                    {
                        CrossAt(c,p,1.8f);
                        c.Oval(granite,p,.68f,.32f,.87f);
                        c.Oval(frost,p+V.up*.26f,.58f,.13f,.79f);
                    }
                    if(k%3==0)
                    {
                        var foot=p+V.forward*1.63f;
                        c.Tube(iron,foot,foot+V.up*.86f,.19f,.44f);
                        FireMotion(Flame(foot+V.up*.86f,.53f,.53f,.9f,town.Siege));
                        HaldwickBuilder.Fire("Street brazier",town.Siege,foot+V.up*1.28f,13,6);
                    }
                }
                for(int j=0;j<8;j++)
                {
                    Transform station=town.Actions[road*8+j];
                    var item=new Carving();
                    if(road==0&&j<3)
                    {
                        item.Tube(oak,V.zero,V.up*1.12f,.42f,.42f,14);
                        foreach(float level in new[]{.11f,.92f})item.Tube(iron,V.up*level,V.up*(level+.09f),.44f,.44f,14);
                    }
                    else if(road==2&&j==6)
                    {
                        foreach(int s in Sides)item.Beam(bark,V.right*s,V.right*s+V.up*3.3f,.16f);
                        item.Beam(oak,new V(-1,3,0),new V(1,3,0),.19f);
                        item.Tube(gold,V.up*2,V.up*2.96f,.52f,.21f,16);
                        item.Tube(bark,V.up*.68f,V.up*2,.034f,.034f);
                    }
                    else if(road==1&&j==3)
                    {
                        item.Beam(timber,V.zero,V.up*1.58f,.21f);
                        for(int k=0;k<12;k++)
                        {
                            V Rim(int n)=>new V(.72f*Sin(n*PI/6),1.13f+.72f*Cos(n*PI/6),-.2f);
                            item.Beam(iron,Rim(k),Rim(k+1),.102f);
                            if(k%2==0)item.Beam(oak,new V(0,1.13f,-.2f),Rim(k),.095f);
                        }
                    }
                    else
                    {
                        item.Beam(timber,V.zero,V.up*1.22f,.18f);
                        for(int k=0;k<5;k++)item.Tube(gold,V.up*(.8f+k*.06f),V.up*(.85f+k*.06f),.15f,.15f,10);
                        item.Box(red,V.up*1.23f,.18f,.12f,.22f);
                    }
                    item.Save("ObstacleTool"+road+"_"+j,station);
                }
                var barrier=town.Blockades[road];
                var collision=barrier.gameObject.AddComponent<BoxCollider>();
                collision.center=V.up*1.36f;collision.size=new V(30,3,1);
                var ruins=new Carving();
                for(int k=0;k<7;k++)
                {
                    float y=.13f+.23f*k;
                    ruins.Beam(k%2==0?oak:burnt,new V(-8,y,Sin(k)),new V(8,y*.61f,Cos(k)),.26f);
                }
                ruins.Save("Collapsed"+road,barrier);
                foreach(int s in Sides)Blaze(barrier,V.right*2*s+V.up*.96f);
                Drift("River snow",new V(x,9,62),new V(28,118,1),Color.white,new Color(.8f,.9f,1,.2f),265,7,.036f,.8f,-1.83f,.5f,town.Siege);
            }
            for(int j=0;j<90;j++)
            {
                float x=R(350,450);
                if(Abs(x-400)<3.5f)continue;
                c.Oval(granite,new V(x,.03f,R(113.5f,115.3f)),R(.26f,.84f),R(.12f,.52f),R(.31f,.76f),9);
                Tufts(new V(x,0,R(113.7f,115)),7,.54f,.92f,true);
            }
            for(int j=0;j<17;j++)
            {
                c.Box(oak,new V(400,.22f,109+j*.44f),4,.2f,.41f);
                if(j%4==0)foreach(int s in Sides)c.Tube(bark,new V(400+s*2,-.1f,109+j*.44f),new V(400+s*2,.92f,109+j*.44f),.13f,.11f);
            }
            for(int j=0;j<6;j++)
                c.Box(timber,new V(370,.09f*j,107+j*.52f),5,.2f,.54f);
            Shelter(new V(370,0,114),11,7,5,true);
            Shelter(new V(430,0,114),12,7,5,true,true);
            CrossAt(c,new V(430,6,109.55f),3.5f);
            foreach(int side in Sides)
            {
                V post=new V(370+side*3.5f,0,110);
                c.Tube(bark,post,post+V.up*5.1f,.24f,.18f);
                c.Box(red,post+new V(0,3.2f,-.24f),1.24f,3,.09f);
                Diamond(post+new V(0,3.3f,-.3f),.47f,gold);
                Cask(new V(400+side*3.5f,0,109),1.15f);
                Cask(new V(400+side*4.5f,0,110),.88f);
                for(int j=0;j<5;j++)
                {
                    V p=new V(430+side*3.6f,0,104+j*1.33f);
                    c.Tube(granite,p,p+V.up*.66f,.24f,.19f);
                    Lamp(p+V.up*.67f);
                }
            }
            for(int j=0;j<12;j++)
            {
                V p=new V(370,0,107+j*.28f);
                c.Box(red,p+V.up*(.113f+.09f*(j*.28f/.52f+.5f)),1.7f,.04f,.29f);
            }
            foreach(float x in new[]{365,375,425,435})Blaze(town.Siege,new V(x,4.86f,110.34f));
            for(int j=0;j<68;j++)
            {
                float x=R(350,450);
                Tree(new V(x,0,R(138,143)),R(6,16),true);
                c.Oval(frost,new V(x,0,138),1.76f,.42f,1.32f);
                Tufts(new V(x,.02f,137),8,.86f,.8f,true);
            }
            // The punt deck is at the player's foot plane. The channel runs below it.
            var ice=FieldArt.Surface("snow_02",new Color(.44f,.64f,.74f),.55f);
            var deep=FieldArt.Surface("mossy_rock",new Color(.115f,.23f,.33f),.92f);
            var fen=town.Fens;
            var deck=Group("Punt navigation",fen).gameObject.AddComponent<BoxCollider>();
            deck.center=new V(600,-.5f,218);deck.size=new V(18,1,464);
            Solid("Hartsey bank",new V(632,-.51f,218),new V(46,1,464),frost);
            Solid("West reed beds",new V(568,-.51f,218),new V(46,1,464),frost);
            Solid("Black Mere",new V(600,-.51f,830),new V(110,1,760),ice);
            c.Patch(ice,new V(545,-.002f,450),new V(545,-.002f,1210),new V(655,-.002f,1210),new V(655,-.002f,450));
            foreach(int edge in new[]{545,609})
                c.Patch(frost,new V(edge,-.002f,-14),new V(edge,-.002f,450),new V(edge+46,-.002f,450),new V(edge+46,-.002f,-14));
            foreach(int side in Sides)
            {
                for(int j=0;j<65;j++)
                {
                    V drift=new V(600+side*R(39,53),-.7f,j*19);
                    c.Oval(frost,drift,R(8,16),R(2,7),R(15,29),12);
                }
                for(int j=0;j<260;j++)
                {
                    V tip=new V(600+side*R(5,14),.007f,R(455,1204));
                    c.Oval(frost,tip,R(.12f,.54f),.019f,R(.6f,2.4f),7);
                    c.Beam(deep,tip,tip+new V(-side*R(1,6),0,R(-2,2)),.018f,.006f);
                }
            }
            Channel("HartseyLode",new V(600,-.46f,214),22,481,.7f).transform.SetParent(fen,true);
            foreach(int side in Sides)Barrier(new V(600+side*43,2,596),new V(1,5,1220));
            foreach(int z in new[]{-9,1197})Barrier(new V(600,2,z),new V(92,5,1));
            // Prevent a stroll off the landing onto the poling channel.
            foreach(int side in Sides)Barrier(new V(600+side*8,1,218),new V(.36f,3,462));
            var punt=new Carving();
            for(int k=-5;k<=5;k++)punt.Box(oak,new V(.174f*k,-.046f,0),.17f,.1f,6.5f);
            foreach(int s in Sides)
            {
                for(int j=0;j<3;j++)punt.Box(timber,new V(s*.98f,.11f*j,0),.1f,.104f,6.54f);
                punt.Box(oak,new V(0,.14f,s*3.25f),2,.35f,.12f);
                punt.Box(bark,new V(0,.3f,s*2.5f),1.93f,.13f,.36f);
                for(int j=-3;j<=3;j++)punt.Box(bark,new V(s*.91f,.13f,j),.087f,.37f,.11f);
            }
            var hull=punt.Save("Lode punt",town.Punt);
            var staff=new Carving();
            staff.Tube(timber,V.down*2.3f,V.up*1.46f,.047f,.034f,9);
            staff.Tube(iron,V.down*2.35f,V.down*2.06f,.055f,.051f);
            staff.Save("Alder shaft",town.Pole);
            void Moored(V pos,float yaw,float broad)
            {
                var boat=Group("Reed boat",fen);
                boat.position=pos;boat.rotation=Quaternion.Euler(0,yaw,0);boat.localScale=new V(broad,1,broad);
                boat.gameObject.AddComponent<MeshFilter>().sharedMesh=hull;
                boat.gameObject.AddComponent<MeshRenderer>().sharedMaterials=town.Punt.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            }
            for(int j=0;j<3;j++)
            {
                Moored(new V(605,.06f,142+j*8),-6,1);
                Moored(new V(594,.04f,290+j*8),7,1);
            }
            for(int j=0;j<14;j++)Moored(new V(582+j%7*5.45f,.09f,1165+j/7*13),5*Sin(j),j>=12?1.61f:1);
            for(int j=0;j<148;j++)
            {
                float z=j*3;
                foreach(int s in Sides)
                {
                    V bank=new V(600+s*R(8.9f,10.4f),.014f,z);
                    c.Oval(frost,bank,R(.6f,1.6f),.25f,R(1.4f,3),8);
                    Tufts(bank-V.right*s*.88f,10,1.05f,R(.9f,1.9f),true);
                    if(j%4==0)Tree(new V(600+s*R(14,37),0,z),R(5,12),true);
                    if(j%7==0)c.Tube(bark,bank,bank+V.up*2.6f,.084f,.062f);
                    if(j%5==0)c.Oval(frost,new V(600+s*R(3,7),-.083f,z),.75f,.054f,1.22f,7);
                }
            }
            for(int j=0;j<190;j++)
            {
                float z=451+j*3.9f;
                foreach(int s in Sides)
                {
                    V p=new V(600+s*R(14,42),0,z);
                    c.Oval(frost,p,R(1.32f,4.7f),R(.1f,.51f),R(2,5.8f),9);
                    Tufts(p,6,.76f,.85f,true);
                    if(j%5==0)Tree(new V(600+s*R(32,51),0,z),R(4,13),true);
                }
                for(int k=0;k<4;k++)
                {
                    V p=new V(R(589,612),.009f,z);
                    c.Beam(j%3==0?deep:frost,p,p+new V(R(-2,2),0,R(.49f,3)),.038f,.009f);
                }
            }
            foreach(int z in new[]{493,556,626,788,868,957,1040})
            {
                float side=z%2==0?1:-1;
                V p=new V(600+side*3,.021f,z);
                c.Oval(deep,p,5,.024f,7.2f,13);
                for(int k=0;k<13;k++)
                    c.Beam(frost,p+V.up*.028f,p+new V(Cos(k*2.4f)*R(1,4),.033f,Sin(k*2.4f)*R(3,7)),.024f);
                V safe=new V(600-side*5,0,z);
                c.Tube(oak,safe,safe+V.up*2,.087f,.047f);
                c.Box(red,safe+V.up*1.74f,.86f,.39f,.08f);
                Tufts(safe,7,.46f,.82f,true);
            }
            for(int j=0;j<9;j++)
            {
                var p=new V(620+j%3*7,0,278+j/3*16);
                Shelter(p,5.6f,6,3.1f,true);
                Cask(p+new V(-2,0,-3.72f),.94f);
                Drift("Peat hearth",p+V.up*4.4f,new V(.6f,.56f,.1f),new Color(.23f,.22f,.19f,.49f),new Color(.42f,.43f,.4f,.05f),6,7,1.41f,3,.94f,.37f,fen);
            }
            for(int j=0;j<16;j++)
            {
                c.Box(timber,new V(611+j*.4f,.042f,300),.38f,.08f,3.65f);
                c.Box(oak,new V(586,.031f,334+j*.51f),5,.067f,.48f);
                foreach(int s in Sides)c.Tube(bark,new V(586+s*2.4f,0,334+j*.51f),new V(586+s*2.4f,.92f,334+j*.51f),.075f,.068f);
            }
            for(int k=0;k<3;k++)
            {
                var gear=new Carving();
                for(int j=0;j<13;j++)
                {
                    V f=new V(625+j*.41f,.04f,306);
                    if(k==1)gear.Tube(bark,f,f+V.up*(1.7f+.23f*Sin(j)),.22f,.046f);
                    else if(k==0)gear.Beam(oak,f,f+new V(.2f,1.51f,.31f),.078f);
                    else gear.Oval(iron,f+V.up*.81f,.071f,.45f,.084f,7);
                }
                gear.Box(timber,new V(627.5f,1.3f,306),5.62f,.14f,.16f);
                gear.Save("Camp outfit "+k,town.FenGear[k]);
            }
            for(int j=0;j<5;j++)
            {
                Blaze(town.Sparks,new V(586+Sin(j),.14f,335+j*1.5f));
                Blaze(town.RaidFlames,new V(610+j*1.61f,.12f,296));
            }
            foreach(V p in new[]{new V(614,0,290),new V(620,0,302),new V(609,0,707),new V(612,0,1137)})
            {
                Logs(p+V.right*1.5f);
                FireMotion(Flame(p,.74f,.72f,1.12f,fen));
                HaldwickBuilder.Fire("Peat glow",fen,p+V.up*.6f,14,7);
                for(int j=0;j<9;j++)c.Oval(granite,p+new V(Sin(j*.7f)*.76f,.12f,Cos(j*.7f)*.76f),.22f,.21f,.18f,7);
            }
            foreach(int z in new[]{701,714,727,1125,1148})Shelter(new V(622,0,z),8,8,3.35f,true);
            // The watch, the fish rack and the salvaged bell share their objective positions.
            for(int j=0;j<22;j++)
            {
                float x=613+.21f*Sin(j*.5f)+(j%2==0?.12f:-.12f);
                c.Oval(deep,new V(x,.009f,313-j*.46f),.085f,.008f,.15f,8);
                c.Oval(deep,new V(x+1,.009f,313-j*.46f),.079f,.008f,.145f,8);
            }
            foreach(int side in Sides)
            {
                c.Box(oak,new V(628+side*1.3f,1,297.5f),.13f,2,.13f);
                c.Beam(timber,new V(614+side*.57f,.12f,1137),new V(614+side*.57f,.12f,1140),.16f);
            }
            c.Box(oak,new V(628,1.9f,297.5f),3,.14f,.16f);
            c.Box(timber,new V(628,.75f,297.3f),2.74f,.12f,.68f);
            for(int j=0;j<8;j++)
            {
                V hook=new V(627+j*.2f,1.84f,297.4f);
                c.Beam(iron,hook,hook-V.up*.31f,.021f);
                c.Oval(iron,hook-V.up*.46f,.066f,.28f,.043f,8);
                c.Box(timber,new V(614,.24f,1137.3f+j*.31f),1.5f,.11f,.29f);
            }
            c.Tube(gold,new V(628.94f,.82f,297.24f),new V(628.94f,.845f,297.24f),.14f,.14f);
            c.Tube(gold,new V(614,.31f,1138.5f),new V(614,1.11f,1138.5f),.55f,.26f,20);
            c.Tube(gold,new V(614,.31f,1138.5f),new V(614,.4f,1138.5f),.61f,.58f,20);
            Tree(new V(612,0,1109),16,true);
            for(int j=0;j<15;j++)c.Box(oak,new V(612,j*.37f,1108),1.4f,.14f,.42f);
            for(int j=0;j<12;j++)
            {
                V p=new V(0,0,0);
                if(j<3)p=new V(595+j*5,0,709+j*2);
                else if(j<6)p=new V(593+(j-3)*7,0,731+(j-3)*6);
                else if(j<9)p=new V(595+(j-6)*6,0,1114+(j-6)*8);
                else p=new V(584+(j%2)*4,0,341-(j-9)*3);
                var mark=town.FenTools[j]=Group("Fen task "+j,fen);
                mark.position=p;
                var detail=new Carving();
                if(j>=3&&j<=5)
                {
                    detail.Oval(deep,V.zero,.93f,.045f,.85f,13);
                    Drift("Spring mist",V.up*.08f,new V(.38f,.36f,.1f),new Color(.83f,.91f,1,.48f),new Color(1,1,1,.05f),7,2,.43f,2,.54f,.19f,mark);
                    for(int k=0;k<8;k++)detail.Tube(oak,V.right*.88f+V.up*(k*.079f),V.right*.88f+V.up*(k*.079f+.054f),.32f,.32f);
                }
                else if(j>=6&&j<9)
                {
                    foreach(int s in Sides)detail.Beam(bark,V.right*s,V.up*2.54f,.16f);
                    detail.Tube(gold,V.up*.25f,V.up*1.18f,.54f,.29f,14);
                    detail.Beam(timber,V.up*1.13f,V.up*2.54f,.05f);
                }
                else
                {
                    detail.Box(oak,V.up*.62f,.15f,1.26f,.15f);
                    detail.Box(red,V.up*1.15f,.84f,.26f,.078f);
                }
                detail.Save("Fen marker "+j,mark);
            }
            for(int j=0;j<11;j++)
                Drift("Fen snow",new V(600,8,55+j*110),new V(68,115,1),Color.white,new Color(.9f,.95f,1,.16f),149,7,.043f,.7f,-1.86f,.45f,fen);
            town.Parrett=Channel("Parrett",new V(232,0,1112),111,22,.9f);
            Channel("SelwoodSpring",new V(254,0,73),8,9,.46f);
            Hills(new V(229,0,558),70,631,false,.91f);
            for(int i=0;i<84;i++)
            {
                float a=PI*i/42;
                V p=new V(254+Cos(a)*3.58f,.03f,73+Sin(a)*3.97f);
                c.Oval(granite,p,R(.25f,.68f),R(.16f,.42f),R(.19f,.6f),9);
                if(i%3==0)Tufts(p,8,.36f,.96f,true);
            }
            for(int i=0;i<200;i++)
            {
                float x=R(181,277),z=R(1121,1124);
                Rock(new V(x,.08f,z),R(.23f,.87f));
                Tufts(new V(x,0,z),7,.69f,1.13f,true);
                if(i%3==0 && Abs(x-220)>7)Tree(new V(x,0,R(1126,1154)),R(5,14));
                if(i%3==1 && Abs(x-220)>17)Tree(new V(x,0,R(1052,1094)),R(5,11));
                if(Abs(x-220)>5)
                {
                    c.Oval(granite,new V(x,.1f,R(1101,1102)),R(.18f,.63f),R(.15f,.54f),R(.18f,.57f));
                    Tufts(new V(x,.11f,R(1100,1102)),8,.52f,.93f,true);
                }
            }
            for(int i=0;i<68;i++)
            {
                V p=new V(R(200,238),.032f,R(1094,1105));
                float r=R(.36f,1.63f);
                for(int k=0;k<12;k++)
                {
                    V Outer(int j)=>p+new V(Sin(PI*j/6)*r,.003f,Cos(PI*j/6)*r*.48f);
                    c.Patch(i%3==0?silt:gravel,p+V.up*.01f,Outer(k),Outer(k+1));
                }
            }
            for(int j=0;j<4;j++)
            {
                Shelter(new V(j<2?201:240,0,1060+18*(j%2)),7,8,3.2f);
                Cask(new V(j<2?207:234,0,1057+18*(j%2)),1.08f);
            }
            // Guide the eye to the jetty with a low watch fire beyond the pen.
            Flame(new V(203,.23f,1096),.85f,.81f,1.16f,town.West);
            Drift("Campfire smoke",new V(203,1,1096),new V(.66f,.66f,.2f),new Color(.16f,.13f,.1f,.55f),new Color(.23f,.2f,.16f,.19f),6,6,.9f,4,.94f,.44f,town.West);
            HaldwickBuilder.Fire("Watch fire",town.West,new V(203,1.15f,1096),17,9);
            for(int j=0;j<40;j++)
            {
                foreach(int s in Sides)Tufts(new V(220+s*R(4,26),0,R(1101,1103)),6,.48f,.85f,true);
                var p=new V(225,.52f,1100+j*.27f);
                c.Box(oak,p,2.52f,.14f,.261f);
                if(j%6==0)foreach(int s in Sides)c.Tube(bark,p+new V(s*1.2f,-.65f,0),p+new V(s*1.2f,.55f,0),.12f,.097f);
            }
            Flame(new V(216,1.1f,1140),1.2f,1.2f,3,town.Beacon);
            HaldwickBuilder.Fire("Beacon",town.Beacon,new V(216,2,1140),31,13);
            Drift("Rain at the east gate",new V(0,7,5),new V(31,35,1),new Color(.67f,.78f,.86f,.46f),new Color(.66f,.78f,.83f,.29f),850,1.35f,.046f,.8f,-8,.68f,town.Rain);
            for(int i=0;i<3;i++)
            {
                var p=new V(-22+i*2,1.8f,-86.8f);
                c.Box(timber,p-V.up*.24f,.58f,.1f,.27f);
                if(i==2)Lamp(p-V.up*.16f);
            }
            town.Cup=Group("High cup",town.Household);
            town.Jug=Group("Buttery jug",town.Household);
            var cup=new Carving();
            cup.Tube(timber,V.down*.09f,V.up*.1f,.066f,.081f,24);
            cup.Tube(gold,V.up*.093f,V.up*.103f,.083f,.083f,24);
            cup.Tube(bark,V.up*.103f,V.up*.104f,.075f,.075f,24);
            cup.Save("FeastCup",town.Cup);
            var ring=new Carving();
            town.Signet=Group("Boar signet",town.Household);
            ring.Tube(gold,V.back*.014f,V.forward*.014f,.031f,.031f,16);
            ring.Oval(iron,V.up*.031f,.029f,.022f,.035f);
            ring.Oval(gold,new V(0,.046f,.024f),.019f,.012f,.018f);
            foreach(int s in Sides)ring.Tube(bone,new V(s*.014f,.038f,.029f),new V(s*.022f,.055f,.038f),.006f,.001f);
            ring.Save("BoarSignet",town.Signet);
            var jug=new Carving();
            jug.Oval(bark,V.zero,.145f,.17f,.145f);
            jug.Tube(bark,V.up*.08f,V.up*.24f,.11f,.069f,24);
            jug.Tube(gold,V.up*.225f,V.up*.24f,.073f,.075f,24);
            jug.Save("FeastJug",town.Jug);
            Table(new V(-9,0,-25),0);
            Object.Instantiate(town.Jug,plants).position=new V(-9,1.06f,-25);
            Solid("Buttery bench",new V(-14,.42f,-26),new V(2,.09f,.52f),timber);
            c.Box(dye,new V(-14,.08f,-26.34f),.35f,.07f,.23f);
            Solid("Cellar hatch",new V(-18,.99f,-26),new V(1.53f,2,.16f),timber);
            c.Box(iron,new V(-17.95f,1,-26.1f),.23f,.31f,.058f);
            for(int side=0;side<2;side++)
            {
                float x=side==0?-31:-15;
                for(int k=0;k<5;k++)
                {
                    var post=new V(x,0,-119-k*3.5f);
                    c.Beam(bark,post,post+V.up*2.65f,.18f);
                    if(k==4)break;
                    c.Beam(timber,post+V.up*2.41f,post+new V(0,2.41f,-3.5f),.13f);
                    c.Box(k%2==0?rawhide:oak,post+new V(0,1.4f,-1.7f),.08f,1.9f,2.8f);
                }
            }
            Swanholm(town);
        }
    }
}
