using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using Wolf.Core;

namespace Wolf.Combat
{
    /// <summary>
    /// A fighter, player or not (tech 5.3): health, stamina, shield, Valour, wounds and the action state machine.
    /// Input (PlayerCombat) or the AI calls the Request methods; requests wait up to 0.25 s for the body to be free.
    /// Blows land through <see cref="TakeHit"/>, which asks <see cref="DamageResolver"/> and applies the result to
    /// both fighters. Movement belongs to the TraversalController or the AI's agent; this only moves the body for
    /// a dodge-step or a shove.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(HitDetector), typeof(CombatSounds))]
    public sealed class Combatant : MonoBehaviour
    {
        public Team Team = Team.Enemy;
        public bool Practice;
        public WeaponKind Weapon = WeaponKind.Sword;
        public ArmourKind Armour = ArmourKind.Wool;
        public HelmetKind Helmet = HelmetKind.None;
        public bool HasShield = true;
        public float ShieldMax = 100f;
        [Tooltip("Spare shields on the back; one is swapped in 2 s after a shatter (combat 1.3).")] public int SpareShields = 1;
        [Tooltip("Empty: the weapon's defaults (AttackDef.Default*).")] public AttackDef Light, Heavy, Unblockable, Kick, Bash;
        [Tooltip("Optional: the source that shakes the camera on this fighter's big impacts.")] public CinemachineImpulseSource Impulse;
        [Tooltip("Where lock-on aims; made at chest height if empty.")] public Transform LockPoint;
        [Tooltip("The wound dice's seed; 0 picks one from the instance.")] public int WoundSeed;

        public const float ShieldSwapSeconds = 2f, DodgeDistance = 1.5f, KnockDownSeconds = 1.2f, AimTurnSpeed = 720f;

        public int Health { get; private set; } = CombatTables.MaxHealth;
        public readonly StaminaModel Stamina = new StaminaModel();
        public float ShieldIntegrity { get; private set; }
        public int Valour { get; private set; }
        public readonly List<Wound> Wounds = new List<Wound>(4);
        public Difficulty Difficulty = Difficulty.Warrior;
        public readonly ActionStateMachine Machine = new ActionStateMachine();

        /// <summary>Where attacks turn to during the wind-up (the lock or soft target; the AI's target). May be null.</summary>
        public Transform AimAt { get; set; }
        public AttackDef CurrentAttack { get; private set; }
        public bool CurrentIsRiposte { get; private set; }

        public ActionState State => Machine.State;
        public bool IsDead => Machine.State == ActionState.Dead;
        public bool CanAct => Machine.Free;
        public bool OwnsBody => Machine.OwnsBody;
        public bool Guarding => Machine.Guarding;
        public bool ShieldUp => HasShield && ShieldIntegrity > 0f;
        public bool ShieldHooked => _hookLeft > 0f;
        const float CounterSeconds = .45f;
        Combatant _blocked;
        float _counterLeft;
        public bool CanCounter => _counterLeft>0 && _blocked && !_blocked.IsDead && _blocked.isActiveAndEnabled &&
            Machine.Free && !Stamina.Winded && (_blocked.transform.position-transform.position).sqrMagnitude < 9;
        public float CounterShare => _counterLeft / CounterSeconds;
        public bool RiposteOpen => _riposteLeft > 0f;
        public float RiposteLeft => _riposteLeft;
        /// <summary>Seconds until the current swing can land (0 when not winding up): the AI's cue to parry.</summary>
        public float TimeToActive => Machine.State == ActionState.Windup || Machine.State == ActionState.Riposte ? Machine.Remaining : 0f;
        /// <summary>Walk speed share: Winded is 0.7 (combat 1.2).</summary>
        public float SpeedScale => Stamina.Winded ? 1f - CombatTables.WindedSlow : 1f;
        public bool HasWound(Wound w) => Wounds.Contains(w);

        /// <summary>This fighter was struck: (attacker, result). Kick and bash raise it with zero damage.</summary>
        public event Action<Combatant, HitResult> Hit;
        /// <summary>This fighter's blow reached someone: (victim, result).</summary>
        public event Action<Combatant, HitResult> Dealt;
        /// <summary>This fighter parried: (attacker).</summary>
        public event Action<Combatant> Parried;
        /// <summary>This fighter died: (killer, or null for bleeding out).</summary>
        public event Action<Combatant> Died;
        public event Action ShieldShattered;

        HitDetector _detector;
        CharacterController _cc;
        NavMeshAgent _agent;
        System.Random _dice;
        AttackDef _bufferedCustom;
        Vector3 _dodgeDir, _bufferedDodge, _lastPos;
        float _hookLeft, _riposteLeft, _swapLeft, _freezeLeft, _bleed, _guardUpAt;
        bool _blockHeld, _freshPress, _startShield;

        void Awake()
        {
            _detector = GetComponent<HitDetector>();
            if (_detector.Owner == null) _detector.Owner = this;
            _cc = GetComponent<CharacterController>();
            _agent = GetComponent<NavMeshAgent>();
            _dice = new System.Random(WoundSeed != 0 ? WoundSeed : GetEntityId().GetHashCode());
            ShieldIntegrity = HasShield ? ShieldMax : 0f;
            _startShield = HasShield;
            Stamina.ArmourModifier = CombatTables.StaminaModifier(Armour);
            if (Light == null) Light = AttackDef.DefaultLight(Weapon);
            if (Heavy == null) Heavy = AttackDef.DefaultHeavy(Weapon);
            if (Unblockable == null) Unblockable = AttackDef.DefaultUnblockable(Weapon);
            if (Kick == null) Kick = AttackDef.DefaultKick();
            if (Bash == null) Bash = AttackDef.DefaultBash();
            Difficulty = ReadDifficulty();

            float h = _cc != null ? _cc.height : 1.8f, k = h / 1.8f;
            if (GetComponentInChildren<Hurtbox>() == null)
            {
                Hurtbox.Add(this, HitZone.Legs, 0.45f * k, 0.9f * k, 0.3f * k);
                Hurtbox.Add(this, HitZone.Body, 1.15f * k, 0.8f * k, 0.35f * k);
                Hurtbox.Add(this, HitZone.Head, 1.62f * k, 0.32f * k, 0.16f * k);
            }
            if (LockPoint == null)
            {
                LockPoint = new GameObject("LockPoint").transform;
                LockPoint.SetParent(transform, false);
                LockPoint.localPosition = new Vector3(0f, 1.3f * k, 0f);
            }
            _lastPos = transform.position;
        }

        static Difficulty ReadDifficulty()
        {
            if (!Services.TryGet(out StoryService story) || story.State == null) return Difficulty.Warrior;
            if (!story.State.Context.TryGetValue("difficulty", out var word)) return Difficulty.Warrior;
            try { return CombatTables.ParseDifficulty(word); }
            catch (ArgumentException) { Debug.LogWarning("Unknown difficulty '" + word + "', fighting on Warrior"); return Difficulty.Warrior; }
        }

        void OnEnable() => CombatRoster.Get().All.Add(this);
        void OnDisable() { if (Services.TryGet(out CombatRoster r)) r.All.Remove(this); }

        public bool IsHostileTo(Combatant other) => other != null && other != this && (Team == Team.Enemy) != (other.Team == Team.Enemy);

        // ---- Requests (input and AI) ----

        // A late parry keeps the block's stamina and shield cost. A perfectly timed guard still refunds stamina.
        public bool TryCounter()
        {
            if (!CanCounter || !Stamina.CanAfford(Light.StaminaCost)) return false;
            var target = _blocked;
            _counterLeft = 0;
            target.Stagger(.55f);
            AimAt = target.transform;
            Machine.ClearBuffer();
            StartAttack(Light,true);
            Parried?.Invoke(target);
            return true;
        }

        public void RequestLight() => Machine.Buffer(ActionRequest.Light);
        public void RequestHeavy() => Machine.Buffer(ActionRequest.Heavy);
        /// <summary>Any attack asset (an unblockable, a boss move).</summary>
        public void RequestAttack(AttackDef attack)
        {
            if (attack == null) return;
            _bufferedCustom = attack;
            Machine.Buffer(ActionRequest.Custom);
        }
        public void RequestKick() => Machine.Buffer(ActionRequest.Kick);
        public void RequestBash() => Machine.Buffer(ActionRequest.Bash);
        /// <summary>A 1.5 m step in a world direction (flattened; zero steps back).</summary>
        public void RequestDodge(Vector3 direction)
        {
            _bufferedDodge = direction;
            Machine.Buffer(ActionRequest.Dodge);
        }

        /// <summary>Raises the guard. A fresh press opens the parry window unless <paramref name="parry"/> is false
        /// (the AI's plain block).</summary>
        public void BlockDown(bool parry = true)
        {
            if (!_blockHeld) _freshPress = parry;
            _blockHeld = true;
        }

        /// <summary>Breaks off a swing in any phase and drops what was queued (a surrender, a flight).</summary>
        public void CancelAttack()
        {
            if (IsDead) return;
            bool attacking = Machine.Attacking;
            Interrupt();
            if (attacking) Machine.Enter(ActionState.Idle);
        }

        public void BlockUp()
        {
            _blockHeld = false;
            _freshPress = false;
        }

        /// <summary>Pauses this fighter for a local hit-stop (unscaled seconds).</summary>
        public void Freeze(float seconds) => _freezeLeft = Mathf.Max(_freezeLeft, seconds);

        public void CureWound(Wound w)
        {
            Wounds.Remove(w);
            if (w == Wound.CrackedRibs) Stamina.CrackedRibs = false;
        }

        /// <summary>Back on its feet at a share of full health (checkpoints, the tutorial duel's "Again").</summary>
        /// <summary>Wounds heal, the shield is whole again and every timer is cleared (tech 5.3: checkpoints heal wounds).</summary>
        public void Revive(float healthShare)
        {
            Health = Mathf.Clamp(Mathf.RoundToInt(CombatTables.MaxHealth * healthShare), 1, CombatTables.MaxHealth);
            Interrupt();
            Machine.Revive();
            Wounds.Clear();
            Stamina.CrackedRibs = false;
            Stamina.Tick(CombatTables.WindedSeconds, false); // runs out any Winded time (WindedLeft has no setter)
            Stamina.Restore(Stamina.Max);
            HasShield = _startShield || HasShield;
            ShieldIntegrity = HasShield ? ShieldMax : 0f;
            _hookLeft = _riposteLeft = _swapLeft = _freezeLeft = _bleed = 0f;
            BlockUp();
        }

        // ---- Frame ----

        void Update()
        {
            if (_freezeLeft > 0f)
            {
                _freezeLeft -= Time.unscaledDeltaTime;
                _lastPos = transform.position;
                return;
            }
            float dt = Time.deltaTime;
            if (IsDead) return;

            Stamina.Tick(dt, Machine.Guarding, Machine.Attacking || State==ActionState.Dodging);
            if (_counterLeft > 0) _counterLeft -= dt;
            if (_hookLeft > 0f) _hookLeft -= dt;
            if (_riposteLeft > 0f) _riposteLeft -= dt;
            if (_swapLeft > 0f && (_swapLeft -= dt) <= 0f)
            {
                SpareShields--;
                HasShield = true;
                ShieldIntegrity = ShieldMax;
            }
            if (Wounds.Contains(Wound.Bleeding) && (_bleed += dt) >= 1f)
            {
                _bleed -= 1f;
                Health -= 1;
                if (Health <= 0) { Die(null); return; }
            }

            switch (Machine.State) // before the tick, so the step's last frame still moves
            {
                case ActionState.Dodging: Displace(_dodgeDir * (DodgeDistance / CombatTables.DodgeInvulnerable) * Mathf.Min(dt, Machine.Remaining)); break;
                case ActionState.Windup:
                case ActionState.Riposte: TurnToAim(dt); break;
            }
            if (Machine.Tick(dt)) Advance();

            var request = Machine.TakeBuffered();
            if (request != ActionRequest.None) Execute(request);
            if (Machine.Free) PickFreeState(dt);
            _lastPos = transform.position;
        }

        /// <summary>A timed state ran out: the swing moves on, or the body is free again.</summary>
        void Advance()
        {
            switch (Machine.State)
            {
                case ActionState.Windup:
                case ActionState.Riposte:
                    Machine.Enter(ActionState.Active, CurrentAttack.Active);
                    _detector.Begin(CurrentAttack, CurrentAttack.Cleave > 0 ? CurrentAttack.Cleave : CombatTables.Weapon(Weapon).Cleave);
                    break;
                case ActionState.Active:
                    _detector.End();
                    Machine.Enter(ActionState.Recovery, CurrentAttack.Recovery);
                    break;
                default: // Recovery, Dodging, Staggered, KnockedDown
                    CurrentAttack = null;
                    Machine.Enter(ActionState.Idle);
                    break;
            }
        }

        void Execute(ActionRequest r)
        {
            switch (r)
            {
                case ActionRequest.Light: StartAttack(Light, _riposteLeft > 0f); break;
                case ActionRequest.Heavy: StartAttack(Heavy, false); break;
                case ActionRequest.Custom: StartAttack(_bufferedCustom, false); break;
                case ActionRequest.Kick: StartAttack(Kick, false); break;
                case ActionRequest.Bash: if (ShieldUp) StartAttack(Bash, false); break;
                case ActionRequest.Dodge:
                    int cost = CombatTables.CostDodge * (Wounds.Contains(Wound.LameLeg) ? 2 : 1);
                    if (!Stamina.CanAfford(cost)) return;
                    _counterLeft = 0;
                    Stamina.Spend(cost);
                    _dodgeDir = Flat(_bufferedDodge);
                    if (_dodgeDir.sqrMagnitude < 0.01f) _dodgeDir = -transform.forward;
                    Machine.Enter(ActionState.Dodging, CombatTables.DodgeInvulnerable);
                    break;
            }
        }

        void StartAttack(AttackDef def, bool riposte)
        {
            if (def == null || !Stamina.CanAfford(def.StaminaCost)) return;
            _counterLeft = 0;
            Stamina.Spend(def.StaminaCost);
            CurrentAttack = def;
            CurrentIsRiposte = riposte;
            if (riposte)
            {
                _riposteLeft = 0f;
                Machine.Enter(ActionState.Riposte, def.Windup * 0.5f);
            }
            else Machine.Enter(ActionState.Windup, Team==Team.Enemy ? Mathf.Max(.48f,def.Windup) : def.Windup);
        }

        void PickFreeState(float dt)
        {
            bool canGuard = _blockHeld && !Stamina.Winded && _hookLeft <= 0f && (ShieldUp || CombatTables.Weapon(Weapon).TwoHanded);
            if (canGuard)
            {
                if (!Machine.Guarding)
                {
                    // Only a fresh press gets a parry window; re-raising a held guard after an action does not.
                    _guardUpAt = _freshPress ? Time.time : float.NegativeInfinity;
                    _freshPress = false;
                }
                float window = CombatTables.ParryWindow(Difficulty) * CombatTables.Weapon(Weapon).ParryBonus;
                Machine.SetFree(Time.time - _guardUpAt <= window ? ActionState.Parrying : ActionState.Blocking);
                return;
            }
            if (Stamina.Winded) { Machine.SetFree(ActionState.Winded); return; }
            Vector3 moved = transform.position - _lastPos;
            moved.y = 0f;
            Machine.SetFree(dt > 0f && moved.sqrMagnitude > 0.04f * dt * dt ? ActionState.Moving : ActionState.Idle); // over 0.2 m/s
        }

        void TurnToAim(float dt)
        {
            if (AimAt == null) return;
            Vector3 to = Flat(AimAt.position - transform.position);
            if (to.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), AimTurnSpeed * dt);
        }

        /// <summary>Moves the body by a world offset through whatever moves it (controller, agent or transform).</summary>
        public void Displace(Vector3 delta)
        {
            if (_cc != null && _cc.enabled) _cc.Move(delta);
            else if (_agent != null && _agent.enabled && _agent.isOnNavMesh) _agent.Move(delta);
            else transform.position += delta;
        }

        static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.zero;
        }

        // ---- Blows ----

        /// <summary>Called by the HitDetector when this fighter's swing reaches <paramref name="victim"/>.</summary>
        public void Strike(Combatant victim, HitZone zone)
        {
            var def = CurrentAttack;
            if (def == null || victim == null) return;
            if (def.Shove) { victim.TakeShove(def, this); return; }
            var a = new AttackSnapshot
            {
                Weapon = Weapon, Heavy = def.Heavy, Unblockable = def.Unblockable, Riposte = CurrentIsRiposte,
                Zone = zone, DamageScale = def.DamageScale,
            };
            victim.TakeHit(a, this);
        }

        /// <summary>Resolves a blow on this fighter and applies the result to both sides.</summary>
        public HitResult TakeHit(AttackSnapshot a, Combatant attacker)
        {
            if (IsDead) return default;
            var swing = attacker != null ? attacker.CurrentAttack : null; // read before a parry staggers the attacker
            if (attacker != null) a.AngleFromFront = Vector3.SignedAngle(transform.forward, Flat(attacker.transform.position - transform.position), Vector3.up);
            var d = new DefenceSnapshot
            {
                Blocking = Machine.Guarding,
                BlockHeldFor = Machine.Guarding && Team==Team.Player && Wolf.Core.Services.TryGet(out Wolf.Core.SettingsService cfg) && (cfg.Current.Gameplay.SimpleCombat || cfg.Current.Gameplay.HoldToParry) ? 0f : Machine.Guarding && !float.IsNegativeInfinity(_guardUpAt) ? Time.time - _guardUpAt : -1f,
                HasShield = ShieldUp,
                ShieldIntegrity = ShieldIntegrity,
                Weapon = Weapon, Armour = Armour, Helmet = Helmet,
                Stamina = Stamina.Current,
                Winded = Stamina.Winded,
                PlayerStep = Team == Team.Player && attacker != null,
                Dodging = Machine.State == ActionState.Dodging, // the whole step is the 0.25 s of i-frames
                ShieldHooked = _hookLeft > 0f,
                BrokenShieldArm = Wounds.Contains(Wound.BrokenShieldArm),
            };
            var r = DamageResolver.Resolve(a, d, Difficulty, (float)_dice.NextDouble());

            // Wooden weapons still test timing, guard and stamina, but leave no lasting damage.
            if (Practice && attacker != null && attacker.Practice)
            {
                r.Damage = 0;
                r.Wound = Wound.None;
                r.ShieldDamage = 0;
                r.ShieldShattered = r.FirstBlood = false;
                r.AttackerValour = r.DefenderValour = 0;
            }
            if (r.DefenderStamina != 0f) Stamina.SpendRaw(r.DefenderStamina);
            if (r.ShieldDamage > 0f) ShieldIntegrity = Mathf.Max(0f, ShieldIntegrity - r.ShieldDamage);
            if (r.ShieldShattered)
            {
                ShieldIntegrity = 0f;
                HasShield = false;
                if (SpareShields > 0) _swapLeft = ShieldSwapSeconds;
            }
            if (r.HookSeconds > 0f) _hookLeft = r.HookSeconds;
            if (r.Wound != Wound.None && !Wounds.Contains(r.Wound))
            {
                Wounds.Add(r.Wound);
                if (r.Wound == Wound.CrackedRibs) Stamina.CrackedRibs = true;
            }
            if (Team == Team.Player && r.Outcome != HitOutcome.Dodged)
            {
                _blocked = r.Outcome == HitOutcome.Blocked && !r.ShieldShattered ? attacker : null;
                _counterLeft = _blocked ? CounterSeconds : 0;
            }
            if (r.RiposteOpen) _riposteLeft = CombatTables.RiposteSeconds;
            AddValour(r.DefenderValour);
            if (attacker != null)
            {
                attacker.AddValour(r.AttackerValour);
                if (r.AttackerStaggered) attacker.Stagger(0.6f);
            }
            Health = Mathf.Max(0, Health - r.Damage);
            bool killed = Health <= 0;
            if (r.Damage > 0 && !Practice) Blood(a.Zone,attacker,killed);
            if (!killed && r.DefenderStaggered) Stagger(swing != null ? swing.Stagger : 0.6f);

            Hit?.Invoke(attacker, r);
            if (attacker != null) attacker.Dealt?.Invoke(this, r);
            if (r.Outcome == HitOutcome.Parried) Parried?.Invoke(attacker);
            if (r.ShieldShattered) ShieldShattered?.Invoke();
            Feel(r, a.Heavy, killed, swing != null ? swing.Impulse : 0.5f, attacker);
            if (killed) Die(attacker);
            return r;
        }

        /// <summary>A kick or bash (combat 1.1): a kick floors a fighter who isn't guarding; a bash staggers and breaks a guard.</summary>
        public void TakeShove(AttackDef shove, Combatant attacker)
        {
            if (IsDead || Machine.State == ActionState.Dodging) return; // the step's i-frames cover shoves too
            Vector3 away = attacker != null ? Flat(transform.position - attacker.transform.position) : -transform.forward;
            var r = new HitResult { Outcome = HitOutcome.Hit };
            bool facing = attacker == null
                || Mathf.Abs(Vector3.SignedAngle(transform.forward, -away, Vector3.up)) <= CombatTables.BlockArcDegrees / 2f;
            if (Machine.State == ActionState.KnockedDown) Displace(away * 0.4f); // already down: no re-floor, no chain
            else if (shove.Kind == AttackKind.Kick && Machine.Guarding && facing) Displace(away * 0.4f);
            else
            {
                Interrupt();
                if (shove.Kind == AttackKind.Kick) Machine.Enter(ActionState.KnockedDown, KnockDownSeconds);
                else Stagger(shove.Stagger);
                Displace(away * (shove.Kind == AttackKind.Kick ? 1f : 0.8f));
                r.DefenderStaggered = true;
            }
            Hit?.Invoke(attacker, r);
            if (attacker != null) attacker.Dealt?.Invoke(this, r);
            Impact(0.3f, shove.Impulse, attacker);
        }

        ParticleSystem _blood;
        void Blood(HitZone zone, Combatant by, bool lethal)
        {
            if (!_blood)
            {
                var go = new GameObject("Blood impact");
                go.transform.SetParent(transform,false);
                _blood = go.AddComponent<ParticleSystem>();
                _blood.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = _blood.main;
                main.loop = false;
                main.playOnAwake = false;
                main.maxParticles = 64;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.gravityModifier = 1;
                main.startSize = new ParticleSystem.MinMaxCurve(.018f,.065f);
                main.startLifetime = new ParticleSystem.MinMaxCurve(.16f,.36f);
                var emission = _blood.emission;
                emission.enabled = false;
                var shape = _blood.shape;
                shape.enabled = false;
                var size = _blood.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,.08f));
                var renderer = go.GetComponent<ParticleSystemRenderer>();
                renderer.sharedMaterial = Resources.Load<Material>("HitDroplet");
                renderer.renderMode = ParticleSystemRenderMode.Stretch;
                renderer.velocityScale = .022f;
                renderer.lengthScale = 1.25f;
            }
            var normal = by ? Flat(by.transform.position-transform.position) : transform.forward;
            var at = LockPoint.position + normal*.25f + Vector3.up*(zone==HitZone.Head?.31f:zone==HitZone.Legs?-.74f:-.14f);
            var side = Vector3.Cross(Vector3.up,normal);
            for(int i=0;i<(lethal?26:11);i++)
            {
                float a = i*2.4f;
                _blood.Emit(new ParticleSystem.EmitParams {
                    position = at,
                    velocity = (normal*(.67f+.4f*Mathf.Cos(a)) + side*Mathf.Sin(a) + Vector3.up*(.48f+.6f*Mathf.Sin(3*a)))*(lethal?2.15f:1.35f),
                    startColor = new Color(.52f+.2f*Mathf.Sin(a),.018f,.024f,.96f)
                },1);
            }
        }

        public void Stagger(float seconds)
        {
            if (IsDead) return;
            Interrupt();
            Machine.Enter(ActionState.Staggered, Mathf.Max(0.05f, seconds)); // a 0 s timed state would never end
        }

        void Interrupt()
        {
            _counterLeft = 0;
            _detector.End();
            CurrentAttack = null;
            Machine.ClearBuffer();
        }

        void AddValour(int amount) => Valour = Mathf.Clamp(Valour + amount, 0, CombatTables.MaxValour);

        void Die(Combatant killer)
        {
            Interrupt();
            Health = 0;
            BlockUp();
            Machine.Enter(ActionState.Dead);
            if (killer != null) killer.AddValour(CombatTables.ValourKill);
            Died?.Invoke(killer);
        }

        // ---- Feel: hit-stop and camera impulse (tech 5.3) ----

        void Feel(in HitResult r, bool heavy, bool killed, float impulse, Combatant attacker)
        {
            if (r.Outcome == HitOutcome.Dodged) return;
            float stop, shake;
            if (killed) { stop = 1f; shake = 1f; }
            else if (r.ShieldShattered) { stop = 0.9f; shake = 1f; }
            else if (r.Outcome == HitOutcome.Parried) { stop = 0.8f; shake = 0.6f; }
            else if (r.Outcome == HitOutcome.Hit || r.Outcome == HitOutcome.GuardBroken) { stop = heavy ? 0.8f : 0.35f; shake = heavy ? impulse : 0f; }
            else { stop = heavy ? 0.5f : 0.2f; shake = heavy ? impulse * 0.5f : 0f; } // blocked, hooked
            Impact(stop, shake, attacker);
        }

        void Impact(float stopStrength, float shake, Combatant other)
        {
            if (Services.TryGet(out HitStopService stop))
            {
                float local = stop.Request(stopStrength);
                Freeze(local);
                if (other != null) other.Freeze(local);
                shake *= stop.ShakeScale;
            }
            if (shake <= 0f) return;
            var source = Impulse != null ? Impulse : other != null ? other.Impulse : null;
            if (source != null) source.GenerateImpulseWithForce(shake);
        }
    }
}
