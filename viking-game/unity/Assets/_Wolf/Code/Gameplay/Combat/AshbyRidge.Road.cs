using UnityEngine;
using Wolf.Player;
using Wolf.World;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge
    {
        bool _road,_intro,_roadCamera;
        float _roadStride;
        UlfrPose _brother;

        void SouthRoad(string id,bool horse,bool burden)
        {
            bool walk=id is "dlg_ch05_start" or "dlg_ch05_road";
            if(!walk && !_road)return;
            _road=walk;
            if(id!="dlg_ch05_village")Stow(walk);
            _intro=id=="dlg_ch05_start";
            _brother=Monk.GetComponentInChildren<UlfrPose>(true);
            _brother.Burden=walk && burden?Yoke:null;
            Yoke.gameObject.SetActive(walk && burden);
            Column.gameObject.SetActive(walk);
            Escort.gameObject.SetActive(walk && horse);
            if(!walk)
            {
                if(_roadCamera)Brain.enabled=true;
                _roadCamera=false;
                Eydis.SetPositionAndRotation(new V(-9,0,-18),Quaternion.Euler(0,180,0));
                Monk.transform.SetPositionAndRotation(new V(7,0,-26),Quaternion.Euler(0,180,0));
                if(_escortSkin)Yule.Stride(EscortLegs,0,0,false);
                return;
            }
            if(horse && !_escortSkin)_escortSkin=Yule.BindHorse(Escort,EscortLegs,HorseMesh,HorseMaterials);
            Monk.SetActive(true);
            Column.position=Mission.Player.position;
        }

        void Stow(bool carried)
        {
            Mission.Player.GetComponentInChildren<UlfrPose>().OnRoad=carried;
            _gear=Mission.Player.GetComponentInChildren<WeaponSwing>();
            _gear.enabled=!carried;
            _gear.Pivot.gameObject.SetActive(!carried);
        }

        UlfrPose _scout;
        bool _village;
        void EndConversation()
        {
            if(_scout)
            {
                _scout.enabled=true;
                // Freed, hanged or cut down: whatever was chosen, he is gone by supper.
                Scout.transform.Find("Scout").gameObject.SetActive(false);
                _scout=null;
            }
            if(_jarl)
            {
                Council.gameObject.SetActive(false);
                Escort.gameObject.SetActive(false);
                _jarl=null;
            }
            _hymn=_village=false;
            Brain.enabled=true;
            Stow(false);
        }

        void ScoutView()
        {
            var runner=Mission.Runner;
            var lens=Wall.View;
            string line=runner.LastLineId;
            bool leaving=line is "ch05_0072" or "ch05_0074" or "ch05_0075" or "ch05_0076" or "ch05_0077" or "ch05_0085" or "ch05_0086" or "ch05_0087";
            if(line=="ch05_0088")
                Scout.transform.Find("Scout").gameObject.SetActive(false);
            _scout.enabled=leaving;
            if(!leaving && _scout.gameObject.activeInHierarchy)_scout.Kneel(2*Mathf.Sin(Time.time*2),-34);
            var target=new V(3.64f,1.02f,-46.46f);
            lens.position=new V(.32f,1.61f,-48.64f);
            if(!runner.WaitingChoice)
            {
                if(runner.LastSpeaker=="hrolf")
                {
                    lens.position=new V(3.58f,1.28f,-47.36f);
                    target=new V(5,1.52f,-46);
                }
                else if(runner.LastSpeaker=="cuthwine")
                {
                    target=new V(3,leaving?1.52f:.94f,leaving?-46:-46.32f);
                    lens.position=target+new V(.51f,.08f,-1.06f);
                }
                else if(runner.LastSpeaker=="player")
                {
                    lens.position=new V(4.12f,1.47f,-46.6f);
                    target=new V(3,1.55f,-48);
                }
            }
            lens.LookAt(target);Wolf.Settings.Unity.FocusPuller.Aim(target);
        }


        void VillageView()
        {
            var runner=Mission.Runner;
            var lens=Wall.View;
            var film=runner.Timeline;
            var target=new V(-4.79f,1.08f,-67.17f);
            lens.position=new V(-2.43f,1.58f,-70.46f);
            if(film.Playing)
            {
                switch(film.ShotIndex)
                {
                    case 0: lens.position=new V(5,9.4f,-84+film.ShotElapsed*.36f); target=new V(-2,.53f,-69); break;
                    case 1:
                        float push=Mathf.SmoothStep(0,1,film.ShotElapsed/film.ShotDuration);
                        lens.position=V.Lerp(new V(6.8f,1.45f,-74.8f),new V(4.23f,.34f,-71.97f),push);
                        target=V.Lerp(new V(5.1f,.72f,-69.4f),new V(4.07f,.056f,-71.53f),push);
                        break;
                    default: lens.position=new V(-1.7f,1.33f,-72);break;
                }
            }
            else if(!runner.WaitingChoice)
            {
                if(runner.LastSpeaker=="grim")
                {
                    lens.position=new V(-4.48f,1.56f,-68.36f);
                    target=new V(-3,1.49f,-67);
                }
                else if(runner.LastSpeaker=="old_woman_ashby")
                {
                    lens.position=new V(-4.76f,1.29f,-68.63f);
                    target=new V(-5.48f,1.17f,-67);
                }
            }
            lens.LookAt(target);Wolf.Settings.Unity.FocusPuller.Aim(target);
        }

        void RoadView()
        {
            var runner=Mission.Runner;
            var film=runner.Timeline;
            bool opening=_intro && film.Playing;
            bool talk=!_intro && runner.WaitingBeat==null;
            if(_roadCamera!=(opening || talk))
            {
                _roadCamera=!_roadCamera;
                Brain.enabled=!_roadCamera;
            }
            int shot=opening?film.ShotIndex:-1;
            if(opening && Mission.Player.position.z< -94)
                Mission.Motor.Move(V.forward*.84f,Time.deltaTime);
            V at=Mission.Player.position;
            at.y=0;
            float distance=Mathf.Abs(Column.position.z-at.z);
            _roadStride+=distance;
            Column.position=new V(Mathf.Clamp(at.x,-2,2),0,at.z);
            Eydis.SetPositionAndRotation(at+new V(-1.14f,0,.09f),Quaternion.Euler(0,talk?52:4,0));
            Monk.transform.SetPositionAndRotation(at+new V(1.48f,0,.14f),Quaternion.Euler(0,talk?-48:-3,0));
            if(Escort.gameObject.activeSelf)
            {
                Escort.SetPositionAndRotation(at+new V(-2.34f,0,-.84f),Quaternion.identity);
                Yule.Stride(EscortLegs,_roadStride*4.4f,Mathf.Clamp01(distance/Mathf.Max(.001f,Time.deltaTime)),false);
            }
            Flock.gameObject.SetActive(shot==5);
            if(!_roadCamera)return;
            var lens=Wall.View;
            V target=at+V.up*1.28f;
            lens.position=at+new V(1.15f,2.08f,3.38f);
            if(opening)
            {
                switch(shot)
                {
                    case 0: lens.position=at+new V(-5,6,-9);break;
                    case 1: lens.position=at+new V(4,2.12f,-3);break;
                    case 2: lens.position=at+new V(-1.14f,1.42f,10.52f);target+=V.forward*6;break;
                    case 3: case 4: target=new V(-11,3,-67);lens.position=target+new V(8,2,-7+film.ShotElapsed*.25f);break;
                    case 5: Fly(film.ShotElapsed);lens.position=V.up*2;target=new V(0,10,3);break;
                    case 6: lens.position=at+new V(6,3,8);break;
                    case 7: lens.position=at+new V(.35f,1.71f,1.68f);break;
                    default: lens.position=at+new V(-2,2.55f,-2.83f);break;
                }
            }
            else if(!runner.WaitingChoice)
            {
                var speaker=runner.LastSpeaker;
                if(speaker=="wynstan" || speaker=="eydis")
                {
                    bool monk=speaker=="wynstan";
                    target=(monk?Monk.transform:Eydis).position+V.up*1.51f;
                    lens.position=target+new V(monk?-1.14f:1.08f,.04f,1.18f);
                }
            }
            lens.LookAt(target);Wolf.Settings.Unity.FocusPuller.Aim(target);
        }
    }
}
