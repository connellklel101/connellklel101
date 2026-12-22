using UnityEngine;
using Wolf.Stealth;
using Wolf.World;
using V=UnityEngine.Vector3;
using F=Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static partial class YuleBuilder
    {
        static void Spring(Yule y,WinterRoads roads)
        {
            var m=y.Mission;
            var spring=m.gameObject.AddComponent<SpringStory>();
            spring.Home=y;
            m.LeaveOn=new[]{"dlg_ch04_start"};
            m.LeaveTo=Wolf.Session.SessionFlow.JorvikLevel;
            m.Spawns=System.Array.Empty<SpawnPoint>();
            m.EncounterKinds=new[]{"stealth"};
            var root=Group("The river landing");
            var pen=Group("Holding pen",root);
            pen.position=new V(30,0,-22);
            foreach(int s in new[]{-1,1})
            {
                Box("Side rail",pen,s*5,1,0,.21f,2,8,F.Wood,true);
                Box("Front rail",pen,s*3,1,-4,4,2,.21f,F.Wood,true);
            }
            Box("Back rail",pen,0,1,4,10,2,.21f,F.Wood,true);
            var gate=spring.Gate=Group("Hinge",pen);
            gate.localPosition=new V(-1,0,-4);
            for(int i=0;i<8;i++) Box("Oak",gate,.122f+i*.25f,.79f,0,.207f,1.58f,.107f,F.Wood,true);
            foreach(float h in new[]{.33f,1.22f}) Box("Strap",gate,1,h,-.072f,2,.081f,.04f,PropModels.Iron);
            spring.Lock=Box("Latch",gate,1.74f,1.08f,-.16f,.55f,.093f,.096f,F.Gold);
            spring.Guide=Group("Escape route",root);
            spring.Woods=Group("Hazel break",root);
            spring.Woods.position=new V(-29,0,-43);
            spring.Cenwulf=SteadingBuilder.Person("Cenwulf",root,new V(30,0,-25.1f),180,1.81f,F.Watch).transform;
            spring.Collar=Group("Iron collar",spring.Cenwulf).gameObject;
            var collar=new Carving();
            collar.Tube(PropModels.Iron,V.up*1.465f,V.up*1.517f,.164f,.158f,18);
            for(int i=0;i<10;i++)
            {
                var p=new V(.026f*Mathf.Sin(i*.4f),1.48f-i*.049f,.169f+.01f*i);
                var turn=Quaternion.Euler(0,90*(i%2),0);
                for(int j=0;j<8;j++)
                {
                    V Link(int n)=>p+turn*new V(.017f*Mathf.Cos(n*Mathf.PI/4),.034f*Mathf.Sin(n*Mathf.PI/4),0);
                    collar.Beam(PropModels.Iron,Link(j),Link(j+1),.008f);
                }
            }
            collar.Save("CenwulfChain",spring.Collar.transform);
            spring.Monk=SteadingBuilder.Person("Brother Wynstan",root,new V(44,0,8),180,1.72f,F.Scop).transform;
            var captives=Group("Survivors",pen);
            spring.Captives=captives.gameObject;
            for(int i=0;i<8;i++)
                SteadingBuilder.Person(i%3==0?"Brother":"Captive",captives,new V(i%4*2.18f-3.3f,0,2.53f-3*(i/4)),147+i*8,1.57f+.043f*(i%5),i%2==0?F.Scop:F.Merchant);
            var scales=Group("Bronze balance",root);
            scales.position=new V(1.94f,0,12.7f);
            spring.Scale=scales.gameObject;
            var boat=spring.Boat=Group("Frisian trader",root);
            boat.position=new V(54,.24f,-34);
            ShipBuilder.Hull(boat);
            SteadingBuilder.Person("Warrior",boat,new V(0,0,2),-88,1.83f,F.Merchant);
            var watch=spring.Watch=m.gameObject.AddComponent<StealthDirector>();
            watch.SkyLight=.29f;
            Watchman Patrol(string name,float x1,float x2,float z)
            {
                var w=HaldwickBuilder.Watchman(name,root,new V(x1,0,z),90,true,
                    HaldwickBuilder.Point(root,name+" west",new V(x1,0,z),90),
                    HaldwickBuilder.Point(root,name+" east",new V(x2,0,z),270));
                w.Speed=1.48f;
                w.Wait=1.6f;
                w.gameObject.SetActive(false);
                return w;
            }
            watch.Watchmen=new[]{Patrol("Watchman Geir",7,35,-29),Patrol("Watchman Rolf",-24,6,-38),Patrol("Watchman Ketil",-4,18,-21)};
            var hiding=new HideSpot[4];
            int index=0;
            foreach(var p in new[]{new V(9,0,-23),new V(22,0,-25),new V(13,0,-34),new V(-13,0,-34)})
            {
                var stack=Group("Split oak",root);
                stack.position=p;
                for(int i=0;i<6;i++)
                    Block(PrimitiveType.Cylinder,"Log",stack,new V(0,.184f+.336f*(i/2),.186f*(i%2==0?-1:1)),Quaternion.Euler(0,0,90),new V(.373f,1.71f,.373f),F.Wood,true);
                var hide=Group("Shadow",stack).gameObject.AddComponent<HideSpot>();
                hide.GetComponent<ReachZone>().Size=new V(3.67f,3,3.54f);
                hiding[index++]=hide;
            }
            watch.HideSpots=hiding;
            spring.PenLamp=HaldwickBuilder.Fire("Pen lamp",pen,new V(2.6f,2.39f,-4.4f),6,8).GetComponent<Light>();
            spring.PenLamp.gameObject.AddComponent<StealthLight>().Radius=6;
            BeatObjective Goal(string id,string text,float x=0,float z=0,MonoBehaviour play=null)
            {
                var o=Group(id,m.transform).gameObject.AddComponent<BeatObjective>();
                o.BeatId=id;
                o.Play=play;
                o.Objective=text;
                if(play==null)
                {
                    o.transform.position=new V(x,1,z);
                    o.Zone=o.gameObject.AddComponent<ReachZone>();
                    o.Zone.Size=new V(4.8f,4,3.45f);
                }
                return o;
            }
            m.Objectives=new[]{
                Goal("ch03_hall","Join the homecoming feast in the great hall.",0,9),
                Goal("ch03_count","Take the tally-stick to the pen beyond the gate.",30,-28),
                Goal("ch03_river","Walk north along the riverbank.",44,5),
                Goal("ch03_chest","Return to your sea-chest in the hall.",-2,10),
                Goal("ch03_bargain","Find Sigtrygg in the great hall.",0,10),
                Goal("ch03_release","Return to Cenwulf and strike off the collar.",30,-28),
                Goal("ch03_farewell","Visit Cenwulf before the traders arrive.",30,-28),
                Goal("ch03_landing","Walk down to the Frisian ship.",47,-34),
                Goal("enc_ch03_free_cenwulf","Reach the pen unseen.",play:spring),
                Goal("ch03_roam","Explore the spring steading.",play:roads)
            };
            roads.Departure=Group("War arrow",root);
            roads.Departure.position=new V(49.9f,0,-34);
            roads.SpringLanding=Group("Landing offering",root);
            roads.SpringLanding.position=new V(47,0,-34);
        }
    }
}
