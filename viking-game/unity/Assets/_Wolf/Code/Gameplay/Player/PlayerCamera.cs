using Unity.Cinemachine;
using UnityEngine;

namespace Wolf.Player
{
    /// <summary>
    /// Feeds look input into the exploration rig's orbit (tech 5.2) and recentres it behind the player after 3 s
    /// without look input. The orbit must bind in world space (BindingMode.WorldSpace), so its horizontal value is a
    /// world yaw. The lock-on rig takes over by priority while a target is held.
    /// </summary>
    public sealed class PlayerCamera : MonoBehaviour
    {
        public PlayerInputReader Input;
        public CinemachineOrbitalFollow Orbit;
        public CinemachineCamera Explore, LockOn;
        public CinemachineTargetGroup LockGroup;
        public Transform Player;
        public float RecenterAfter = 3f, RecenterRate = 3f;
        public bool InvertY;

        float _idle, _distance;
        readonly System.Collections.Generic.List<Bounds> _rooms = new();
        public void AddRoom(Vector3 centre,Vector3 size) => _rooms.Add(new Bounds(centre,size));
        Transform _lock;

        public void SnapBehind()
        {
            Orbit.HorizontalAxis.Value=Player.eulerAngles.y;
            Explore.PreviousStateIsValid=false;
            _idle=0;
            _distance=0;
        }

        public void SetLockTarget(Transform target)
        {
            if (ReferenceEquals(_lock, target)) return; // not ==: a destroyed lock reads as null and must still be cleared
            if (LockGroup != null)
            {
                if (!ReferenceEquals(_lock, null)) LockGroup.RemoveMember(_lock);
                if (target != null) LockGroup.AddMember(target, 0.7f, 1f);
            }
            _lock = target;
            if (LockOn != null) LockOn.Priority.Value = target != null ? 20 : 0;
        }

        void Start()
        {
            foreach(var rig in new[]{Explore,LockOn})
            {
                if(!rig) continue;
                if(!rig.TryGetComponent(out CinemachineDeoccluder guard))
                    guard=rig.gameObject.AddComponent<CinemachineDeoccluder>();
                guard.IgnoreTag="Player";
                guard.CollideAgainst=Physics.DefaultRaycastLayers;
                guard.MinimumDistanceFromTarget=.08f;
                guard.AvoidObstacles.Enabled=true;
                guard.AvoidObstacles.CameraRadius=.36f;
                guard.AvoidObstacles.MinimumOcclusionTime=0;
                guard.AvoidObstacles.DampingWhenOccluded=0;
                guard.AvoidObstacles.Damping=.19f;
                guard.AvoidObstacles.Strategy=CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward;
            }
        }

        void OnEnable() => CinemachineCore.CameraUpdatedEvent.AddListener(KeepInside);
        void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(KeepInside);
            TightView(false);
        }

        readonly System.Collections.Generic.List<Renderer> _hidden = new();
        void TightView(bool tight)
        {
            if(!tight)
            {
                foreach(var r in _hidden) if(r) r.forceRenderingOff=false;
                _hidden.Clear();
                return;
            }
            if(_hidden.Count>0) return;
            foreach(var r in Player.GetComponentsInChildren<Renderer>(true))
            {
                if(r.forceRenderingOff || !(r is SkinnedMeshRenderer || r is MeshRenderer)) continue;
                _hidden.Add(r);
                r.forceRenderingOff=true;
            }
        }

        readonly RaycastHit[] _obstructions=new RaycastHit[24];
        void KeepInside(CinemachineBrain brain)
        {
            if (!Player || !Orbit || !brain || !brain.enabled ||
                (brain.ActiveVirtualCamera!=Explore && brain.ActiveVirtualCamera!=LockOn)) return;
            var lens=brain.OutputCamera;
            if(!lens) return;
            var eye=lens.transform;
            var from=Explore && Explore.Follow ? Explore.Follow.position : Player.position+Vector3.up*1.2f;
            Vector3 ray=eye.position-from;
            float length=ray.magnitude;
            if (length<.15f) return;
            var dir=ray/length;
            bool indoors=false;
            foreach(var room in _rooms)
                if(room.Contains(from)) { indoors=true; break; }
            if(!indoors) indoors=Physics.Raycast(from,Vector3.up,6,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float clear=Mathf.Min(length,indoors ? 2.18f : _lock ? length : 3.65f);
            // Clear the entire near plane, including wide displays and the corners of the lens.
            float near=lens.nearClipPlane;
            float halfHeight=near*Mathf.Tan(.5f*lens.fieldOfView*Mathf.Deg2Rad);
            float radius=Mathf.Max(.37f,Mathf.Sqrt(near*near+halfHeight*halfHeight*(1+lens.aspect*lens.aspect))+.075f);
            int count=Physics.SphereCastNonAlloc(from,radius,dir,_obstructions,clear,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++)
            {
                var hit=_obstructions[i];
                if(hit.distance<.05f || hit.transform.IsChildOf(Player) || hit.collider is CharacterController) continue;
                clear=Mathf.Min(clear,hit.distance-.025f);
            }
            // Sphere sweeps omit geometry already touching their origin.
            if(Physics.Raycast(from,dir,out var centre,clear,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                && !centre.transform.IsChildOf(Player) && !(centre.collider is CharacterController))
                clear=Mathf.Min(clear,centre.distance-radius);
            clear=Mathf.Max(.06f,clear);
            _distance=_distance<=0 || clear<_distance ? clear : Mathf.MoveTowards(_distance,clear,Time.deltaTime*3.7f);
            if(_distance<length) eye.position=from+dir*_distance;
            // Keep the lens clear of the inside of the cloak when backed into a corner.
            TightView(_distance<(_hidden.Count>0?.97f:.81f));
        }

        void LateUpdate()
        {
            if (_hidden.Count>0 && (!Camera.main || !Camera.main.TryGetComponent<CinemachineBrain>(out var brain) ||
                !brain.enabled || (brain.ActiveVirtualCamera!=Explore && brain.ActiveVirtualCamera!=LockOn))) TightView(false);
            Wolf.Settings.Unity.FocusPuller.Hero = Player;
            if (Orbit == null || Input == null) return;
            Vector2 look = Input.LookDegrees;
            if (look.sqrMagnitude > 0.0001f)
            {
                _idle = 0f;
                Orbit.HorizontalAxis.Value += look.x;
                Orbit.VerticalAxis.Value = Mathf.Clamp(Orbit.VerticalAxis.Value + (InvertY ? look.y : -look.y), Orbit.VerticalAxis.Range.x, Orbit.VerticalAxis.Range.y);
                return;
            }
            _idle += Time.deltaTime;
            if (_idle < RecenterAfter || Player == null) return;
            float behind = Player.eulerAngles.y;
            Orbit.HorizontalAxis.Value = Mathf.LerpAngle(Orbit.HorizontalAxis.Value, behind, 1f - Mathf.Exp(-RecenterRate * Time.deltaTime));
        }
    }
}
