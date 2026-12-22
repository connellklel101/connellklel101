using UnityEngine;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge
    {
        public Transform Flock;
        void Fly(float t)
        {
            for(int i=0;i<Flock.childCount;i++)
            {
                var bird=Flock.GetChild(i);
                float r=3.4f+i*.46f;
                float a=i*2.4f+t*4.8f/r;
                float flap=Mathf.Sin(t*(16+i*.31f)+i)*Mathf.SmoothStep(0,1,Mathf.Sin(a*2+i)+.7f);
                bird.position=new V(r*Mathf.Cos(a),9+i*.87f-.08f*flap,3.4f+r*Mathf.Sin(a));
                bird.rotation=Quaternion.Euler(-3,-a*Mathf.Rad2Deg,21);
                for(int k=0;k<2;k++)
                {
                    var wing=bird.GetChild(k);
                    wing.localRotation=Quaternion.Euler(0,0,Mathf.Sign(wing.localPosition.x)*(6+32*flap));
                }
            }
        }

        UlfrPose _lastMan;
        Transform _sister;
        MaterialPropertyBlock _shallows;
        readonly Transform[] _press=new Transform[4];

        Transform _grim,_axe;
        UlfrPose _eydis,_left,_right;

        void Withdraw()
        {
            _grim=Villagers.transform.Find("Grim");
            _grim.SetParent(Ravens,false);
            _grim.SetLocalPositionAndRotation(new V(-.18f,0,.85f),Quaternion.Euler(0,-19,0));
            _axe=_grim.Find("War axe");
            _axe.localPosition=new V(.38f,1.02f,.23f);
            _axe.localRotation=Quaternion.Euler(14,42,-11);
            _axe.gameObject.SetActive(true);
            _grim.GetComponentInChildren<UlfrPose>().RankSpear=_axe;
            _eydis=_sister.GetComponentInChildren<UlfrPose>();
            foreach(Transform soldier in Wall.Danes)
            {
                if(Mathf.Abs(soldier.localPosition.x+2.52f)<.01f)_left=soldier.GetComponentInChildren<UlfrPose>();
            }
            _right=Wall.Danes.Find("Sigtrygg").GetComponentInChildren<UlfrPose>();
        }

        void PullBack(float t)
        {
            float effort=Mathf.Sin(6.4f*t);
            var centre=_sister.position;
            _eydis.RankLean=16+6*effort;
            _eydis.LockArms(centre+new V(-.45f,1.04f+.06f*effort,.37f),centre+new V(.42f,1.3f,.36f+.08f*effort));
            _left.transform.parent.position=centre+new V(-.67f,0,-.16f);
            _right.transform.parent.position=centre+new V(.67f,0,-.15f);
            _left.LockArms(centre+new V(-.99f,1.04f,.13f),centre+new V(-.39f,1.14f,.168f));
            _right.LockArms(centre+new V(.375f,1.22f,.165f),centre+new V(1.02f,1.04f,.14f));
        }

        void Collapse()
        {
            Brain.enabled=false;
            At(-34,-39);
            Wall.Danes.SetPositionAndRotation(V.zero,Quaternion.identity);
            Wall.Fyrd.SetPositionAndRotation(V.forward*1.56f,Quaternion.identity);
            Wall.Danes.gameObject.SetActive(true);
            Wall.Fyrd.gameObject.SetActive(true);
            Ravens.SetLocalPositionAndRotation(new V(2,0,-6),Quaternion.identity);
            _lastMan=Wall.Shield.parent.GetComponentInChildren<UlfrPose>();
            _sister=Wall.Danes.Find("Eydis");
            Withdraw();
            Beornoth.SetPositionAndRotation(new V(5.6f,0,11),Quaternion.Euler(0,202,0));
            for(int i=0;i<4;i++)_press[i]=Wall.Fyrd.GetChild(8+i).Find("Spear");
            foreach(Transform soldier in Wall.Fyrd)
            {
                var shaft=soldier.Find("Spear");
                shaft.GetChild(0).localPosition=V.zero;
                shaft.localRotation=Quaternion.Euler(18,0,0);
            }
        }

        void GapView()
        {
            var film=Mission.Runner.Timeline;
            if(!film.Playing)return;
            string reel=film.CutsceneId;
            int shot=film.ShotIndex;
            var lens=Wall.View;
            V target=new V(0,1.23f,0);
            float t=film.ShotElapsed;
            float pull=Mathf.Min(t*.39f,2.9f);
            bool retreat=reel is "cs_ch05_collapse_5" or "cs_ch05_collapse_6";
            bool struck=reel=="cs_ch05_collapse_7";
            if(reel!="cs_ch05_collapse_1" || shot>1)
            {
                Ravens.localPosition=new V(2,0,-9-Mathf.Min(t,10)*.32f);
                _axe.localPosition=new V(.38f,.98f,.23f);
                _axe.localRotation=Quaternion.Euler(22,42,-11);
            }
            bool sky=struck && shot==2;
            Flock.gameObject.SetActive(sky);
            if(sky)Fly(t);
            float withdraw=retreat?1.7f+pull+(shot==1?2.8f:0):struck?9:1.7f;
            foreach(Transform soldier in Wall.Danes)
            {
                if(soldier==Ravens || soldier==Wall.Shield.parent)continue;
                V p=soldier.localPosition;
                p.z=-withdraw-.16f*Mathf.Abs(p.x+1.68f);
                soldier.localPosition=p;
            }
            float brace=.5f+.5f*Mathf.Sin(Time.time*4.7f);
            if(!struck || shot==0)
            {
                Wall.Shield.localPosition=new V(-.13f,1.12f+.17f*brace,.45f);
                Wall.Spear.localRotation=Quaternion.Euler(16+24*brace,0,0);
                Wall.Spear.GetChild(0).localPosition=V.down*.24f;
                _lastMan.RankLean=6+brace*7;
            }
            for(int i=1;i<=4;i++)
            {
                var spear=_press[i-1];
                var foe=spear.parent;
                float a=i*.59f;
                float range=1.56f+.14f*Mathf.Sin(Time.time*2+i);
                foe.position=new V(Mathf.Sin(a)*range,0,Mathf.Cos(a)*range);
                foe.rotation=Quaternion.Euler(0,180+a*Mathf.Rad2Deg,0);
                bool blow=struck && i==4 && shot==0;
                float attack=Mathf.Max(0,Mathf.Sin(Time.time*3.45f-i*1.57f));
                float jab=blow?Mathf.SmoothStep(0,1,t*1.7f)*Mathf.SmoothStep(0,1,(1.65f-t)*1.5f):
                    struck || retreat?0:attack*attack;
                var grip=foe.TransformPoint(.3f,1.05f+(blow?.41f:.16f)*jab,.18f+.19f*jab);
                V contact=blow?new V(.075f,1.61f,-.095f):new V(.27f,1.23f+.12f*Mathf.Sin(i*4),.17f);
                var aim=Quaternion.FromToRotation(V.up,contact-grip);
                spear.SetPositionAndRotation(grip,Quaternion.Slerp(foe.rotation*Quaternion.Euler(13,0,0),aim,jab));
                float length=V.Distance(grip,contact)+(blow?.22f:0);
                spear.GetChild(0).localPosition=V.down*(jab*(1.435f-length));
            }
            if(reel=="cs_ch05_collapse_1" && shot==0)
                lens.position=new V(-1.1f,3.58f,-3.5f+pull*.26f);
            else if(reel=="cs_ch05_collapse_1" && shot==1)
            {
                Ravens.localPosition=new V(2,0,-6-pull);
                float lift=Mathf.SmoothStep(0,1,t*.85f)*Mathf.SmoothStep(0,1,9-t);
                _axe.localPosition=new V(.38f,1.02f+.66f*lift,.23f+.14f*lift);
                _axe.localRotation=Quaternion.Euler(14,42,-11-12*lift);
                target=_grim.position+new V(.48f,1.46f,0);
                lens.position=target+new V(-1.15f,.18f,2.6f);
            }
            else if(reel=="cs_ch05_collapse_2" && shot==1)
            {
                target=Beornoth.position+V.up*1.47f;
                lens.position=target+new V(-.41f,-.32f,-1.8f+pull*.24f);
            }
            else if(retreat)
            {
                PullBack(t);
                target=_sister.position+V.up*1.37f;
                lens.position=target+(shot==0?new V(.23f,.24f,1.47f):new V(-1.18f,.82f,3.22f+pull));
            }
            else if(struck)
            {
                if(shot==0)
                {
                    float hit=Mathf.Max(0,t-.55f);
                    _lastMan.RankLean+=24*Mathf.SmoothStep(0,1,hit*4);
                    lens.position=new V(-1.25f,1.72f,-.81f)+V.up*(.09f*Mathf.Sin(42*hit)*Mathf.Exp(-4*hit));
                }
                else
                {
                    _lastMan.enabled=false;
                    Wall.Spear.gameObject.SetActive(false);
                    Wall.Shield.SetPositionAndRotation(new V(-1.02f,.13f,.67f),Quaternion.Euler(-87,37,0));
                    target=V.up*.79f;
                    lens.position=new V(-1.74f,1.38f,-1.29f-pull*.4f);
                    if(shot==1)_lastMan.Kneel(-7);
                    else if(shot==2)
                    {
                        lens.position=V.up*1.3f;
                        target=new V(.08f,3,.68f);
                    }
                    else
                    {
                        _lastMan.transform.SetPositionAndRotation(new V(0,.209f,.94f),Quaternion.Euler(-90,0,0));
                        target=_lastMan.InShallows()+new V(-.03f,0,.04f);
                        lens.position=target+new V(-.26f,.35f,-.13f);
                        _shallows??=new MaterialPropertyBlock();
                        _shallows.SetVector("_Shallows",new Vector4(target.x,target.z,0,1));
                        Wall.Water.SetPropertyBlock(_shallows);
                    }
                }
            }
            else lens.position=new V(-1.6f,1.94f,-1.25f+pull*.15f);
            lens.LookAt(target);Wolf.Settings.Unity.FocusPuller.Aim(target);
        }
    }
}
