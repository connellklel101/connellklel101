using UnityEngine;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.Combat
{
    public sealed partial class AshbyRidge
    {
        public Transform NightCamp,Serpent,GreyShield,Psalter;
        UlfrPose _girl,_grey,_prayer,_visitor;
        string _visit;
        bool _laidDown;

        void Watch(string id,bool book)
        {
            if(_visitor)
            {
                _visitor.transform.SetLocalPositionAndRotation(_home,_facing);
                _visitor.enabled=_gear.enabled=Brain.enabled=true;
                _gear.Pivot.gameObject.SetActive(true);
                _gear.Shield.gameObject.SetActive(true);
                _visitor=null;
            }
            bool night=id.StartsWith("dlg_ch05_camp");
            if(NightCamp.gameObject.activeSelf!=night)
            {
                NightCamp.gameObject.SetActive(night);
                _girl=Eydis.GetComponentInChildren<UlfrPose>(true);
                _grey=Sigtrygg.GetComponentInChildren<UlfrPose>(true);
                _prayer=Monk.GetComponentInChildren<UlfrPose>(true);
                _girl.enabled=_grey.enabled=_prayer.enabled=!night;
                Psalter.gameObject.SetActive(book && Monk.activeSelf);
            }
            if(id is not ("dlg_ch05_camp_eydis" or "dlg_ch05_camp_wynstan" or "dlg_ch05_camp_sigtrygg"))return;
            _visit=id;
            _visitor=Mission.Player.GetComponentInChildren<UlfrPose>();
            _home=_visitor.transform.localPosition;
            _facing=_visitor.transform.localRotation;
            _gear=Mission.Player.GetComponentInChildren<WeaponSwing>();
            _gear.enabled=Brain.enabled=false;
            _gear.Pivot.gameObject.SetActive(false);
            _gear.Shield.gameObject.SetActive(false);
            _visitor.enabled=false;
        }

        bool _hymn;

        void Hymn()
        {
            var runner=Mission.Runner;
            var film=runner.Timeline;
            var lens=Wall.View;
            var eye=new V(2.04f,1.47f,-8.15f);
            var at=new V(3.45f,1.36f,7.3f);
            if(film.Playing)
            {
                switch(film.ShotIndex)
                {
                    case 0: eye=new V(-2,2.7f,-8.2f);at=new V(1,1,17);break;
                    case 1: eye=new V(3.7f,1.52f,-5.96f);at=new V(3,1.56f,-7);break;
                    case 2: eye=new V(-2,1.49f,9.1f);at=new V(-6,1,21);break;
                }
            }
            else if(!runner.WaitingChoice)
            {
                if(runner.LastSpeaker=="saxon_sentry")
                {
                    eye=new V(2.67f,1.43f,5.75f);
                    at=new V(3.48f,1.43f,7.28f);
                }
                else if(runner.LastSpeaker=="player")
                {
                    eye=new V(2.39f,1.52f,-5.63f);
                    at=new V(3,1.52f,-7);
                }
            }
            lens.position=eye;
            lens.LookAt(at);Wolf.Settings.Unity.FocusPuller.Aim(at);
        }

        void ByTheFires()
        {
            float sway=Mathf.Sin(Time.time*1.79f);
            var runner=Mission.Runner;
            if(_visitor && _visit=="dlg_ch05_camp_sigtrygg" && runner.WaitingChoice)_laidDown=true;
            _girl.Sit(-.18f,Serpent.TransformPoint(-.36f,.035f,0),Serpent.TransformPoint(.36f,.035f,0),-12+sway,true);
            if(_laidDown)
            {
                GreyShield.SetPositionAndRotation(Sigtrygg.position+new V(-.82f,.42f,-.42f),Quaternion.Euler(-12,163,0));
                _grey.Sit(.15f,Sigtrygg.TransformPoint(-.21f,.66f,.43f),Sigtrygg.TransformPoint(.2f,.66f,.45f),-3+sway);
            }
            else _grey.Sit(.06f,GreyShield.TransformPoint(-.34f,0,.03f),GreyShield.TransformPoint(.105f,0,.115f),4+sway);
            if(Monk.activeSelf)_prayer.Kneel(2*sway,_visitor && _visit=="dlg_ch05_camp_wynstan"?-32:-7,true);
            if(!_visitor)return;
            bool brother=_visit=="dlg_ch05_camp_wynstan";
            bool girl=_visit=="dlg_ch05_camp_eydis";
            var actor=brother?Monk.transform:girl?Eydis:Sigtrygg;
            V p=actor.position;
            var body=_visitor.transform;
            body.SetPositionAndRotation(p+new V(girl?-.89f:brother?1.14f:.81f,0,girl || brother?-.25f:0),Quaternion.Euler(0,girl?156:brother?217:189,0));
            if(!girl && !brother)_visitor.Sit(.86f,body.TransformPoint(-.18f,.67f,.44f),body.TransformPoint(.2f,.66f,.44f),-8+sway);
            else _visitor.Sit(girl?-1:1,body.TransformPoint(-.19f,.39f,.34f),body.TransformPoint(.19f,.43f,.33f),-12+sway,true);
            float focus=brother?.94f:girl?.75f:1.04f;
            var eye=p+new V(girl?-.45f:brother?.56f:.13f,1.19f,-2.39f);
            var target=p+new V(girl?-.44f:brother?.5f:.14f,focus-.26f,0);
            if(runner.Timeline.Playing || (!runner.WaitingChoice && runner.LastSpeaker is "wynstan" or "sigtrygg" or "eydis"))
            {
                target=p+new V(0,focus,brother?-.3f:-.14f);
                eye=target+new V(girl?-.46f:.43f,.21f,runner.Timeline.Playing?-.91f:-1.37f);
            }
            Wall.View.position=eye;
            Wall.View.LookAt(target);
        }
    }
}
