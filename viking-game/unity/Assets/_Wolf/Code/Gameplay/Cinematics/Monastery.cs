using Unity.Cinemachine;
using UnityEngine;
using Wolf.Core;
using Wolf.World;

namespace Wolf.Cinematics
{
    // Stage the crossing, the abbey and the beach camp from the current sequence, including checkpoint entries.
    public sealed class Monastery : MonoBehaviour
    {
        public MissionDirector Mission;
        public Camera Lens;
        public Transform Monk, Eydis, Hrolf, Ship, Crew, Refugees;
        public MeshRenderer Water;
        readonly Vector4[] _blades=new Vector4[4];
        MaterialPropertyBlock _wash;
        public Transform[] Oars;
        public Wolf.Player.UlfrPose[] Rowers;
        public GameObject Fire, Camp, Charter;
        public Light Sun;
        System.IDisposable _subscription;
        CinemachineBrain _brain;
        bool _atSea, _camp, _returning, _freed;
        float _time, _rest;
        string _scene;
        Wolf.Player.UlfrPose _ulfr, _eydis;
        public GameObject BeachSeat;

        Transform _beached;
        void Awake()
        {
            _brain=Lens.GetComponent<CinemachineBrain>();
            _beached=BeachSeat.transform.parent.Find("Beached Sea-Wolf");
            var desk=Charter.transform.parent;
            var wood=desk.GetComponentInChildren<MeshRenderer>().sharedMaterials;
            var archive=HallCraft.Chamber(transform,wood[0],wood[1],"East archive",new Vector3(8.3f,0,26.08f),90,5.5f,1.66f);
            desk.position=new Vector3(8.24f,0,26.24f);
            foreach(var objective in Mission.Objectives)
                if(objective && objective.BeatId=="ch02_archive")
                {
                    objective.transform.position=new Vector3(8.19f,1,25.27f);
                    objective.Zone.Size=new Vector3(2.55f,4,2.07f);
                    objective.Objective="Enter the east archive and examine the sealed deeds.";
                }
            FindAnyObjectByType<Wolf.Player.PlayerCamera>()?.AddRoom(archive.position+Vector3.up*1.6f,new Vector3(5.8f,3.3f,5));
            for(int i=0;i<15;i++)
            {
                float z=-.85f+i*.17f;
                HallCraft.Wood(archive,wood[i%2],"Bound register",new Vector3(2.5f,.63f,z),
                    new Vector3(.32f,.27f+.025f*(i%4),.14f)).localRotation=Quaternion.Euler(i%3-1,0,0);
            }
            // Tide line and a weathered landing at the abbey, clear of the embark point.
            var coast=BeachSeat.transform.parent;
            for(int i=0;i<11;i++)
            {
                float h=.49f+.22f*Mathf.Sin(i*2.4f);
                HallCraft.Wood(coast,wood[i%2],"Old jetty",new Vector3(6+i*.56f,h*.5f,-31-.34f*i),
                    new Vector3(.22f,h,.22f)).localRotation=Quaternion.Euler(i%4*4,0,6-i);
            }
            for(int i=0;i<22;i++)
            {
                if(i is 9 or 16 or 17 or 20) continue;
                var at=new Vector3(5.44f+i*.28f,.23f-.006f*i,-31.87f-.17f*i);
                HallCraft.Wood(coast,wood[i%2],"Split landing board",at,
                    new Vector3(.29f,.09f,1.86f+.12f*Mathf.Sin(i))).localRotation=Quaternion.Euler(i%4-2,31+i%3,i==18?-19:0);
            }
            _wash=new MaterialPropertyBlock();
            _subscription=Services.Events.Subscribe<SequenceStarted>(Enter);
        }
        void OnDestroy()=>_subscription?.Dispose();

        void Enter(in SequenceStarted e)
        {
            _scene=e.Id;
            _time=0;
            _rest=0;
            var state=Services.Get<StoryService>().State;
            _returning=e.Id=="dlg_ch02_voyage" || e.Id=="dlg_ch02_letters";
            _atSea=_returning || e.Id=="dlg_ch02_start" || e.Id=="dlg_ch02_oars";
            _camp=e.Id=="dlg_ch02_camp" || e.Id=="dlg_ch02_night" || e.Id=="dlg_ch02_end" || e.Id=="dlg_ch02_complete";
            _freed=e.Id=="dlg_ch02_freed";
            if(_beached) _beached.gameObject.SetActive(!_atSea);
            Ship.gameObject.SetActive(_atSea);
            if(!_atSea)
            {
                Water.SetPropertyBlock(null);
                System.Array.Clear(_blades,0,_blades.Length);
            }
            if(_atSea)foreach(var rower in Rowers)rower.enabled=false;
            Camp.SetActive(_camp);
            Crew.gameObject.SetActive(_atSea);
            Refugees.gameObject.SetActive(_freed);
            Fire.SetActive(!_camp && !_atSea && state.Flag("monastery_burned").Truthy);
            Charter.SetActive(!state.Flag("ch2_charter_burned").Truthy && !state.Flag("searched_archive").Truthy);
            bool seated=e.Id=="dlg_ch02_night";
            BeachSeat.SetActive(seated);
            _brain.enabled=!_atSea && e.Id!="dlg_ch02_camp" && !seated;
            Sun.intensity=_camp?.17f:_atSea?1.35f:1.03f;
            RenderSettings.fogDensity=_camp?.037f:_atSea?.009f:.016f;
            RenderSettings.fogColor=_camp?new Color(.071f,.092f,.166f):_atSea?new Color(.54f,.66f,.72f):new Color(.61f,.64f,.66f);
            RenderSettings.ambientLight=_camp?new Color(.15f,.17f,.24f):new Color(.46f,.48f,.5f);
            Monk.SetParent(_atSea?Ship:null,true);
            Eydis.SetParent(_atSea?Ship:null,true);
            Monk.gameObject.SetActive(!_atSea || _returning);
            Hrolf.gameObject.SetActive(e.Id=="dlg_ch02_decision" || e.Id=="dlg_ch02_burned" || e.Id=="dlg_ch02_camp");
            if(_atSea)
            {
                Monk.localPosition=new Vector3(.87f,.01f,1.35f);
                Monk.localRotation=Quaternion.Euler(0,-128,0);
                Eydis.localPosition=new Vector3(-.89f,.01f,1.36f);
                Eydis.localRotation=Quaternion.Euler(0,143,0);
                return;
            }
            if(_camp)
            {
                var gear=Mission.Player.GetComponentInChildren<Wolf.Combat.WeaponSwing>();
                gear.enabled=false;
                gear.Pivot.gameObject.SetActive(false);
                gear.Shield.gameObject.SetActive(false);
                _ulfr=Mission.Player.GetComponentInChildren<Wolf.Player.UlfrPose>();
                _eydis=Eydis.GetComponentInChildren<Wolf.Player.UlfrPose>();
                _ulfr.Companion=true;
                _ulfr.enabled=_eydis.enabled=!seated;
                bool blaze=e.Id=="dlg_ch02_camp";
                Camp.transform.Find("Flame").gameObject.SetActive(blaze);
                Camp.transform.Find("Watch fire").GetComponent<Light>().range=blaze?14:2.2f;
                if(seated)
                {
                    Mission.Warp(BeachSeat.transform.TransformPoint(-.36f,.025f,-.27f),Quaternion.Euler(0,5,0));
                    Eydis.SetPositionAndRotation(BeachSeat.transform.TransformPoint(.34f,.02f,-.36f),Quaternion.Euler(0,-6,0));
                    Monk.position=new Vector3(-.51f,0,-24);
                    return;
                }
                Mission.Warp(new Vector3(1,.05f,-21),Quaternion.Euler(0,180,0));
                Eydis.SetPositionAndRotation(new Vector3(2.05f,0,-22.14f),Quaternion.Euler(0,-68,0));
                Monk.SetPositionAndRotation(new Vector3(-.51f,0,-24),Quaternion.Euler(0,28,0));
                Hrolf.SetPositionAndRotation(new Vector3(.93f,0,-25),Quaternion.identity);
                if(e.Id=="dlg_ch02_complete") Services.Events.Raise(new ObjectiveNote("Chapter 2 complete   /   The Monastery Raid"));
                return;
            }
            bool landing=e.Id=="dlg_ch02_gatefield" || e.Id=="dlg_ch02_landing" || e.Id=="dlg_ch02_close";
            Eydis.SetPositionAndRotation(landing?new Vector3(-2,0,-2):new Vector3(-2,0,23),Quaternion.Euler(0,140,0));
            Monk.SetPositionAndRotation(new Vector3(.53f,0,23.6f),Quaternion.Euler(0,195,0));
            if(e.Id=="dlg_ch02_gatefield") Mission.Warp(new Vector3(0,.06f,-5),Quaternion.identity);
            else if(!landing) Mission.Warp(new Vector3(0,.06f,21),Quaternion.identity);
        }

        static void Rest(Wolf.Player.UlfrPose pose,int side,float t,float still)
        {
            var body=pose.transform;
            float glance=Mathf.Lerp(.72f+.25f*Mathf.Sin(t*.67f),.02f,still);
            pose.Sit(side*glance,body.TransformPoint(-.164f,.364f,.36f),
                body.TransformPoint(.16f,.458f,.292f),-13+1.4f*Mathf.Sin(t*1.7f),true,side<0?still:0);
        }

        void LateUpdate()
        {
            if(_scene==null) return;
            _time+=Time.deltaTime;
            if(_freed)
                Refugees.position=new Vector3(-3,0,22-Mathf.Min(49,_time*3.15f));
            if(_scene=="dlg_ch02_night")
            {
                bool closing=Mission.Runner.LastLineId is "ch02_0437" or "ch02_0438" or "ch02_0439" or "ch02_0440";
                _rest=Mathf.MoveTowards(_rest,closing?1:0,Time.deltaTime*.68f);
                float still=Mathf.SmoothStep(0,1,_rest);
                Rest(_ulfr,1,_time,still);
                Rest(_eydis,-1,_time+2.5f,still);
                Lens.transform.position=BeachSeat.transform.TransformPoint(-.06f+.32f*Mathf.Sin(_time*.12f),1.09f,2.11f);
                Lens.transform.LookAt(BeachSeat.transform.TransformPoint(0,.61f,-.09f));
                return;
            }
            if(_scene=="dlg_ch02_camp")
            {
                float drift=Mathf.SmoothStep(0,1,_time/16f);
                Lens.transform.position=new Vector3(4.97f-drift*.32f,1.73f,-21.44f-drift*.31f);
                Lens.transform.LookAt(new Vector3(.61f,1.06f,-22.99f));
                return;
            }
            if(!_atSea)
            {
                if(Mission.Runner.WaitingBeat=="ch02_archive" && _scene!="dlg_ch02_archive_alone")
                    Monk.position=Vector3.MoveTowards(Monk.position,new Vector3(6.69f,0,24.47f),Time.deltaTime*1.8f);
                return;
            }
            float t=Time.time;
            Ship.SetPositionAndRotation(new Vector3(0,.18f+.054f*Mathf.Sin(t*1.38f),-143+4*Mathf.Sin(t*.14f)),
                Quaternion.Euler(1.2f*Mathf.Sin(t*1.24f),0,2.25f*Mathf.Sin(t*.94f)));
            Row(Ship,Oars,Rowers,t,Water,_wash,_blades);
            bool wide=_scene=="dlg_ch02_start" || _scene=="dlg_ch02_voyage" && _time<6;
            Vector3 at=wide?new Vector3(7.4f,3.25f,8.4f):new Vector3(1.98f,1.69f,-1.92f);
            at.x+=.33f*Mathf.Sin(t*.31f);
            Lens.transform.position=Ship.TransformPoint(at);
            Lens.transform.LookAt(Ship.TransformPoint(wide?Vector3.up*1.6f:new Vector3(0,1.28f,.68f)));
        }

        internal static void Row(Transform ship,Transform[] oars,Wolf.Player.UlfrPose[] rowers,float t,
            MeshRenderer water,MaterialPropertyBlock wash,Vector4[] blades)
        {
            float surface=water.transform.TransformPoint(0,.5f,0).y; // The swell mesh bounds also include the wave crests.
            for(int i=0;i<oars.Length;i++)
            {
                var tip=Stroke(oars[i],rowers[i],i,t,surface);
                // Leave a widening eddy at the last submerged position during recovery.
                if(tip.y<surface)
                    blades[i]=new Vector4(tip.x,tip.z,1,0);
                else
                    blades[i].w+=Time.deltaTime;
            }
            wash.SetVector("_Longship",new Vector4(ship.position.x,ship.position.z,1,blades.Length));
            wash.SetVectorArray("_Blades",blades);
            water.SetPropertyBlock(wash);
        }

        static Vector3 Stroke(Transform oar,Wolf.Player.UlfrPose rower,int i,float t,float surface)
        {
            float phase=t*2.35f+.061f*(i/2);
            int side=i%2==0?-1:1;
            float stroke=Mathf.Cos(phase);
            // Set the catch from the actual height and roll of each oarlock.
            float dip=Mathf.Asin(Mathf.Clamp((surface-.17f-oar.position.y)/3.22f,-1,1))*Mathf.Rad2Deg;
            dip-=side*Mathf.Asin(oar.parent.right.y)*Mathf.Rad2Deg;
            float pitch=Mathf.Lerp(-4,dip,.5f-.5f*Mathf.Sin(phase));
            oar.localRotation=Quaternion.Euler(0,side*10*stroke,side*pitch);
            var grip=oar.TransformPoint(-.84f,.04f,0);
            var span=oar.right*.135f;
            rower.Sit(0,grip+span,grip-span,-3-13*stroke);
            rower.Hold(false,grip+span,oar.right,.023f);
            rower.Hold(true,grip-span,oar.right,.023f);
            return oar.TransformPoint(3.22f,0,0);
        }
    }
}
