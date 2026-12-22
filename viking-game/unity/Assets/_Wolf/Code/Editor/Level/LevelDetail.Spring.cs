using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        void Spring()
        {
            var story=Object.FindAnyObjectByType<Wolf.World.SpringStory>();
            Rigging(story.Boat);
            var silt=FieldArt.Surface("brown_mud_rocks_01",new Color(.67f,.61f,.53f),.32f);
            foreach(int side in Sides)
            {
                V Bank(int i,float inset)=>new V(63+side*(12.5f+inset),.007f,i*2);
                var last=Bank(-74,1);
                for(int i=-73;i<94;i++)
                {
                    var edge=Bank(i,1.3f+.54f*Sin(i*.33f)+R(-.32f,.36f));
                    var a=Bank(i-1,0);
                    var b=Bank(i,0);
                    if(side>0) land.Patch(silt,a,b,edge,last);
                    else land.Patch(silt,b,a,last,edge);
                    last=edge;
                    if(side<0 && i>=-20 && i<=-13) continue;
                    for(int j=0;j<5;j++)
                        Rock(b+new V(R(-.48f,.48f),-.053f,R(-2,0)),R(.075f,.29f));
                    if(random.Next(4)!=0) Tufts(edge,18,.81f,R(.32f,.91f),true);
                    if(side>0) Tree(b+V.right*R(2,22),R(4,13));
                }
            }

            void Post(V p,float height)
            {
                var top=p+V.up*height;
                c.Tube(bark,p-V.up*.3f,top,.143f,.123f,12);
                c.Tube(timber,top,top+V.up*.015f,.121f,.12f,12);
                for(int k=0;k<5;k++)
                {
                    var knot=top-V.up*(.12f+k*.028f);
                    c.Tube(straw,knot,knot+V.up*.025f,.139f,.139f,14);
                }
            }
            foreach(int side in Sides)
            {
                float z=-34+side*1.21f;
                for(int i=0;i<3;i++) if(side>0 || i!=0) Post(new V(47+i*2.39f,0,z),R(.56f,.86f));
            }
            var ring=story.Home.GetComponent<Wolf.World.WinterRoads>().SpringLanding;
            ring.position+=new V(0,0,-1.21f);
            Post(ring.position,.865f);
            HouseFinish.Landing(ring);
            Cask(new V(45,0,-36),1);
            Cask(new V(44.23f,0,-36.4f),.8f);
            Logs(new V(44,0,-31));

            HouseFinish.PenWalls(story);
            foreach(int side in Sides)
            {
                Post(new V(30+side*1.14f,0,-26),2.29f);
                Post(new V(30+side*4.57f,0,-22),2.94f);
            }
            HouseFinish.Pen(story);
            c.Box(bark,new V(30,2.825f,-22),9.5f,.13f,.12f);
            for(int i=0;i<540;i++)
            {
                var p=new V(R(25.4f,34.6f),.022f,R(-22,-18.2f));
                c.Beam(i%3==0?moss:straw,p,p+new V(R(-.14f,.14f),R(0,.055f),R(-.14f,.14f)),.011f);
            }
            var lamp=new V(32.6f,2.22f,-26.4f);
            c.Beam(iron,lamp,lamp+V.forward*.45f,.085f);
            c.Tube(iron,lamp,lamp+V.up*.13f,.095f,.195f,10);
            Flame(lamp+V.up*.13f,.22f,.22f,.36f);
            Standard(new V(-30,0,-43),blue);
            for(int i=0;i<25;i++)
                Tree(new V(R(-42,-24),0,R(-51,-46)),R(3,8));
            HouseFinish.Treasury(story.Scale.transform);
        }
    }
}
