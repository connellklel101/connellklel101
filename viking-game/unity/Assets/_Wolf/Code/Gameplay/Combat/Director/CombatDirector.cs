using System;
using System.Collections.Generic;
using UnityEngine;
using Wolf.AI;
using Wolf.Core;
using Wolf.Story;

namespace Wolf.Combat
{
    /// <summary>
    /// Runs one <see cref="EncounterDef"/> at a time (tech 5.3-5.4, act1 3, combat 1.8): owns the attack tokens (in
    /// Services while it runs, sized by the player's difficulty), spawns each wave at its named points (a primitive
    /// placeholder when the archetype has no prefab), breaks morale when the leader or half a wave falls, settles
    /// surrendered men (left alone 10 s: spared; struck: killed; each applies its story effects once), and raises
    /// EncounterStarted / EncounterEnded ("win", "lose" or "yield") on the bus. Between waves it raises
    /// <see cref="WaveCleared"/> and CheckpointReached ("id.waveN"), the checkpoint hook.
    /// </summary>
    public sealed class CombatDirector : MonoBehaviour
    {
        public EncounterDef Encounter;
        [Tooltip("Begins Encounter on Start.")] public bool BeginOnStart;
        [Tooltip("The player's fighter; the first Player-team combatant if empty.")] public Combatant Player;
        [Tooltip("Spawn points are looked for by name under this first, then anywhere in the scene.")] public Transform SpawnRoot;

        public bool IsRunning { get; private set; }
        /// <summary>"win", "lose" or "yield" once it has ended; null before.</summary>
        public string Result { get; private set; }
        public EncounterDef Current { get; private set; }
        /// <summary>The wave on the field (0-based).</summary>
        public int Wave { get; private set; } = -1;
        public Difficulty Difficulty { get; private set; } = Difficulty.Warrior;
        public AttackTokens Tokens { get; private set; }
        public IReadOnlyList<EnemyBrain> Enemies => _enemies;

        /// <summary>A wave was beaten and another follows (the checkpoint hook): the next wave's index.</summary>
        public event Action<int> WaveCleared;
        /// <summary>A man knelt; he is spared after SpareSeconds unless struck, or <see cref="ResolveSurrendered"/> decides.</summary>
        public event Action<EnemyBrain> Surrendered;
        public event Action<string> Ended;

        sealed class Foe
        {
            public EnemyBrain Brain;
            public int Wave;
            public bool Leader, Decided, Kneeling, Settled;
            public float KneltAt;
        }

        readonly List<Foe> _foes = new List<Foe>(16);
        readonly List<EnemyBrain> _enemies = new List<EnemyBrain>(16);
        Transform _holder;
        Effects _spare, _kill;
        string _checkpoint;
        float _elapsed, _waveDelay;
        bool _broken, _spareApplied, _killApplied;

        void Start()
        {
            if (BeginOnStart && Encounter != null) Begin(Encounter);
        }

        public void Begin(EncounterDef def)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));
            if (IsRunning) { Debug.LogWarning("CombatDirector: '" + Current.Id + "' is still running; '" + def.Id + "' was not begun", this); return; }

            ResolveSurrendered(true, applyEffects: false); // kneeling men from a past fight walk off
            _foes.Clear();
            _enemies.Clear();
            Current = def;
            Result = null;
            IsRunning = true;
            _elapsed = _waveDelay = 0f;
            _checkpoint = null;
            _spareApplied = _killApplied = false;

            if (Player == null) Player = FindPlayer();
            if (Player == null) Debug.LogWarning("CombatDirector: no player combatant; '" + def.Id + "' cannot be lost", this);
            Difficulty = Player != null ? Player.Difficulty : Difficulty.Warrior;
            Tokens = new AttackTokens(Difficulty);
            Services.Register(Tokens);
            _spare = ParseEffects(def.SpareEffects, def);
            _kill = ParseEffects(def.KillSurrenderedEffects, def);
            if (Player != null)
            {
                Player.Hit += OnPlayerHit;
                Player.Dealt += OnPlayerDealt;
            }

            Services.Events.Raise(new EncounterStarted(def.Id, def.KindWord));
            SpawnWave(0);
        }

        /// <summary>The player gives up (a holmgang yielded, or the fail-safe "accept the outcome").</summary>
        public void Yield() => End("yield");

        /// <summary>Ends the fight now with a result label (win, lose, yield, or another the Saga lists).</summary>
        public void End(string result)
        {
            if (!IsRunning) return;
            IsRunning = false;
            Result = result;
            Cleanup();
            // A won holmgang's opponent stays for the Saga's kill, spare or ransom choice (tech 5.3); a beaten band runs.
            bool won = result == "win" && Current.Kind != EncounterKind.Holmgang;
            foreach (var f in _foes)
            {
                if (f.Brain == null || f.Brain.Self.IsDead || f.Brain.Out) continue;
                if (won) f.Brain.Flee();
                else f.Brain.StandDown(true);
            }
            Services.Events.Raise(new EncounterEnded(Current.Id, Current.KindWord, result));
            Ended?.Invoke(result);
        }

        /// <summary>The Saga's choice for every man still kneeling: spare (they walk off) or kill.</summary>
        public void ResolveSurrendered(bool spare) => ResolveSurrendered(spare, true);

        void ResolveSurrendered(bool spare, bool applyEffects)
        {
            foreach (var f in _foes)
            {
                if (f.Settled || f.Brain == null || f.Brain.State != BrainState.Surrender) continue;
                if (spare)
                {
                    f.Settled = true;
                    if (applyEffects) Apply(ref _spareApplied, _spare);
                    f.Brain.LetGo();
                }
                else f.Brain.Execute(Player); // settled (and the effects applied) once he is dead
            }
        }

        /// <summary>Unloaded mid-fight: still ends it ("abandon"), so Combat mode is popped and listeners hear.</summary>
        void OnDestroy() => End("abandon");

        void Cleanup()
        {
            if (Player != null)
            {
                Player.Hit -= OnPlayerHit;
                Player.Dealt -= OnPlayerDealt;
            }
            if (Tokens != null) Services.Unregister(Tokens);
        }

        // ---- Frame ----

        void Update()
        {
            TickSurrenders(); // also after the end: a kneeling man can still be spared or struck
            if (!IsRunning) return;

            float dt = Time.deltaTime;
            _elapsed += dt;
            if (Player != null && Player.IsDead)
            {
                Services.Events.Raise(new PlayerDied(Current.Id, _checkpoint));
                End("lose");
                return;
            }
            if (Current.Win == WinRule.Survive && _elapsed >= Current.SurviveSeconds) { End("win"); return; }
            if (_waveDelay > 0f)
            {
                if ((_waveDelay -= dt) <= 0f) SpawnWave(Wave + 1);
                return;
            }
            Poll();
        }

        void Poll()
        {
            int size = 0, dead = 0, gone = 0;
            bool leaderDead = false, anyLeaderDead = false;
            foreach (var f in _foes)
            {
                bool isDead = f.Brain == null || f.Brain.Self.IsDead; // a destroyed body counts as dead
                if (f.Leader && isDead) anyLeaderDead = true;
                if (f.Wave != Wave) continue;
                size++;
                if (isDead) { dead++; if (f.Leader) leaderDead = true; }
                if (isDead || f.Brain.Out) gone++;
            }

            if (Current.Morale && !_broken && EncounterRules.MoraleBroken(size, dead, leaderDead))
            {
                _broken = true;
                BreakMorale();
            }
            if (Current.Win == WinRule.LeaderDead && anyLeaderDead) { End("win"); return; }
            if (gone < size) return;

            int waves = Current.Waves != null ? Current.Waves.Length : 0;
            if (Wave + 1 >= waves) { End("win"); return; }
            _checkpoint = Current.Id + ".wave" + (Wave + 1);
            Services.Events.Raise(new CheckpointReached(_checkpoint));
            WaveCleared?.Invoke(Wave + 1);
            _waveDelay = Mathf.Max(0.01f, Current.WaveDelay);
        }

        void BreakMorale()
        {
            foreach (var f in _foes)
            {
                if (f.Wave != Wave || f.Decided || f.Brain == null || f.Brain.Self.IsDead || f.Brain.Out) continue;
                f.Decided = true;
                var c = f.Brain.Self;
                switch (EncounterRules.Decide(f.Leader, f.Brain.Archetype.MoraleThreshold, UnityEngine.Random.value, c.Health / (float)CombatTables.MaxHealth))
                {
                    case MoraleChoice.Flee: f.Brain.Flee(); break;
                    case MoraleChoice.Surrender: f.Brain.Surrender(); break;
                }
            }
        }

        void TickSurrenders()
        {
            foreach (var f in _foes)
            {
                if (f.Settled || f.Brain == null) continue;
                if (!f.Kneeling)
                {
                    if (f.Brain.State != BrainState.Surrender) continue;
                    f.Kneeling = true;
                    f.KneltAt = Time.time;
                    Surrendered?.Invoke(f.Brain);
                }
                if (f.Brain.Self.IsDead)
                {
                    f.Settled = true;
                    Apply(ref _killApplied, _kill); // army +1: it impresses the Danes
                }
                else if (f.Brain.Spared || Time.time - f.KneltAt >= Current.SpareSeconds)
                {
                    f.Settled = true;
                    Apply(ref _spareApplied, _spare); // folk +2
                    f.Brain.LetGo();
                }
            }
        }

        void OnPlayerHit(Combatant attacker, HitResult r)
        {
            if (IsRunning && Current.Kind == EncounterKind.Holmgang && r.FirstBlood) End("lose");
        }

        void OnPlayerDealt(Combatant victim, HitResult r)
        {
            if (IsRunning && Current.Kind == EncounterKind.Holmgang && r.FirstBlood) End("win");
        }

        // ---- Spawning ----

        void SpawnWave(int index)
        {
            Wave = index;
            _broken = false;
            var w = Current.Waves != null && index < Current.Waves.Length ? Current.Waves[index] : null;
            if (w == null || w.Enemies == null || w.Enemies.Length == 0) return; // an empty wave is beaten at once

            var leaders = new bool[w.Enemies.Length];
            for (int i = 0; i < leaders.Length; i++) leaders[i] = w.Enemies[i] != null && w.Enemies[i].Leader;
            var roster = EncounterRules.WaveRoster(leaders, Current.Kind == EncounterKind.Holmgang ? Difficulty.Warrior : Difficulty);
            for (int k = 0; k < roster.Count; k++)
            {
                var a = w.Enemies[roster[k]];
                if (a != null) Spawn(a, w, k, index);
            }
        }

        void Spawn(EnemyArchetype a, EncounterWave w, int k, int wave)
        {
            if (_holder == null)
            {
                _holder = new GameObject("Spawning").transform;
                _holder.SetParent(transform, false);
                _holder.gameObject.SetActive(false); // nothing wakes until it is armed
            }
            var go = a.Prefab != null ? Instantiate(a.Prefab, _holder) : PlaceholderEnemy.Build(a, _holder);
            var actor = go.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            if (actor) actor.CastSlot = Current.Id + "/" + wave + "/" + k;
            SpawnPose(w, k, out var at, out var facing);
            go.transform.SetPositionAndRotation(at, facing);

            if (!go.TryGetComponent(out EnemyBrain brain)) brain = go.AddComponent<EnemyBrain>();
            brain.Archetype = a;
            var c = go.GetComponent<Combatant>();
            c.Team = Team.Enemy;
            c.Weapon = a.Weapon;
            c.Armour = a.Armour;
            c.Helmet = a.Helmet;
            c.HasShield = a.HasShield;
            go.transform.SetParent(transform, true); // wakes: Combatant, WeaponSwing and the brain set themselves up
            c.Revive(a.Health / (float)CombatTables.MaxHealth);
            brain.Alert(Player);

            _foes.Add(new Foe { Brain = brain, Wave = wave, Leader = a.Leader });
            _enemies.Add(brain);
        }

        void SpawnPose(EncounterWave w, int k, out Vector3 at, out Quaternion facing)
        {
            int count = w.SpawnPoints != null ? w.SpawnPoints.Length : 0;
            var point = count > 0 ? FindPoint(w.SpawnPoints[k % count]) : null;
            if (point != null)
            {
                at = point.position;
                int lap = k / count; // a point used again: the next man stands beside it
                if (lap > 0) at += Quaternion.Euler(0f, lap * 72f, 0f) * point.right * 1.2f;
            }
            else at = transform.position + Quaternion.Euler(0f, k * 137.5f, 0f) * Vector3.forward * 6f;

            Vector3 look = (Player != null ? Player.transform.position : transform.position) - at;
            look.y = 0f;
            facing = look.sqrMagnitude > 0.01f ? Quaternion.LookRotation(look) : point != null ? point.rotation : transform.rotation;
        }

        Transform FindPoint(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var found = SpawnRoot != null ? FindDeep(SpawnRoot, name) : null;
            if (found == null)
            {
                var go = GameObject.Find(name);
                found = go != null ? go.transform : null;
            }
            if (found == null) Debug.LogWarning("CombatDirector: no spawn point '" + name + "'; spawning round the director", this);
            return found;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }
            return null;
        }

        static Combatant FindPlayer()
        {
            foreach (var c in CombatRoster.Get().All)
                if (c.Team == Team.Player) return c;
            return null;
        }

        // ---- Story effects ----

        static Effects ParseEffects(string text, EncounterDef def)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            try { return Effects.Parse(text); }
            catch (GrammarException e) { Debug.LogError("Encounter '" + def.Id + "': bad effects '" + text + "': " + e.Message, def); return null; }
        }

        static void Apply(ref bool done, Effects effects)
        {
            if (done || effects == null) return;
            done = true;
            if (Services.TryGet(out StoryService story)) story.Apply(effects);
        }
    }
}
