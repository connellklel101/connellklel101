using UnityEngine;
using UnityEngine.AI;
using Wolf.Combat;
using Wolf.Core;
using Wolf.Player;

namespace Wolf.AI
{
    public enum BrainState { Idle, Engage, Circle, Attack, Recover, Flee, Surrender, Dead }

    /// <summary>
    /// An enemy's mind (tech 5.4): a small state machine over its <see cref="Combatant"/>. Idle until it sees (a
    /// 120 degree, 15 m cone with a line of sight) or hears (a fight within 10 m) a foe, or is told by
    /// <see cref="Alert"/>. Engage closes to circling distance; Circle strafes round the target at 3-5 m, facing it,
    /// pausing and drifting behind the target when others circle too; with an attack token it steps in and swings
    /// (Attack), then backs off (Recover) and hands the token back. It guards, parries or side-steps the target's
    /// swings by its archetype's chance per difficulty, 0.15-0.35 s after the wind-up starts. Morale (the director)
    /// can make it Flee or Surrender: a surrendered man drops his weapon and kneels; striking him kills him.
    /// Moves through the LocomotionMotor; on a baked NavMesh it follows a path, otherwise it walks straight and
    /// side-steps obstacles found by a sphere cast.
    /// </summary>
    [DefaultExecutionOrder(-45)] // before the Combatant (-40), so its guard and requests take effect this frame
    [RequireComponent(typeof(Combatant), typeof(LocomotionMotor))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        enum Plan { None, Block, Parry, Dodge }

        public EnemyArchetype Archetype;
        [Tooltip("Lowered to kneel on surrender, toppled on death (the placeholder's body). Optional.")] public Transform Visual;
        public float ThinkSeconds = 0.2f, TurnSpeed = 540f, FleeDistance = 25f, FleeSeconds = 12f, AttackTimeout = 3f;

        public Combatant Self { get; private set; }
        public Combatant Target { get; private set; }
        public BrainState State { get; private set; }
        /// <summary>Ignores what it sees and hears (a fight that ended, a yielded holmgang). <see cref="Alert"/> clears it.</summary>
        public bool Passive { get; set; }
        /// <summary>Ran (or walked) far enough away and was put away (the object is inactive).</summary>
        public bool Fled { get; private set; }
        /// <summary>Surrendered and was let go.</summary>
        public bool Spared { get; private set; }
        /// <summary>No longer fighting: dead, running or kneeling.</summary>
        public bool Out => State == BrainState.Dead || State == BrainState.Flee || State == BrainState.Surrender;
        public bool HoldsToken => _tokens != null && _tokens.Holds(_id);

        LocomotionMotor _motor;
        AttackTokens _tokens;
        NavMeshPath _path;
        readonly Vector3[] _corners = new Vector3[8];
        Vector3 _next, _fleeFrom, _visualPos;
        Quaternion _visualRot;
        AttackDef _chosen;
        Combatant _executeBy;
        Plan _plan;
        int _id;
        float _think, _stateTime, _nextAttackAt, _pauseLeft, _strafe = 1f, _detour, _reactAt, _requestAt;
        bool _swingStarted, _requested, _sawWindup, _guarding, _walkOff, _hasPath, _execute;

        void Awake()
        {
            Self = GetComponent<Combatant>();
            _motor = GetComponent<LocomotionMotor>();
            if (Archetype == null) Archetype = ScriptableObject.CreateInstance<EnemyArchetype>();
            _id = GetEntityId().GetHashCode();
            _path = new NavMeshPath();
            _think = Random.value * ThinkSeconds; // spreads the thinking of a wave over frames
            if (Visual != null) { _visualPos = Visual.localPosition; _visualRot = Visual.localRotation; }
        }

        void OnEnable() => Self.Hit += OnHit;

        void OnDisable()
        {
            Self.Hit -= OnHit;
            ReleaseToken();
            Guard(false);
        }

        // ---- Orders (the director, the Saga) ----

        /// <summary>Fights <paramref name="target"/> now (spawned by an encounter, struck, called by a shout).</summary>
        public void Alert(Combatant target)
        {
            if (target == null || target.IsDead || Self.IsDead || Out) return;
            Passive = false;
            Target = target;
            Self.AimAt = target.transform;
            if (State != BrainState.Idle) return;
            _nextAttackAt = Time.time + Random.Range(0.3f, 1.2f); // a wave never charges in step
            Enter(BrainState.Engage);
        }

        /// <summary>Stops fighting; <paramref name="passive"/> also stops it noticing anyone until alerted again.</summary>
        public void StandDown(bool passive)
        {
            Passive = passive;
            Target = null;
            Self.AimAt = null;
            _plan = Plan.None;
            Guard(false);
            if (!Out) Enter(BrainState.Idle);
        }

        public void Flee()
        {
            if (Self.IsDead || State == BrainState.Surrender || State == BrainState.Flee) return;
            Self.CancelAttack(); // a man who breaks mid-swing doesn't finish the blow
            _walkOff = false;
            Enter(BrainState.Flee);
        }

        /// <summary>Drops the weapon and kneels (combat 1.8). The director decides what follows.</summary>
        public void Surrender()
        {
            if (Self.IsDead || State == BrainState.Surrender) return;
            Guard(false);
            Self.CancelAttack(); // before the blade is dropped: the swing's sweep rides it
            Self.AimAt = null;
            Enter(BrainState.Surrender);
            DropWeapon();
            Pose(new Vector3(0f, -0.45f, 0f), Quaternion.Euler(12f, 0f, 0f));
        }

        /// <summary>Spared: he gets up and walks away.</summary>
        public void LetGo()
        {
            if (Self.IsDead || State != BrainState.Surrender) return;
            Spared = true;
            _walkOff = true;
            Pose(Vector3.zero, Quaternion.identity);
            Enter(BrainState.Flee);
        }

        /// <summary>Kills a surrendered man (the Saga's choice, or a blow struck at him).</summary>
        public void Execute(Combatant by)
        {
            if (State != BrainState.Surrender || Self.IsDead) return;
            _execute = true;
            _executeBy = by;
        }

        void OnHit(Combatant attacker, HitResult r)
        {
            if (attacker == null || !Self.IsHostileTo(attacker)) return;
            if (State == BrainState.Surrender) Execute(attacker); // killed on the next frame, outside the blow's own events
            else if (State == BrainState.Idle && !Passive) Alert(attacker);
        }

        // ---- Frame ----

        void Update()
        {
            if (Self.IsDead)
            {
                if (State != BrainState.Dead) Die();
                return;
            }
            if (State == BrainState.Dead) Revived();
            if (_execute) { Kill(); return; }

            float dt = Time.deltaTime;
            _stateTime += dt;
            bool think = (_think -= dt) <= 0f;
            if (think) _think = ThinkSeconds;

            Vector3 want = Vector3.zero;
            switch (State)
            {
                case BrainState.Idle: if (think && !Passive) Perceive(); break;
                case BrainState.Flee: want = FleeStep(); break;
                case BrainState.Surrender: break;
                default: want = Fight(think); break;
            }
            if (Fled) return; // put away this frame

            if (Self.OwnsBody || State == BrainState.Surrender) want = Vector3.zero;
            else if (want.sqrMagnitude > 0.0001f)
            {
                if (think) _detour = FindDetour(want);
                want = Quaternion.Euler(0f, _detour, 0f) * want * Self.SpeedScale;
            }
            _motor.Move(want, dt);
            Face(want, dt);
        }

        void Enter(BrainState s)
        {
            // Recover keeps the token (tech 5.4: released after Recover); Circle hands it back once it isn't ready.
            if (s != BrainState.Attack && s != BrainState.Circle && s != BrainState.Recover) ReleaseToken();
            if (s != BrainState.Attack) _swingStarted = _requested = false;
            if (s == BrainState.Flee)
            {
                _fleeFrom = Target != null ? Target.transform.position : transform.position - transform.forward;
                _plan = Plan.None;
                Guard(false);
            }
            State = s;
            _stateTime = 0f;
        }

        // ---- Fighting ----

        Vector3 Fight(bool think)
        {
            if (Target == null || Target.IsDead || !Target.isActiveAndEnabled)
            {
                StandDown(false);
                return Vector3.zero;
            }
            Vector3 to = Target.transform.position - transform.position;
            to.y = 0f;
            float dist = to.magnitude;
            Vector3 dir = dist > 0.001f ? to / dist : transform.forward;
            React(dist);

            var a = Archetype;
            switch (State)
            {
                case BrainState.Engage:
                    if (dist <= a.CircleDistance + 0.5f) { Enter(BrainState.Circle); return Vector3.zero; }
                    return Steer(Target.transform.position, dir, think) * a.ApproachSpeed;
                case BrainState.Circle:
                    return Circle(dist, dir, think);
                case BrainState.Attack:
                    return Attack(dist, dir, think);
                case BrainState.Recover:
                    if (dist >= a.CircleDistance - 0.3f || _stateTime > 1.5f) { Enter(BrainState.Circle); return Vector3.zero; }
                    return -dir * a.CircleSpeed;
            }
            return Vector3.zero;
        }

        Vector3 Circle(float dist, Vector3 dir, bool think)
        {
            var a = Archetype;
            if (dist > a.CircleDistance + 3f) { Enter(BrainState.Engage); return Vector3.zero; }
            bool shaken = Self.Stamina.Winded || Self.ShieldHooked;
            if (think)
            {
                bool ready = !shaken && Self.CanAct && Time.time >= _nextAttackAt && Self.Stamina.Share > 0.3f;
                if (ready && TakeToken())
                {
                    _chosen = PickAttack();
                    Enter(BrainState.Attack);
                    return Vector3.zero;
                }
                if (!ready) ReleaseToken(); // leave the queue while not ready, so the next fighter can go
                PlanStrafe(dir);
            }
            // Winded or hooked: hang back a step further while it passes.
            float radius = shaken ? a.CircleDistance + 1.5f : a.CircleDistance;
            Vector3 move = dir * Mathf.Clamp(dist - radius, -1f, 1f);
            if (_pauseLeft > 0f) _pauseLeft -= Time.deltaTime;
            else move += Vector3.Cross(Vector3.up, -dir) * (_strafe * 0.8f); // along the circle; + turns the bearing clockwise
            return move * a.CircleSpeed;
        }

        /// <summary>Picks the way round: towards the target's back when others circle too (flanking), else idle drift.</summary>
        void PlanStrafe(Vector3 dir)
        {
            float reach = Archetype.CircleDistance + 2f;
            Vector3 centre = Target.transform.position;
            int others = 0, rank = 0;
            bool seenSelf = false;
            foreach (var c in CombatRoster.Get().All)
            {
                if (c == Self) { seenSelf = true; continue; }
                if (c.IsDead || !c.IsHostileTo(Target)) continue;
                Vector3 d = c.transform.position - centre;
                d.y = 0f;
                if (d.sqrMagnitude > reach * reach) continue;
                others++;
                if (!seenSelf) rank++;
            }

            if (others > 0)
            {
                // Spread the circlers over the target's back, 55 degrees apart.
                Vector3 back = -Target.transform.forward;
                float desired = Yaw(back) + (rank - others * 0.5f) * 55f;
                float delta = Mathf.DeltaAngle(Yaw(-dir), desired);
                _strafe = Mathf.Abs(delta) < 15f ? 0f : Mathf.Sign(delta);
                return;
            }
            // Alone: the "waiting" look of act1 3: drift, change sides, stop and watch.
            if (_strafe == 0f) _strafe = 1f;
            if (Random.value < 0.12f) _strafe = -_strafe;
            if (_pauseLeft <= 0f && Random.value < 0.1f) _pauseLeft = Random.Range(0.5f, 1.2f);
        }

        Vector3 Attack(float dist, Vector3 dir, bool think)
        {
            if (Self.Machine.Attacking) { _swingStarted = true; return Vector3.zero; }
            if (_swingStarted || Self.State == ActionState.Staggered || Self.State == ActionState.KnockedDown)
            {
                _nextAttackAt = Time.time + Archetype.Breather * Random.Range(0.8f, 1.2f);
                Enter(BrainState.Recover);
                return Vector3.zero;
            }
            if (_stateTime > AttackTimeout || _chosen == null)
            {
                _nextAttackAt = Time.time + 0.5f;
                ReleaseToken();
                Enter(BrainState.Circle);
                return Vector3.zero;
            }
            float stop = Mathf.Max(0.9f, _chosen.Reach * 0.8f);
            if (dist > stop) return Steer(Target.transform.position, dir, think) * Archetype.ApproachSpeed;
            if (_requested && _stateTime - _requestAt > ActionStateMachine.BufferSeconds + 0.1f) _requested = false; // the buffer dropped it: ask again
            if (!_requested && Self.CanAct)
            {
                Guard(false);
                Self.RequestAttack(_chosen);
                _requested = true;
                _requestAt = _stateTime;
            }
            return Vector3.zero;
        }

        AttackDef PickAttack()
        {
            var list = Archetype.Attacks;
            bool guarded = Target.Guarding;
            if (list == null || list.Length == 0)
                return (guarded && Random.value < 0.6f) || Random.value < Archetype.Aggression * 0.3f ? Self.Heavy : Self.Light;
            int start = Random.Range(0, list.Length);
            if (guarded && Random.value < 0.6f) // a guard invites the guard-breakers: heavy, unblockable, kick
                for (int i = 0; i < list.Length; i++)
                {
                    var a = list[(start + i) % list.Length];
                    if (a != null && (a.Heavy || a.Kind == AttackKind.Kick)) return a;
                }
            for (int i = 0; i < list.Length; i++)
                if (list[(start + i) % list.Length] != null) return list[(start + i) % list.Length];
            return Self.Light;
        }

        /// <summary>Answers the target's wind-up: plans a guard, a parry or a side-step, then acts after a human delay.</summary>
        void React(float dist)
        {
            var t = Target;
            bool winding = t.State == ActionState.Windup || t.State == ActionState.Riposte;
            if (!winding && t.State != ActionState.Active)
            {
                _sawWindup = false;
                _plan = Plan.None;
                Guard(false);
                return;
            }
            if (winding && !_sawWindup)
            {
                _sawWindup = true;
                _plan = Plan.None;
                var swing = t.CurrentAttack;
                if (swing == null || Self.Machine.Attacking) return;
                Vector3 from = transform.position - t.transform.position;
                from.y = 0f;
                bool aimed = t.AimAt == transform || (dist <= swing.Reach + 1f && Vector3.Dot(t.transform.forward, from.normalized) > 0.6f);
                if (!aimed) return;
                float parry = EnemyArchetype.ByDifficulty(Archetype.ParryChance, Self.Difficulty);
                float block = EnemyArchetype.ByDifficulty(Archetype.BlockChance, Self.Difficulty);
                float roll = Random.value;
                if (roll >= parry + block) return;
                bool canGuard = Self.ShieldUp || CombatTables.Weapon(Self.Weapon).TwoHanded;
                _plan = swing.Unblockable || !canGuard ? Plan.Dodge : roll < parry ? Plan.Parry : Plan.Block;
                _reactAt = Time.time + Random.Range(0.15f, 0.35f);
            }
            if (_plan == Plan.None || Time.time < _reactAt || Self.Machine.Attacking) return;
            switch (_plan)
            {
                case Plan.Block:
                    Guard(true, parry: false); // a plain block: no parry window, or every block would parry
                    _plan = Plan.None;
                    break;
                case Plan.Parry:
                    // Raise the guard just before the blow lands, so the parry window is still open when it does.
                    float window = CombatTables.ParryWindow(Self.Difficulty) * CombatTables.Weapon(Self.Weapon).ParryBonus;
                    if (t.TimeToActive <= window * 0.3f) { Guard(true); _plan = Plan.None; }
                    break;
                case Plan.Dodge:
                    Vector3 away = transform.position - t.transform.position;
                    away.y = 0f;
                    away = away.sqrMagnitude > 0.0001f ? away.normalized : -transform.forward;
                    bool unblockable = t.CurrentAttack != null && t.CurrentAttack.Unblockable;
                    Vector3 side = Vector3.Cross(Vector3.up, away) * (Random.value < 0.5f ? 1f : -1f);
                    Self.RequestDodge(unblockable ? away : side + away * 0.5f); // out of an unblockable's reach, else aside
                    _plan = Plan.None;
                    break;
            }
        }

        void Guard(bool on, bool parry = true)
        {
            if (on == _guarding || Self == null) return;
            _guarding = on;
            if (on) Self.BlockDown(parry); else Self.BlockUp();
        }

        bool TakeToken()
        {
            if (_tokens == null && !Services.TryGet(out _tokens)) Services.Register(_tokens = new AttackTokens(Self.Difficulty));
            return _tokens.Request(_id);
        }

        void ReleaseToken()
        {
            if (_tokens == null) return;
            _tokens.Release(_id);
            _tokens = null; // the next ask fetches the current encounter's tokens
        }

        // ---- Senses ----

        void Perceive()
        {
            var a = Archetype;
            Vector3 me = transform.position;
            Combatant best = null, nearest = null;
            float bestD = float.MaxValue, nearestD = float.MaxValue;
            bool noise = false;
            foreach (var c in CombatRoster.Get().All)
            {
                if (c == Self || c.IsDead || !c.isActiveAndEnabled) continue;
                Vector3 v = c.transform.position - me;
                v.y = 0f;
                float d = v.magnitude;
                bool loud = d <= a.HearingRange && (c.Machine.Attacking || c.State == ActionState.Dodging);
                if (loud) noise = true; // anyone's fight, friend or foe
                if (!Self.IsHostileTo(c) || d > a.SightRange) continue;
                if (d < nearestD) { nearest = c; nearestD = d; }
                bool seen = Vector3.Angle(transform.forward, v) <= a.SightAngle * 0.5f && InSight(c);
                if ((loud || seen) && d < bestD) { best = c; bestD = d; }
            }
            if (best == null && noise) best = nearest; // heard a fight: turns on the nearest foe
            if (best != null) Alert(best);
        }

        bool InSight(Combatant c)
        {
            Vector3 eye = transform.position + Vector3.up * 1.6f;
            Vector3 aim = c.LockPoint != null ? c.LockPoint.position : c.transform.position + Vector3.up * 1.3f;
            Vector3 v = aim - eye;
            if (!Physics.Raycast(eye, v, out var hit, v.magnitude, ~0, QueryTriggerInteraction.Ignore)) return true;
            return hit.collider.transform.IsChildOf(c.transform);
        }

        // ---- Moving ----

        Vector3 FleeStep()
        {
            Vector3 away = transform.position - _fleeFrom;
            away.y = 0f;
            float limit = _walkOff ? FleeSeconds * 2f : FleeSeconds;
            if (away.sqrMagnitude >= FleeDistance * FleeDistance || _stateTime >= limit)
            {
                Fled = true;
                gameObject.SetActive(false);
                return Vector3.zero;
            }
            away = away.sqrMagnitude > 0.01f ? away.normalized : transform.forward;
            return away * (_walkOff ? Archetype.CircleSpeed : Archetype.FleeSpeed);
        }

        /// <summary>A unit direction towards <paramref name="goal"/>: along a NavMesh path when one is baked here, else straight.</summary>
        Vector3 Steer(Vector3 goal, Vector3 straight, bool think)
        {
            if (think) _hasPath = PathTo(goal);
            if (!_hasPath) return straight;
            Vector3 to = _next - transform.position;
            to.y = 0f;
            return to.sqrMagnitude > 0.04f ? to.normalized : straight;
        }

        bool PathTo(Vector3 goal)
        {
            if (!NavMesh.SamplePosition(transform.position, out var hit, 1f, NavMesh.AllAreas)) return false;
            if (!NavMesh.CalculatePath(hit.position, goal, NavMesh.AllAreas, _path)) return false;
            int n = _path.GetCornersNonAlloc(_corners);
            if (n < 2) return false;
            _next = _corners[1];
            return true;
        }

        /// <summary>Degrees to turn the wanted move so a sphere cast 1.5 m ahead is clear (0, then +-35, +-70, +-105).</summary>
        float FindDetour(Vector3 want)
        {
            Vector3 dir = want.normalized, origin = transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < 7; i++)
            {
                float angle = (i + 1) / 2 * 35f * (i % 2 == 1 ? 1f : -1f);
                Vector3 d = Quaternion.Euler(0f, angle, 0f) * dir;
                if (!Physics.SphereCast(origin, 0.3f, d, out var hit, 1.5f, ~0, QueryTriggerInteraction.Ignore)) return angle;
                if (Target != null && hit.collider.transform.IsChildOf(Target.transform)) return angle; // the foe is not in the way
            }
            return 0f;
        }

        void Face(Vector3 want, float dt)
        {
            if (Self.OwnsBody) return; // the Combatant turns its own wind-ups
            Vector3 look = Target != null && !Out ? Target.transform.position - transform.position : want;
            look.y = 0f;
            if (look.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(look), TurnSpeed * dt);
        }

        static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

        // ---- Endings ----

        void Kill()
        {
            _execute = false;
            var by = _executeBy;
            _executeBy = null;
            var blow = new AttackSnapshot
            {
                Weapon = by != null ? by.Weapon : WeaponKind.Seax, Heavy = true, Unblockable = true, Zone = HitZone.Body, DamageScale = 100f,
            };
            Self.TakeHit(blow, null); // no attacker: no second hit-stop or Valour for striking a kneeling man
        }

        void Die()
        {
            _plan = Plan.None;
            _guarding = false;
            Enter(BrainState.Dead);
            Pose(Vector3.zero, Quaternion.Euler(-80f, 0f, 0f));
            if (_motor.Body != null) _motor.Body.enabled = false; // the fallen don't block the living
        }

        /// <summary>The Combatant was revived (a duel's "Again"): back on its feet, idle until alerted.</summary>
        void Revived()
        {
            _execute = false;
            Pose(Vector3.zero, Quaternion.identity);
            if (_motor.Body != null) _motor.Body.enabled = true;
            Enter(BrainState.Idle);
        }

        void DropWeapon()
        {
            if (!TryGetComponent(out WeaponSwing swing)) return;
            swing.enabled = false;
            var pivot = swing.Pivot;
            if (pivot == null) return;
            pivot.SetParent(null, true);
            if (swing.Blade != null && !swing.Blade.TryGetComponent<Collider>(out _)) swing.Blade.gameObject.AddComponent<BoxCollider>();
            if (!pivot.TryGetComponent<Rigidbody>(out _)) pivot.gameObject.AddComponent<Rigidbody>();
        }

        void Pose(Vector3 offset, Quaternion tilt)
        {
            if (Visual == null) return;
            Visual.localPosition = _visualPos + offset;
            Visual.localRotation = _visualRot * tilt;
        }
    }
}
