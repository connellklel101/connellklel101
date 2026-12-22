using Unity.Cinemachine;
using UnityEngine;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;
using Wolf.Story.Unity;
using B = UnityEngine.HumanBodyBones;

namespace Wolf.Cinematics
{
    // The Saga still owns dialogue, choices and the seven winters title sequence.
    public sealed class ShipNight : MonoBehaviour
    {
        public DialogueRunner Runner;
        public Camera Lens;
        public UlfrPose Ulfr, Sigtrygg;
        public Transform Ship, Jarl, Helm, Mail, Stick;
        public Transform[] Flames;
        public Light Moon, Lantern;
        Transform _head, _jarlHead;
        Quaternion _gaze, _jarlGaze;
        float _time, _comfort, _turn, _departure, _away, _scrub;
        bool _staged;

        void SeatUlfr()
        {
            _staged = true;
            Lens.GetComponent<CinemachineBrain>().enabled = false;
            Lens.fieldOfView = 42;
            var player = Ulfr.transform.parent;
            player.GetComponent<CharacterController>().enabled = false;
            player.GetComponent<TraversalController>().enabled = false;
            var gear = player.GetComponent<WeaponSwing>();
            gear.enabled = false;
            gear.Pivot.gameObject.SetActive(false);
            gear.Shield.gameObject.SetActive(false);
            Ulfr.enabled = false;
            player.SetParent(Ship, false);
            player.localPosition = new Vector3(-.56f,0,0);
            player.localRotation = Quaternion.Euler(0,14,0);
            _head = Ulfr.GetComponent<Animator>().GetBoneTransform(B.Head);
            _gaze = _head.localRotation;
            Jarl.gameObject.SetActive(true);
            _jarlHead = Sigtrygg.GetComponent<Animator>().GetBoneTransform(B.Head);
            _jarlGaze = _jarlHead.localRotation;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", new Color(.54f,.71f,.88f));
            Sigtrygg.GetComponentInChildren<SkinnedMeshRenderer>().SetPropertyBlock(tint);
            Helm.SetParent(_jarlHead, true);
            Mail.gameObject.SetActive(true);
            Stick.gameObject.SetActive(true);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            for (int i=0; i<Flames.Length; i++)
            {
                float f = Mathf.Sin(_time*7+i*4) + .5f*Mathf.Sin(_time*11+i);
                Flames[i].localScale = new Vector3(.2f,.32f+f*.1f,.2f);
            }
            Lantern.intensity = 2.7f + .3f*Mathf.Sin(_time*6) + .15f*Mathf.Sin(_time*11);
            if (Runner.CurrentSequence != "dlg_pro_ships") return;
            if (!_staged) SeatUlfr();

            string line = Runner.LastLineId;
            bool choice = Runner.WaitingChoice;
            bool sailing = Runner.Timeline.Playing && Runner.Timeline.CutsceneId == "cs_pro_ships_1";
            bool working = line == null || line == "pro_0224" || line == "pro_0235" || line == "pro_0244";
            _turn = Mathf.MoveTowards(_turn, working || line == "pro_0245" ? 0 : 1, dt * 1.7f);
            var u = Ulfr.transform;
            _scrub=Mathf.MoveTowards(_scrub,working?1:0,dt*4);
            float scrub = _scrub*Mathf.Sin(_time*6);
            Ulfr.Sit(_turn, u.TransformPoint(-.18f,.72f,.34f), u.TransformPoint(.06f+scrub*.08f,.78f,.36f));
            _head.localRotation = _gaze;
            _head.Rotate(u.up, 31*_turn, Space.World);
            _head.Rotate(u.right, 8-18*_turn, Space.World);
            var palm=u.TransformPoint(.102f+scrub*.08f,.81f,.385f);
            var shaft=(u.right*.78f+u.up*(.43f+.13f*_scrub)-u.forward*.17f).normalized;
            Stick.SetPositionAndRotation(palm,Quaternion.FromToRotation(Vector3.up,shaft));
            Ulfr.Hold(true,palm,shaft,.01f);
            Jarl.gameObject.SetActive(line != null);
            if (line != null)
            {
                bool away = line == "pro_0229" || line == "pro_0244" || line == "pro_0245";
                var choices = Services.Get<StoryService>().State.ChoicesLog;
                bool touch = choices.Count > 0 && choices[choices.Count-1].LineId == "pro_0240" &&
                    (line == "pro_0236" || line == "pro_0241");
                _comfort = Mathf.MoveTowards(_comfort, touch ? 1 : 0, dt*1.4f);
                Jarl.localPosition = new Vector3(.54f-.19f*_comfort,-.045f,0);
                Vector3 hand = Vector3.Lerp(Jarl.TransformPoint(-.22f,.625f,.4f),
                    _head.position - u.up*.15f + u.right*.14f, _comfort);
                _away=Mathf.MoveTowards(_away,away?1:0,dt*2.2f);
                Sigtrygg.Sit(Mathf.SmoothStep(-.75f,.3f,_away), hand, Jarl.TransformPoint(.23f,.625f,.39f));
                _jarlHead.localRotation = _jarlGaze;
                _jarlHead.Rotate(Jarl.up, Mathf.SmoothStep(-32,24,_away), Space.World);
                _jarlHead.Rotate(Jarl.right, -6 + 2*Mathf.Sin(_time*2), Space.World);
            }
            if (sailing)
            {
                _departure += dt;
                float dawn = Mathf.SmoothStep(0,1,_departure/13);
                Moon.intensity = .38f + dawn;
                Lens.backgroundColor = RenderSettings.fogColor = Color.Lerp(new Color(.04f,.08f,.16f),new Color(.79f,.58f,.38f),dawn);
            }
            Ship.position = new Vector3(0,.48f+.025f*Mathf.Sin(_time*1.5f),1 + 21*(1-Mathf.Exp(-_departure*.037f)));
            Ship.rotation = Quaternion.Euler(.65f*Mathf.Sin(_time),0,.6f*Mathf.Cos(_time*.8f));

            if (sailing)
            {
                int shot = Runner.Timeline.ShotIndex;
                if (shot < 2) Frame(new Vector3(7,2.8f,6+_departure*.34f), new Vector3(0,.65f,0));
                else if (shot == 2) Frame(new Vector3(-4,1.5f,3), new Vector3(0,1,0));
                else Frame(new Vector3(-.1f,1.47f,1.55f), new Vector3(-.54f,1.22f,0));
            }
            else if (line == null || line == "pro_0245")
                Frame(new Vector3(-1.35f,1.32f,1.94f), new Vector3(-.54f,1,0));
            else if (!choice && (line == "pro_0226" || line == "pro_0236" || line == "pro_0241"))
                Frame(new Vector3(-.78f,1.43f,1.29f), new Vector3(.54f,1.09f,0));
            else Frame(new Vector3(-.21f,1.44f,2.43f), new Vector3(0,.92f,0));
        }

        void Frame(Vector3 eye, Vector3 focus)
        {
            Vector3 at = Ship.position + eye;
            Lens.transform.SetPositionAndRotation(at, Quaternion.LookRotation(Ship.position + focus - at));
        }
    }
}
