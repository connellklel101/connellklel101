using UnityEngine;
using Wolf.Combat;

namespace Wolf.Player
{
    public enum Gait { Still, Walk, Jog, Sprint, Crouch }

    /// <summary>
    /// Walk, jog, sprint and crouch, camera-relative (tech 5.1). Accelerates to jog in 0.15 s, stops in 0.1 s and
    /// turns in place in under 0.2 s. While locked on, the body faces the target and strafes. Combat and dialogue
    /// switch it off with <see cref="Locked"/> (the mode decides who moves the body).
    /// </summary>
    [RequireComponent(typeof(LocomotionMotor))]
    public sealed class TraversalController : MonoBehaviour
    {
        public LocomotionDef Def;
        public PlayerInputReader Input;
        [Tooltip("Directions are relative to this (the main camera if empty).")] public Transform CameraView;

        LocomotionMotor _motor;
        Vector3 _velocity;
        Combatant _fighter;
        StaminaModel _energy;
        bool _exhausted;
        bool _crouched;

        /// <summary>Set by dialogue and cutscenes.</summary>
        public bool WalkOnly { get; set; }
        public bool Locked { get; set; }
        /// <summary>Combat's own lock (an action owns the body), kept apart so neither undoes the other's.</summary>
        public bool CombatLocked { get; set; }
        /// <summary>Guarding: the body keeps its facing (or faces <see cref="Facing"/>) and steps, never turns its back.</summary>
        public bool KeepFacing { get; set; }
        /// <summary>A lock-on target to face and strafe around; null for free movement.</summary>
        public Transform Facing { get; set; }
        /// <summary>Scales speed (Winded is 0.7, a lame leg, a carried body).</summary>
        public float SpeedScale { get; set; } = 1f;
        /// <summary>Combat's share of speed (Winded 0.7), multiplied with <see cref="SpeedScale"/>.</summary>
        public float CombatSpeed { get; set; } = 1f;
        bool Held => Locked || CombatLocked;

        public Gait Gait { get; private set; }
        public float Speed => new Vector3(_velocity.x, 0f, _velocity.z).magnitude;
        public bool Crouched => _crouched;
        public float SprintShare => _energy?.Share ?? 1f;

        void Awake()
        {
            _motor = GetComponent<LocomotionMotor>();
            if (Def == null) Def = ScriptableObject.CreateInstance<LocomotionDef>();
            _fighter = GetComponent<Combatant>();
            _energy = _fighter ? _fighter.Stamina : new StaminaModel();
            _motor.Gravity = Def.Gravity;
            _motor.Resize(Def.Height, Def.Radius);
        }

        Transform companion;
        float side;
        void Follow(ref Vector3 wish)
        {
            if(!Input || !Input.Live || Held || wish.sqrMagnitude>.01f || !Wolf.Core.Services.TryGet(out Wolf.Core.GameModeService modes) ||
               modes.Current!=Wolf.Core.GameMode.Explore)
            {companion=null;return;}
            if(Input.Actions.FindAction("Gameplay/Follow")?.WasPressedThisFrame()==true)
            {
                if(companion){companion=null;return;}
                float best=12;
                foreach(var actor in FindObjectsByType<UlfrPose>())
                {
                    if(!actor.Companion || actor.transform.IsChildOf(transform))continue;
                    var fighter=actor.GetComponentInParent<Combatant>();
                    if(fighter && (fighter.Team==Team.Enemy || fighter.IsDead))continue;
                    float distance=Vector3.Distance(actor.transform.position,transform.position);
                    if(distance>=best)continue;
                    companion=actor.transform;
                    best=distance;
                }
                if(companion)side=Vector3.Dot(transform.position-companion.position,companion.right)<0?-1:1;
                Wolf.Core.Services.Events.Raise(new Wolf.Core.ObjectiveNote(companion?"Walking together • Move to stop":"No companion within 12 m"));
            }
            if(!companion)return;
            var offset=companion.position+companion.right*side*1.2f-companion.forward*.45f-transform.position;
            offset.y=0;
            if(!companion.gameObject.activeInHierarchy || offset.magnitude>16 ||
               Physics.SphereCast(transform.position+Vector3.up,.28f,offset.normalized,out _,Mathf.Min(.65f,offset.magnitude),~0,QueryTriggerInteraction.Ignore))
            {companion=null;return;}
            if(offset.magnitude>.32f)wish=offset.normalized*(offset.magnitude>2.4f?.92f:.35f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector2 stick = Input != null && !Held ? Input.Move : Vector2.zero;
            if (Input != null && !Held && !WalkOnly && Input.CrouchPressed) SetCrouch(!_crouched);

            Vector3 wish = ToWorld(stick);
            Follow(ref wish);
            float tilt = companion ? Mathf.Clamp01(wish.magnitude) : Mathf.Clamp01(stick.magnitude);
            Gait = PickGait(tilt);
            float top = TopSpeed(Gait) * SpeedScale * CombatSpeed;
            Vector3 target = tilt > 0.01f ? wish.normalized * top * (Gait == Gait.Walk ? 1f : Mathf.Max(tilt, 0.6f)) : Vector3.zero;

            float rate = target.sqrMagnitude > _velocity.sqrMagnitude
                ? Def.Jog / Mathf.Max(0.01f, Def.AccelerateTime)
                : Def.Jog / Mathf.Max(0.01f, Def.DecelerateTime);
            _velocity = Vector3.MoveTowards(_velocity, target, rate * dt);
            Turn(wish, dt);
            Vector3 start = transform.position;
            _motor.Move(_velocity, dt);
            Vector3 moved = transform.position-start;
            moved.y=0;
            UpdateSprint(dt, moved.magnitude, tilt);
        }

        Gait PickGait(float tilt)
        {
            if (tilt < 0.01f) return Gait.Still;
            if (WalkOnly || (companion && tilt<.5f)) return Gait.Walk;
            if (_crouched) return Gait.Crouch;
            bool walk = tilt < Def.WalkTilt || (Input != null && Input.WalkHeld);
            if (walk) return Gait.Walk;
            bool canSprint = Facing == null && !KeepFacing && !_exhausted && !_energy.Winded && _energy.Current>0;
            return Input != null && Input.SprintHeld && canSprint ? Gait.Sprint : Gait.Jog;
        }

        float TopSpeed(Gait g)
        {
            switch (g)
            {
                case Gait.Walk: return Def.Walk;
                case Gait.Sprint: return Def.Sprint;
                case Gait.Crouch: return Def.Crouch;
                case Gait.Still: return 0f;
                default: return Def.Jog;
            }
        }

        void UpdateSprint(float dt, float distance, float tilt)
        {
            if (!_fighter || !_fighter.isActiveAndEnabled) _energy.Tick(dt,false);
            // Compare with jogging at the same stick tilt. Pressing against a wall costs nothing.
            float jogDistance=Def.Jog*SpeedScale*CombatSpeed*Mathf.Max(.6f,tilt)*dt;
            if (Def.SprintLimited && Gait == Gait.Sprint && dt>0 && distance>jogDistance)
                _energy.SpendRaw(dt * _energy.Max / Mathf.Max(1,Def.SprintSeconds));
            if (_energy.Current <= 0) _exhausted = true;
            else if (_energy.Share >= .25f) _exhausted = false;
        }

        void Turn(Vector3 wish, float dt)
        {
            Vector3 face = wish;
            if (Facing != null)
            {
                face = Facing.position - transform.position;
                face.y = 0f;
            }
            else if (KeepFacing) return;
            if (face.sqrMagnitude < 0.0001f) return;
            var want = Quaternion.LookRotation(face.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, Def.TurnSpeed * dt);
        }

        Vector3 ToWorld(Vector2 stick)
        {
            var view = CameraView != null ? CameraView : (Camera.main != null ? Camera.main.transform : null);
            Vector3 fwd = view != null ? view.forward : Vector3.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 0.0001f) fwd = transform.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            return fwd * stick.y + right * stick.x;
        }

        public void SetCrouch(bool on)
        {
            if (on == _crouched) return;
            if (!on && Physics.SphereCast(transform.position + Vector3.up * Def.CrouchHeight * 0.5f, Def.Radius * 0.9f, Vector3.up, out _,
                    Def.Height - Def.CrouchHeight * 0.5f, ~0, QueryTriggerInteraction.Ignore))
                return; // no room to stand
            _crouched = on;
            _motor.Resize(on ? Def.CrouchHeight : Def.Height, Def.Radius);
        }

        /// <summary>Stops dead (a hit reaction, the start of dialogue).</summary>
        public void Halt() => _velocity = Vector3.zero;
    }
}
