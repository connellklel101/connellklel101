using UnityEngine;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge
    {
        public ParticleSystem Spray;
        Transform _priest,_volley,_leader;
        UlfrPose[] _praying;

        void Dawn()
        {
            Brain.enabled=false;
            Muster.gameObject.SetActive(true);
            _priest=Muster.Find("Brother");
            _volley=Muster.Find("Volley");
            foreach(Transform shaft in _volley)shaft.gameObject.SetActive(false);
            _leader=Council.Find("Hrolf");
            _leader.SetParent(Muster,false);
            _leader.SetPositionAndRotation(new V(2.43f,0,-6.34f),Quaternion.Euler(0,-144,0));
            _priest.GetComponentInChildren<UlfrPose>().LockArms(
                _priest.TransformPoint(-.29f,.92f,.12f),_priest.TransformPoint(.3f,1.19f,.3f));
            Wall.Danes.gameObject.SetActive(true);
            Wall.Danes.position=V.back*7.36f;
            Wall.Fyrd.position=V.forward*8.3f;
            _praying=Wall.Fyrd.GetComponentsInChildren<UlfrPose>();
            Beornoth.gameObject.SetActive(true);
        }

        void Prayer(bool kneel)
        {
            foreach(var man in _praying)
            {
                if(man.enabled==kneel)
                {
                    man.RankShield.localPosition=kneel?new V(-.16f,.49f,.66f):new V(-.12f,1.07f,.4f);
                    man.enabled=!kneel;
                }
                if(kneel){ man.Kneel(0,-14); man.GripRankWeapons(); }
            }
        }

        void EndDawn()
        {
            Prayer(false);
            Wall.Water.SetPropertyBlock(null);
            _praying=null;
            _leader.SetParent(Council,false);
            _leader.SetLocalPositionAndRotation(new V(1.41f,0,.39f),Quaternion.Euler(0,-116,0));
            Muster.gameObject.SetActive(false);
            Wall.Danes.gameObject.SetActive(false);
            Wall.Danes.position=V.zero;
            Wall.Fyrd.position=V.forward*6;
            Beornoth.gameObject.SetActive(false);
            Beornoth.SetPositionAndRotation(V.forward*10,Quaternion.Euler(0,180,0));
            Brain.enabled=true;
        }

        void Splash(V at,int seed,int count,float speed)
        {
            at.y=.115f;
            var drop=new ParticleSystem.EmitParams{position=at};
            for(int j=0;j<count;j++)
            {
                float angle=seed*1.35f+j*2.4f;
                drop.velocity=new V(Mathf.Sin(angle)*.64f,speed*(.76f+.24f*Mathf.Sin(3*angle)),Mathf.Cos(angle)*.58f-.22f);
                Spray.Emit(drop,1);
            }
        }

        void Wade(Transform line,float z)
        {
            float old=line.position.z;
            float depth=Mathf.SmoothStep(0,.42f,(6.83f-Mathf.Abs(z))*.52f);
            line.position=new V(0,-depth,z);
            if(depth<=0 || Mathf.Approximately(old,z) || Mathf.Abs(old-z)>.6f)return;
            for(int i=-7;i<=7;i++)
            {
                int step=Mathf.FloorToInt(z*2.8f+i*.37f);
                if(step==Mathf.FloorToInt(old*2.8f+i*.37f))continue;
                Splash(new V(.84f*i+((step&1)==0?.14f:-.14f),0,z+.16f*Mathf.Sign(z-old)),i+step,8,1.46f);
            }
        }

        void Volley(float t,float duration)
        {
            const float flight=.796f;
            for(int i=0;i<_volley.childCount;i++)
            {
                var arrow=_volley.GetChild(i);
                float start=(duration-1.18f)*i/(_volley.childCount-1);
                float age=t-start;
                float impactZ=-3.36f+2*(start+flight)/duration+1.37f+.62f*Mathf.Cos(i);
                float x=5.74f*Mathf.Sin(i*2.4f);
                if(age>=flight && arrow.gameObject.activeSelf)
                    Splash(new V(x,0,impactZ),i,19,2.68f);
                arrow.gameObject.SetActive(age>=0 && age<flight);
                if(!arrow.gameObject.activeSelf)continue;
                var p=new V(x,6.4f-4*age-4.905f*age*age,impactZ+11*(flight-age));
                arrow.SetPositionAndRotation(p,Quaternion.FromToRotation(V.up,new V(0,-4-9.81f*age,-11)));
            }
        }

        void DawnView()
        {
            var runner=Mission.Runner;
            if(runner.WaitingBeat!=null){ EndDawn();return; }
            var film=runner.Timeline;
            bool advance=film.Playing && film.CutsceneId=="cs_ch05_battle_morning_2";
            int shot=film.Playing?film.ShotIndex:-1;
            float t=film.ShotElapsed;
            V eye=new V(-3,2.07f,-4.92f),at=new V(-.58f,1.29f,-7.36f);
            _priest.gameObject.SetActive(!advance);
            _leader.gameObject.SetActive(!advance);
            Beornoth.gameObject.SetActive(!advance);
            _volley.gameObject.SetActive(advance && shot==2);
            if(advance)
            {
                float progress=Mathf.Clamp01(t/film.ShotDuration);
                float z=shot<3?-7.36f+2*(shot+progress):shot==3?-1.36f*(1-progress):0;
                Wade(Wall.Danes,z);
                Wade(Wall.Fyrd,shot<3?8.3f:shot==3?Mathf.Lerp(8.3f,1.58f,progress):1.58f);
                Wall.Wash(shot==4?1:.68f);
                Prayer(false);
                at=Wall.Danes.position+V.up;
                eye=at+new V(-2,1.17f,3.17f);
                if(shot==1){eye=at+new V(-.57f,-.25f,1.63f);at.y=.48f;}
                if(shot==2)
                {
                    eye=at+new V(5.21f,1.29f,3.91f);
                    at.y=1.56f;
                    Volley(t,film.ShotDuration);
                }
                if(shot>=3){eye=new V(6.89f,2.3f,-1.53f);at=new V(.7f,.99f,1);}
            }
            else
            {
                Beornoth.position=new V(1.2f,0,6.82f);
                _leader.rotation=Quaternion.Euler(0,shot<0?-42:-144,0);
                Prayer(shot==5);
                switch(shot)
                {
                    case 0: eye=new V(-5.9f,1.21f,-4);at=new V(3,.48f,4);break;
                    case 1: eye=new V(4,1.51f,1);at=new V(0,1,8);break;
                    case 2: eye=new V(-7.1f,1.66f,6);at=new V(1,1.12f,8);break;
                    case 3: eye=new V(2.6f,2.61f,8);at=new V(9,2.82f,12);break;
                    case 4: eye=new V(.55f,1.4f,5.22f);at=new V(1.2f,1.52f,6.82f);break;
                    case 5: eye=new V(-3.68f,1.5f,4.12f);at=new V(-2,1.31f,7);break;
                    case 6: eye=new V(-6,3.85f,-1.8f);at=new V(0,1,-7);break;
                    case 7: eye=new V(-1.26f,1.47f,-5.89f);at=new V(-1.68f,1.31f,-7.36f);break;
                    case 8: eye=new V(-.31f,1.72f,-5.92f);at=new V(2,1.38f,-7.36f);break;
                }
                if(shot<0 && !runner.WaitingChoice && runner.LastSpeaker=="hrolf")
                {eye=new V(1.42f,1.69f,-5);at=new V(2.43f,1.46f,-6.34f);}
            }
            Wall.View.position=eye;
            Wall.View.LookAt(at);
        }
    }
}
