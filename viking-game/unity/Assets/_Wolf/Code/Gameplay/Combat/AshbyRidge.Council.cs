using UnityEngine;
using Wolf.Player;
using Wolf.World;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge
    {
        UlfrPose _jarl;

        void Convene()
        {
            Council.gameObject.SetActive(true);
            _jarl=Council.Find("Arnbjorn").GetComponentInChildren<UlfrPose>();
            _jarl.enabled=false;
            if(!_escortSkin)_escortSkin=Yule.BindHorse(Escort,EscortLegs,HorseMesh,HorseMaterials);
            var grey=Council.Find("Sigtrygg");
            grey.GetComponentInChildren<UlfrPose>().LockArms(grey.TransformPoint(.16f,1.24f,.28f),grey.TransformPoint(-.19f,1.34f,.29f));
        }

        void CouncilView()
        {
            var runner=Mission.Runner;
            var film=runner.Timeline;
            bool rise=film.Playing && film.CutsceneId=="cs_ch05_camp_1";
            var lens=Wall.View;
            var seat=Council.Find("Arnbjorn");
            Escort.gameObject.SetActive(rise);
            if(rise)
            {
                Escort.SetPositionAndRotation(new V(2,0,-10),Quaternion.identity);
                seat.SetPositionAndRotation(Escort.TransformPoint(0,.98f,0),Quaternion.identity);
                _jarl.Ride(Escort,.06f*Mathf.Sin(Time.time));
                switch(film.ShotIndex)
                {
                    case 0: lens.position=new V(-6,5,-16);lens.LookAt(new V(1,0,4));break;
                    case 1: lens.position=new V(5,1,-6);lens.LookAt(new V(-2,.2f,1));break;
                    case 2: lens.position=new V(-1,1,9);lens.LookAt(new V(-5,.94f,14));break;
                    default: lens.position=new V(.59f,1.85f,-7.95f);lens.LookAt(new V(2,2,-10));break;
                }
                return;
            }
            var chair=Council.Find("Chair");
            seat.SetPositionAndRotation(chair.position,Quaternion.Euler(0,180,0));
            float turn=runner.LastSpeaker=="hrolf"?-.68f:runner.LastSpeaker=="sigtrygg"?.59f:.03f;
            _jarl.Sit(turn,seat.TransformPoint(-.225f,.676f,.46f),seat.TransformPoint(.225f,.676f,.46f),-10+Mathf.Sin(Time.time));
            var at=new V(0,1.03f,0);
            var eye=new V(-2.14f,1.98f,-3.29f);
            if(!runner.WaitingChoice)
            {
                var who=film.Playing?(film.ShotIndex==0?"sigtrygg":"hrolf"):runner.LastSpeaker;
                switch(who)
                {
                    case "grim": eye=new V(.41f,1.46f,-1.99f);at=new V(1.85f,1.51f,-1.32f);break;
                    case "arnbjorn": eye=new V(.24f,1.18f,-.09f);at=new V(0,1.03f,1.59f);break;
                    case "sigtrygg": eye=new V(-.26f,1.43f,.18f);at=new V(-1.61f,1.53f,1.22f);break;
                    case "hrolf":
                        if(runner.LastLineId=="ch05_0092" || runner.LastLineId=="ch05_0093")
                        {
                            eye=new V(0,1.8f,-.69f);
                            at=new V(0,0,0);
                        }
                        else {eye=new V(-.08f,1.33f,-.44f);at=new V(1.41f,1.51f,.39f);}
                        break;
                    case "player":eye=new V(.95f,1.48f,-.48f);at=new V(0,1.53f,-1.85f);break;
                }
            }
            lens.position=Council.position+eye;
            lens.LookAt(Council.position+at);
        }
    }
}
