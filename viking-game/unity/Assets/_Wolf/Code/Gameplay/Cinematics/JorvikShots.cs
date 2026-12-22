using UnityEngine;
using Unity.Cinemachine;
using Wolf.World;
using V=UnityEngine.Vector3;

namespace Wolf.Cinematics
{
    public sealed class JorvikShots : MonoBehaviour
    {
        public MissionDirector Mission;
        public GameObject Hood;
        CinemachineBrain _brain;

        void LateUpdate()
        {
            var runner=Mission.Runner;
            bool market=runner && runner.Running && runner.CurrentSequence=="dlg_ch04_market";
            string line=market?runner.LastLineId:null;
            bool cup=line is "ch04_0052" or "ch04_0053" or "ch04_0054" or "ch04_0055" or "ch04_0056" or "ch04_0057";
            bool book=line is "ch04_0058" or "ch04_0059" or "ch04_0060" or "ch04_0061" or "ch04_0062";
            var timeline=runner?runner.Timeline:null;
            bool reveal=timeline && timeline.Playing && timeline.CutsceneId=="cs_ch04_reveal_1";
            bool glimpse=timeline && timeline.Playing && timeline.CutsceneId=="cs_ch04_partial_1" && timeline.ShotIndex==1;
            if(reveal || glimpse)Hood.SetActive(false);
            else if(!Hood.activeSelf && runner && runner.CurrentSequence!="dlg_ch04_reveal")Hood.SetActive(true);
            bool portrait=glimpse || (reveal && timeline.ShotIndex<=2);
            if(!cup && !book && !portrait)
            {
                ReleaseCamera();
                return;
            }
            if(!_brain)
            {
                var lens=Camera.main;
                if(!lens || !lens.TryGetComponent<CinemachineBrain>(out var brain) || !brain.enabled)return;
                _brain=brain;
                brain.enabled=false;
            }
            var shot=_brain.transform;
            if(portrait)
            {
                shot.position=new V(.33f-.14f*timeline.ShotIndex,1.64f,46.65f);
                shot.LookAt(new V(-1,1.55f,47));
                return;
            }
            if(line=="ch04_0059")
            {
                shot.position=new V(17.97f,1.64f,-4.21f);
                shot.LookAt(new V(17,1.56f,-4));
                return;
            }
            shot.position=cup?new V(18.83f,1.59f,-9.38f):new V(18.78f,1.56f,-4.42f);
            shot.LookAt(cup?new V(18,1,-9.61f):new V(18,1.01f,-4.08f));
        }

        void OnDisable()=>ReleaseCamera();
        void ReleaseCamera()
        {
            if(!_brain)return;
            _brain.enabled=true;
            _brain=null;
        }
    }
}
