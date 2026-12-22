using UnityEngine;
using V=UnityEngine.Vector3;
using F=Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        void Abbey()
        {
            var a=Object.FindAnyObjectByType<Wolf.Cinematics.Monastery>();
            a.Sun=System.Array.Find(Object.FindObjectsByType<Light>(),l=>l.type==LightType.Directional);
            var limestone=FieldArt.Surface("mossy_stone_wall",new Color(.91f,.87f,.79f),.23f);
            var soot=FieldArt.Surface("mossy_rock",new Color(.34f,.33f,.31f),.24f);
            var lead=Mat("M_OldLead",new Color(.22f,.24f,.26f),.44f);

            // Radial voussoirs sit proud of the two orders round the west door.
            for(int k=0;k<2;k++)
                for(int i=0;i<19;i++)
                {
                    float theta=(i+.5f)*PI/19;
                    float r=1.56f+k*.27f;
                    c.Box((i+k)%4==0?soot:limestone,new V(Cos(theta)*r,3.19f+Sin(theta)*r,25.25f-k*.08f),
                        new V(.263f,r*.161f,i==9?.67f:.48f),Quaternion.Euler(0,0,theta*Rad2Deg));
                }
            foreach(int side in Sides)
            {
                for(int i=0;i<9;i++)
                    c.Box(i%3==1?soot:limestone,new V(side*1.71f,.18f+i*.354f,25.23f),.54f,.34f,.47f);
                for(int i=0;i<6;i++)
                    c.Box(timber,new V(side*(.128f+i*.249f),1.7f,25.34f),.239f,3.4f,.093f);
                foreach(float h in new[]{.49f,1.53f,2.84f})
                {
                    c.Box(iron,new V(.87f*side,h,25.26f),1.28f,.094f,.056f);
                    for(int j=0;j<7;j++)
                        c.Box(gold,new V(side*(.35f+j*.17f),h,25.22f),.03f,.036f,.029f);
                }
                for(int i=0;i<12;i++)
                {
                    float t=i*PI/6;
                    c.Beam(iron,new V(.24f*side+.112f*Cos(t),1.38f+.112f*Sin(t),25.16f),
                        new V(.24f*side+.112f*Cos(t+PI/6),1.38f+.112f*Sin(t+PI/6),25.16f),.029f);
                }
                c.Box(lead,new V(side*2.57f,6.91f,30),new V(5.99f,.16f,10.45f),Quaternion.Euler(0,0,-side*22));
                for(int j=0;j<20;j++)
                    c.Beam(iron,new V(0,8.05f,24.82f+j*.54f),new V(side*5.34f,5.94f,24.82f+j*.54f),.058f);
                for(int i=0;i<6;i++)
                    c.Box(limestone,new V(0,6.13f+i*.296f,25.43f),9.4f-i*1.54f,.3f,.25f);
                for(int j=0;j<4;j++)
                {
                    float z=10.5f+3*j;
                    for(int k=0;k<13;k++)
                    {
                        float t=PI*(k+.5f)/13;
                        c.Box(k%2==0?soot:limestone,new V(5.8f*side,2.07f+1.36f*Sin(t),z+1.36f*Cos(t)),
                            new V(.64f,.318f,.34f),Quaternion.Euler(-t*Rad2Deg,0,0));
                    }
                    c.Box(limestone,new V(side*5.8f,.19f,z-1.5f),.86f,.4f,.83f);
                    c.Box(iron,new V(side*5.8f,2.12f,z-1.5f),.72f,.16f,.69f);
                }
                for(int i=0;i<68;i++)
                {
                    float z=R(-30,29);
                    Tufts(new V(R(11.5f,13.25f)*side,0,z),6,.39f,.21f);
                    if(i%3==0) Rock(new V(R(9,13)*side,0,z),R(.08f,.33f));
                }
                for(int i=0;i<19;i++)
                    Rock(new V(side*R(2,14),-.2f,R(-35,-32)),R(.31f,1.13f));
                Cask(new V(side*4.25f,.01f,21.26f),.85f);
                Cask(new V(side*4.91f,.01f,20.57f),1.03f);
                Standard(new V(side*3.5f,2.75f,1.2f),blue);
            }
            HouseFinish.Archive(a);
            // Preserve the seeded character and terrain variation after replacing the books and ink strokes.
            for(int i=0;i<47;i++)random.NextDouble();
            a.Eydis=SteadingBuilder.Person("Eydis",a.transform,new V(-2,0,23),150,1.78f,F.Leofrun).transform;
            a.Hrolf=SteadingBuilder.Person("Hrolf",a.transform,new V(2,0,23),215,1.87f,red).transform;
            a.Refugees=Group("Brothers");
            for(int i=0;i<5;i++)
                SteadingBuilder.Person("Brother",a.Refugees,new V(i%2*.88f,0,i*1.32f),180,R(1.58f,1.8f),F.Scop);
            a.Fire=Group("Abbey burning").gameObject;
            foreach(int s in Sides)
            {
                V p=new V(s*3,6.5f,27);
                Drift("Roof blaze",p,new V(4,5,.1f),new Color(1,.69f,.17f),new Color(1,.07f,.01f,.56f),355,1.38f,1.61f,.14f,2.7f,.54f,a.Fire.transform);
                Drift("Smoke",p+V.up*2,new V(3,4,.1f),new Color(.084f,.076f,.06f,.68f),new Color(.17f,.16f,.15f,.11f),35,7,2,3,2.08f,.84f,a.Fire.transform);
                HaldwickBuilder.Fire("Reflected fire",a.Fire.transform,p-V.forward*4,13,17);
            }
            Beach(a);
        }

        void Beach(Wolf.Cinematics.Monastery a)
        {
            a.Water=GameObject.Find("River").GetComponent<MeshRenderer>();
            a.Ship=Group("Sea-Wolf");
            ShipBuilder.Hull(a.Ship,true);
            Rigging(a.Ship);
            HouseFinish.LandingCamp(a);
            a.Crew=Group("Helm",a.Ship);
            a.Crew.localPosition=new V(-.41f,0,-.62f);
            AddUlfr(a.Crew);
            a.Crew.GetComponentInChildren<Wolf.Player.UlfrPose>().Companion=true;
            var rowers=new Transform[4];
            for(int i=0;i<rowers.Length;i++)
                rowers[i]=SteadingBuilder.Person("Oarsman",a.Ship,V.zero,180,1.68f,F.Watch).transform;
            HouseFinish.Sweeps(a.Ship,rowers,out a.Oars,out a.Rowers);
            a.Camp=Group("Night camp").gameObject;
            var camp=a.Camp.transform;
            camp.position=new V(1,0,-23);
            // Keep the same seed progression for the log piles and coastline.
            for(int i=0;i<30;i++)random.NextDouble();
            HaldwickBuilder.Fire("Watch fire",camp,V.up*.78f,9,14);
            Drift("Flame",V.up*.24f,new V(.7f,.7f,.1f),new Color(1,.65f,.11f),new Color(.97f,.13f,.01f,.52f),95,.68f,.31f,.18f,1.13f,.12f,camp);
            Drift("Embers",V.up*.4f,new V(.5f,.5f,.1f),new Color(1,.64f,.21f),new Color(1,.15f,.02f,.61f),19,2,.027f,.38f,1.44f,.39f,camp);
            HouseFinish.Watch(camp);
            foreach(int s in Sides)Logs(new V(6*s,0,-20.07f));
        }

        internal static void WatchSmoke(Transform camp)
        {
            Drift("Peat smoke",V.up*.57f,new V(.34f,.35f,.12f),new Color(.19f,.17f,.15f,.17f),
                new Color(.32f,.31f,.29f,.04f),7,3.1f,.43f,2.2f,.89f,.19f,camp);
        }
    }
}
