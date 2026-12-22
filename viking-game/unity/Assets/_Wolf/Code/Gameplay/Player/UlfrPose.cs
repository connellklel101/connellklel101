using UnityEngine;
using Wolf.Combat;
using B = UnityEngine.HumanBodyBones;

namespace Wolf.Player
{
    // The combat simulation owns the weapon and shield. Pose the body after both have moved.
    public sealed partial class UlfrPose : MonoBehaviour
    {
        public bool Companion;
        float _skirts; // 1 in an ankle-length garment
        int _carriedAt = -9;
        /// <summary>Stood on something that moves: asked for every frame it is carried.</summary>
        internal void Carry() => _carriedAt = Time.frameCount;
        internal bool OnRoad;
        public Transform HeldKnife { get; set; }
        public float ThrowTime { get; set; }
        public Transform Headgear, Groom, Brooches, RaidAxe, WatchLamp, WatchPole;
        public Transform Lyre, Trainer, PupilSword;
        public Mesh FittedEyes;
        public bool InRanks;
        internal Transform RankSpear, RankShield, Burden;
        internal float RankLean;
        Vector3 _leftGrip,_rightGrip;
        internal void LockArms(Vector3 left,Vector3 right)
        {
            _leftGrip=left;
            _rightGrip=right;
            if(RankSpear)RankSpear.gameObject.SetActive(false);
            if(RankShield)RankShield.gameObject.SetActive(false);
        }
        public float TableSide { get; set; }
        public float TablePhase { get; set; }
        Vector3 _previous;
        TraversalController _move;
        WeaponSwing _gear;
        Transform _hips, _spine, _head;
        Vector3 _headOffset;
        Quaternion _headRotation;
        Vector3 _rest, _gripRest;
        Transform _axe;
        Transform _grip;
        Quaternion _upright;
        Limb _leftLeg, _rightLeg, _sword, _shield;
        float _crouchVelocity, _sprintVelocity;
        float _phase, _stride, _crouch, _kick, _extend, _sprint, _lunge, _stepTo, _brace, _evade;
        bool _worn;
        Vector3 _direction = Vector3.forward;
        Quaternion _look;

        MeshRenderer _eyes;
        MaterialPropertyBlock _lid;
        System.Random _blinks;
        float _untilBlink, _irisRow, _blinkTime = .24f;
        int _lidFrame = -1;

        internal UlfrPose Listener;
        Vector2 _attention;

        void Blink(float dt, bool dead)
        {
            _untilBlink -= dt;
            if (_untilBlink < -_blinkTime)
            {
                // Mostly every few seconds, sometimes long apart, and now and then two together.
                _untilBlink = Chance < .13f ? .09f : 1.5f + 6.5f * Chance * Mathf.Sqrt(Chance);
                _blinkTime = .2f + .08f * Chance;
            }
            // Eight columns per iris. The upper lid drops faster than it rises.
            float t = -_untilBlink;
            int frame = dead ? 7 : t <= 0 ? 0 : Mathf.RoundToInt(7 * Mathf.Clamp01(Mathf.Min(t / .075f, (_blinkTime - t) / (_blinkTime - .11f))));
            if (_blinkShape>=0) _face.SetBlendShapeWeight(_blinkShape,Mathf.Min(100, 100f*frame/7f + (_ball != null ? Mathf.Max(0, _shown.y) * 2.2f : 0)));
            if (frame == _lidFrame) return;
            _lidFrame = frame;
            _lid.SetVector("_BaseMap_ST", new Vector4(.125f, .25f, frame * .125f, _irisRow));
            _eyes.SetPropertyBlock(_lid);
        }

        // The eyes go first and the head comes after them; once it has, they are back in the middle.
        const float WideLook = 12;
        Vector2 _gaze, _shown, _dart;
        float _nextDart;
        MaterialPropertyBlock _ball; // of someone whose eyes are modelled with the face

        void Look(Vector2 lead, bool met, float dt)
        {
            if ((Voices.Eye - transform.position).sqrMagnitude > 144) return;
            _nextDart -= dt;
            if (_nextDart <= 0)
            {
                // Eyes never rest quite still: over a face from eye to eye to mouth, else a hair to one side.
                _nextDart = .25f + 1.9f * Chance * Chance;
                _dart = new Vector2((Chance * 2 - 1) * 1.8f, met ? Chance * 2.4f - .4f : (Chance * 2 - 1) * .9f);
            }
            var to = Turned(lead + _dart);
            if (Mathf.Abs(to.x - _gaze.x) > 8 && _untilBlink > .5f && Chance < .35f) _untilBlink = .02f;
            _gaze = Vector2.MoveTowards(_gaze, to, 380 * dt);
            if ((_gaze - _shown).sqrMagnitude < .02f) return;
            _shown = _gaze;
            if (_ball != null) { _ball.SetVector("_Gaze", _gaze); _face.SetPropertyBlock(_ball); }
            else { _lid.SetVector("_Gaze", _gaze); _eyes.SetPropertyBlock(_lid); }
        }

        internal Vector2 Gaze => _shown;
        internal static Vector2 Turned(Vector2 look) => new Vector2(Mathf.Clamp(look.x, -WideLook, WideLook), Mathf.Clamp(look.y, -4, 6));

        SkinnedMeshRenderer _face;
        int _speech, _blinkShape=-1, _lipShape=-1;
        float _voiceEnergy, _accent, _gesture;
        AudioSource _boots;
        LocomotionMotor _motor;
        Combatant _body;

        void OnEnable()
        {
            _body = GetComponentInParent<Combatant>();
            Voices.Folk.Add(this);
            _turn = GetEntityId().GetHashCode() & 3;
            if (_body) { _body.Hit += React; _body.Dealt += Jar; }
        }

        void OnDisable()
        {
            if (_body) { _body.Hit -= React; _body.Dealt -= Jar; }
            _shockX = _shockZ = default;
            Voices.Folk.Remove(this);
        }

        void React(Combatant attacker, HitResult hit)
        {
            if (hit.Outcome==HitOutcome.Dodged || !attacker) return;
            // The blow's own direction goes through the chest and out at the hips.
            var blow = (transform.position-attacker.transform.position).normalized;
            // A cut crosses from the right and turns him; a heavy one comes down and folds him.
            bool heavy = attacker.CurrentAttack != null && attacker.CurrentAttack.Heavy;
            if (!heavy) blow -= attacker.transform.right*.6f;
            var push = transform.InverseTransformDirection(blow);
            push.y = 0;
            _push = push.sqrMagnitude>.0001f ? push.normalized : Vector3.back;
            float strength = hit.DefenderStaggered ? 1 : hit.Damage>0 ? .8f : .3f;
            if (hit.Damage <= 0 || _body.Guarding) _give.V += heavy ? 21 : 12; // the guard gives under it
            if (heavy) _landing.V += hit.Damage>0 ? 1.7f : 1.1f;
            _shockX.V += 400*strength*_push.x;
            _shockZ.V += 400*strength*_push.z;
        }

        /// <summary>A blow stopped on a shield or a blade comes back up the arm that struck it.</summary>
        void Jar(Combatant struck, HitResult hit)
        {
            if (hit.Outcome is not (HitOutcome.Blocked or HitOutcome.Parried or HitOutcome.Hooked)) return;
            float back = hit.Outcome == HitOutcome.Parried ? 230 : 130;
            _shockZ.V -= back;
            _shockX.V += .6f*back;
        }
        int _footfall;
        internal float Toast;

        void Footfall()
        {
            if (!_boots)
            {
                _boots = gameObject.AddComponent<AudioSource>();
                _boots.playOnAwake = false;
                _boots.spatialBlend = .32f;
                _boots.dopplerLevel = 0;
            }
            var clip = Resources.Load<AudioClip>("Haldwick/step" + _footfall++ % 3);
            if (!clip) return;
            float gain = Wolf.Core.Services.TryGet(out Wolf.Core.AudioVolumes mix) ? mix.Of(Wolf.Settings.Bus.Effects) : 1;
            _boots.pitch = .94f + .09f * _sprint + .035f * Mathf.Cos(_phase);
            _boots.PlayOneShot(clip,gain * (.56f + .32f*_sprint) * (1-.69f*_crouch));
        }
        internal Transform Head => _head;
        internal string Identity => _face.sharedMesh.name;
        internal void Speak(float amount)
        {
            _voiceEnergy = amount;
            if (amount > .05f) Voices.Heard(this);
            if (_speech >= 0) _face.SetBlendShapeWeight(_speech, 100 * amount);
            // Round the lips at partial opening, relaxing at rest and on a wide vowel.
            if (_lipShape>=0) _face.SetBlendShapeWeight(_lipShape, 280f*amount*(1-amount));
        }

        // World-space socket for props animated independently of the character.
        public void Hold(bool right, Vector3 centre, Vector3 shaft, float radius)
        {
            var arm = right ? _sword : _shield;
            arm.Hold(centre,shaft,radius);
        }

        static void AddStrands(MeshRenderer locks)
        {
            if (locks.name is "Cap" or "Hood" or "NoseWrap") return;
            string id = locks.name.StartsWith("UlfrGroom") ? "Groom" : locks.name;
            var source = Resources.Load<GameObject>("Strands/" + id);
            if (!source) return;
            var strands = new GameObject("Fine strands");
            strands.transform.SetParent(locks.transform, false);
            strands.AddComponent<MeshFilter>().sharedMesh = source.GetComponentInChildren<MeshFilter>().sharedMesh;
            var hair = strands.AddComponent<MeshRenderer>();
            hair.sharedMaterial = locks.sharedMaterial;
            hair.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // The underlying locks keep their silhouettes and cast shadows at every distance.
            var detail = strands.AddComponent<LODGroup>();
            detail.SetLODs(new[] { new LOD(.065f, new Renderer[] { hair }) });
            detail.RecalculateBounds();
        }

        [HideInInspector] public string CastSlot;

        public string SceneSlot()
        {
            string path = name;
            for (var p = transform.parent; p; p = p.parent)
                path = p.name + (p.parent ? "#" + p.GetSiblingIndex() : "") + "/" + path;
            return gameObject.scene.name + "/" + path;
        }

        void Dress(SkinnedMeshRenderer body, Mesh fitted)
        {
            body.sharedMesh = fitted;
            if (string.IsNullOrEmpty(CastSlot)) CastSlot = SceneSlot();
            int face = fitted.GetBlendShapeIndex(CastSlot);
            bool reserve = face < 0 && fitted.GetBlendShapeIndex("Reserve0") >= 0;
            uint seed = 17;
            foreach (char c in (face >= 0 || reserve ? CastSlot : fitted.name)) seed = unchecked(seed * 31 + c);
            if (face >= 0) body.SetBlendShapeWeight(face, 100);
            else if (reserve)
            {
                uint first = seed % 8, second = (first + 1 + seed / 8 % 7) % 8;
                float mix = 55 + seed / 56 % 31;
                body.SetBlendShapeWeight(fitted.GetBlendShapeIndex("Reserve" + first), mix);
                body.SetBlendShapeWeight(fitted.GetBlendShapeIndex("Reserve" + second), 100 - mix);
            }
            bool coated = false;
            foreach (var coat in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (coat == body || !coat.sharedMesh) continue;
                if (coat.name is "Tunic" or "Noble" or "Cloak" or "Dress" or "Habit")
                {
                    bool ankle = coat.name is "Dress" or "Habit";
                    if (ankle) _skirts = 1;
                    coated = true;
                    Drape.Hang(GetComponent<Animator>(), coat, ankle);
                }
                int cut = coat.sharedMesh.GetBlendShapeIndex("Cut" + seed % 8);
                if (cut >= 0) coat.SetBlendShapeWeight(cut, 70 + seed / 8 % 31);
            }
            Kirtle.Hang(GetComponent<Animator>(), body, coated);
            var mesh = Resources.Load<Mesh>("WinterPelt");
            if (!mesh) return;
            int fit = mesh.GetBlendShapeIndex(fitted.name);
            if (fit < 0 && fitted.name != "Ulfr") return;
            var fleece = new GameObject("Winter fleece");
            fleece.transform.SetParent(body.transform, false);
            var fur = fleece.AddComponent<SkinnedMeshRenderer>();
            fur.bones = body.bones;
            fur.rootBone = body.rootBone;
            fur.sharedMesh = mesh;
            fur.localBounds = body.localBounds;
            fur.sharedMaterial = Resources.Load<Material>("WinterPelt");
            fur.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var props = new MaterialPropertyBlock();
            props.SetTexture("_BaseMap", body.sharedMaterial.GetTexture("_BaseMap"));
            props.SetVector("_BaseMap_ST", body.sharedMaterial.GetVector("_BaseMap_ST"));
            fur.SetPropertyBlock(props);
            if (fit >= 0) fur.SetBlendShapeWeight(fit, 100);
            if (TryGetComponent(out Kirtle kirtle)) kirtle.Fleece(fur);
            var lod = fleece.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(.35f, new Renderer[] { fur }) });
            lod.RecalculateBounds();
        }

        void Awake()
        {
            if(Companion && transform.parent && transform.parent.Find("Spear/WallSpear"))
            {
                RankSpear=transform.parent.Find("Spear");
                RankShield=transform.parent.Find("Shield");
            }
            if(RaidAxe)RankShield=transform.parent.Find("Shield");
            _move = GetComponentInParent<TraversalController>();
            _motor = GetComponentInParent<LocomotionMotor>();
            _gear = GetComponentInParent<WeaponSwing>();
            _previous=transform.position;
            if (_gear && _gear.Shield)
            {
                var handle = _gear.Shield.Find("Round shield/grip");
                if (handle) handle.position -= _gear.Shield.up * (Companion ? .018f : .039f);
            }
            if (!Companion && _gear != null)
            {
                _grip = _gear.Pivot.Find("Grip");
                _gripRest = _grip.localPosition;
                _axe = _gear.Pivot.Find("Axe head");
            }
            var a = GetComponent<Animator>();
            _head=a.GetBoneTransform(B.Head);
            _look=_head.localRotation;
            // The eye surface is fitted in FBX rest space. Keep its world pose when binding to the head.
            var eyes=Instantiate(Resources.Load<GameObject>("UlfrEyes"),transform,false);
            if(FittedEyes) eyes.GetComponentInChildren<MeshFilter>().sharedMesh=FittedEyes;
            _eyes = eyes.GetComponentInChildren<MeshRenderer>();
            _lid = new MaterialPropertyBlock();
            _blinks = new System.Random(GetEntityId().GetHashCode());
            _untilBlink = .6f + 3.4f * (float)_blinks.NextDouble();
            var body = GetComponentInChildren<SkinnedMeshRenderer>();
            // Keep the body first for wardrobe and collision queries when adding wrist renderers.
            body.transform.SetAsFirstSibling();
            _face = body;
            var fitted = Resources.Load<Mesh>("HandBodies/" + body.sharedMesh.name);
            if (fitted) Dress(body, fitted);
            _speech = body.sharedMesh.GetBlendShapeIndex("Speech");
            _blinkShape = body.sharedMesh.GetBlendShapeIndex("LidClose");
            _lipShape = body.sharedMesh.GetBlendShapeIndex("LipRound");
            _irisRow = (body && body.sharedMesh ? body.sharedMesh.name : "") switch
            {
                "Sigtrygg" or "Asgeir" or "Beornoth" => .75f,
                "Eydis" or "Grim" => .5f,
                "Bjarki" or "Hrolf" or "Eadwulf" => .25f,
                _ => 0f
            };
            if (body.sharedMesh.name == "Eydis")
            {
                _ball = new MaterialPropertyBlock();
                _ball.SetVector("_Eyes", new Vector4(3624 / 4096f, 3624 / 4096f, 460 / 4096f)); // as eydis.py lays them out
                _face.SetPropertyBlock(_ball);
            }
            Blink(0f, false);
            eyes.transform.SetParent(_head,true);
            if (!Groom && !FittedEyes && !Companion)
                Groom = Instantiate(Resources.Load<GameObject>("UlfrGroom"), transform, false).transform;
            if (Groom)
            {
                Groom.SetParent(_head,true);
                foreach (var locks in Groom.GetComponentsInChildren<MeshRenderer>(true))
                {
                    AddStrands(locks);
                    var fine = locks.transform.Find("Fine strands");
                    Braid.Loosen(locks, locks.name, transform, _head, a.GetBoneTransform(B.Spine));
                    if (fine) Braid.Loosen(fine.GetComponent<MeshRenderer>(), locks.name + "_strands", transform, _head, a.GetBoneTransform(B.Spine));
                }
            }
            if(transform.parent && transform.parent.name=="AshbyChild")_head.localScale*=1.24f;
            if(Brooches) Brooches.SetParent(a.GetBoneTransform(B.Chest) ?? a.GetBoneTransform(B.Spine),true);
            if(Headgear)
            {
                Headgear.SetParent(_head,true); // every pose carries it, as it does the hair
                _headOffset=_head.InverseTransformPoint(Headgear.position);
                _headRotation=Quaternion.Inverse(_head.rotation)*Headgear.rotation;
            }
            _hips = a.GetBoneTransform(B.Hips);
            _spine = a.GetBoneTransform(B.Spine);
            _backAt = _spine.InverseTransformPoint(transform.TransformPoint(0,1.18f,-.29f));
            _backTurn = Quaternion.Inverse(_spine.rotation)*transform.rotation*Quaternion.Euler(90,180,0);
            _rest = _hips.localPosition;
            _upright = _spine.localRotation;
            _leftLeg = new Limb(a, B.LeftUpperLeg, B.LeftLowerLeg, B.LeftFoot);
            Skeleton(a);
            _rightLeg = new Limb(a, B.RightUpperLeg, B.RightLowerLeg, B.RightFoot);
            _sword = new Limb(a, B.RightUpperArm, B.RightLowerArm, B.RightHand);
            _shield = new Limb(a, B.LeftUpperArm, B.LeftLowerArm, B.LeftHand);
        }

        void LateUpdate()
        {
            _owed += Time.deltaTime;
            if (Spared()) return;
            float dt = _dt = _owed;
            _owed = 0;
            var fighter = _gear && _gear.enabled ? _gear.Owner : null;
            bool dead = _body && _body.IsDead;
            Collapse(dead, dt);
            // The boots stand on the fighter's own ground even when a surrender lowers the body.
            _unit = Mathf.Max(.01f, transform.lossyScale.y);
            _upright3 = transform.up.y > .8f && !dead;
            _planeTurn = transform.rotation;
            _planeAt = _body && _upright3 ? _body.transform.position : transform.position;
            _near = _upright3 && (Voices.Eye-transform.position).sqrMagnitude < 900;
            float floor = _planeAt.y;
            _planeAt.y += Footing(dt);

            Vector3 here = ToDeck(transform.position);
            Vector3 travel = here-_previous;
            if (_deck) travel = _deck.TransformVector(travel);
            float speed=Companion ? travel.magnitude/Mathf.Max(.0001f,dt):_move.Speed;
            Vector3 step=transform.InverseTransformDirection(travel);
            step.y=0;
            if(step.sqrMagnitude>.000001f) _direction=Vector3.Lerp(_direction,step.normalized,1-Mathf.Exp(-16*dt));
            _previous=here;
            if (dt > 0) _crouch = Mathf.SmoothDamp(_crouch, _move && _move.Crouched ? 1 : 0, ref _crouchVelocity, .115f, Mathf.Infinity, dt);
            float low = Mathf.SmoothStep(0,1,_crouch);
            if (_move && dt>0) speed=_move.Locked && step.magnitude<.12f ? step.magnitude/dt : Mathf.Min(speed,step.magnitude/dt);
            if (Companion && _upright3) speed = dt > 0 ? step.magnitude/dt : 0; // the bob of a deck is not a stride
            float moved = step.magnitude;
            // Nobody runs at nine metres a second: a script put them there.
            bool jumped = moved > .9f || !_placed || Time.frameCount - _carriedAt <= 1 || Companion && speed > 9*_unit;
            if (jumped || !_upright3) { step = Vector3.zero; speed = 0; }
            _stride = Mathf.MoveTowards(_stride, Mathf.Clamp01(speed / 4), dt * 6);
            bool running = _move ? _move.Gait == Gait.Sprint : speed>4.6f;
            if (dt > 0) _sprint = Mathf.SmoothDamp(_sprint, running ? Mathf.InverseLerp(2,5,speed) : 0, ref _sprintVelocity, .082f, Mathf.Infinity, dt);
            _pace.To(speed,13,dt);
            float pace = _pace.X/_unit*(1-.34f*_skirts);
            _velocity = dt > 0 ? step/dt : Vector3.zero;

            float heading = Heading();
            if (dt > 0) _turnRate = jumped ? 0 : Mathf.Lerp(_turnRate,Mathf.DeltaAngle(_heading,heading)/dt,1-Mathf.Exp(-18*dt));
            _heading = heading;
            _accent = Mathf.MoveTowards(_accent,_voiceEnergy,dt*(_voiceEnergy>_accent?5:2.6f));
            _gesture = Mathf.Lerp(_gesture,Mathf.Clamp01(_accent*2),1-Mathf.Exp(-dt*4));

            // A conversation keeps the blade where it was: only a fight draws it.
            if (!Companion && Wolf.Core.Services.TryGet(out Wolf.Core.GameModeService modes))
                _worn = modes.Current==Wolf.Core.GameMode.Explore || (_worn && !modes.Has(Wolf.Core.GameMode.Combat) &&
                    modes.Current is Wolf.Core.GameMode.Dialogue or Wolf.Core.GameMode.Cutscene or Wolf.Core.GameMode.Menu);
            else _worn = false;
            bool stowed = _worn && fighter && fighter.Team==Team.Player && !fighter.Practice && fighter.CanAct && !fighter.Guarding;
            bool armed = fighter && !stowed && !OnRoad && !dead;
            _ready.To(armed ? 1 : 0,9,dt);

            Blink(dt, dead);
            float twist = 0, lean = 0, hipLead = 0, sink = 0;
            _kick = _extend = 0;
            _evade = fighter && fighter.State==ActionState.Dodging ? Mathf.Sin(fighter.Machine.Progress*Mathf.PI) : 0;
            _brace = Mathf.MoveTowards(_brace,fighter && fighter.Guarding ? 1 : 0,dt*9);
            float advance = 0, stepTo = 0;
            if (fighter && fighter.CurrentAttack != null && fighter.Machine.Attacking)
            {
                var attack=fighter.CurrentAttack;
                float t=Mathf.SmoothStep(0,1,fighter.Machine.Progress);
                bool wind=fighter.State==ActionState.Windup || fighter.State==ActionState.Riposte;
                bool recover=fighter.State==ActionState.Recovery;
                float load=wind?t:recover?1-t:1;
                float stroke=wind?-t:recover?1-t:2*t-1;
                if (attack.Kind==AttackKind.Kick)
                {
                    _kick=load;
                    _extend=wind?0:recover?Mathf.Max(0,1-2*t):t;
                    lean=-10*load;
                }
                else if (attack.Kind==AttackKind.Bash)
                {
                    lean=wind ? -5*t : 11*load;
                    hipLead=wind ? -9*t : 14*load;
                    sink=.05f*load;
                    advance=wind ? -.25f*t : .8f*load;
                    stepTo=wind ? t : load;
                }
                else
                {
                    // Load the back hip, drive the pelvis first, let the shoulders and then the blade follow.
                    stepTo=wind ? Mathf.SmoothStep(0,1,(t-.55f)/.45f) : recover ? 1-t : 1;
                    advance=wind ? -.42f*t : recover ? 1-t : Mathf.SmoothStep(-.42f,1,Mathf.Min(1,t*1.65f));
                    float hips=wind ? -t : recover ? 1-t : 2*Mathf.SmoothStep(0,1,Mathf.Min(1,t*1.5f))-1;
                    lean=(attack.Heavy ? wind ? 16 : 20 : 11)*advance;
                    twist=(attack.Heavy ? -15 : -31)*stroke;
                    hipLead=(attack.Heavy ? -13 : -23)*hips;
                    sink=wind ? .035f*t : .06f*load+(attack.Heavy ? .035f*load : 0);
                }
            }
            // The lead boot takes the weight of the stroke.
            bool struck = fighter && fighter.State==ActionState.Active && fighter.CurrentAttack != null;
            if (struck && !_struck) _landing.V += fighter.CurrentAttack.Heavy ? 1.1f : .5f;
            _struck = struck;
            float give=_give.To(0,17,dt,.5f);
            sink+=.055f*Mathf.Max(0,give);
            lean-=6*give;
            // The torso overshoots and settles; the boots and the hit sockets do not.
            _stepTo = stepTo;
            _lunge = _lungeSpring.To(advance,19,dt,.68f);
            hipLead = _strikeHips.To(hipLead,30,dt,.74f);
            twist = _strikeTurn.To(twist,28,dt,.7f);
            float cast=0, loadArm=0;
            if (HeldKnife)
            {
                cast=Mathf.SmoothStep(0,1,ThrowTime/.08f);
                loadArm=ThrowTime<0 ? Mathf.SmoothStep(0,1,1+ThrowTime/.2f) : 1-Mathf.SmoothStep(0,1,(ThrowTime-.11f)/.29f);
                twist=(18-38*cast)*loadArm;
                lean=11*cast*loadArm;
            }
            _reel.To(fighter && fighter.State==ActionState.Staggered ? 1 : 0,13,dt,.62f);
            bool floored = fighter && fighter.State==ActionState.KnockedDown && fighter.Machine.Remaining>.42f;
            _down.To(floored ? 1 : 0,floored ? 9.5f : 8,dt,floored ? .8f : 1);
            // He goes down backwards, and comes up over his knees.
            float reel=_reel.X, fall=Mathf.Clamp01(_down.X), rising=floored ? 0 : fall*(1-fall);

            // ---- Boots, then the pelvis over them ----
            bool airborne = _motor && _motor.isActiveAndEnabled && _upright3 && !_motor.Grounded && _motor.SinceGrounded>.09f;
            if (airborne) _fallSpeed = Mathf.Min(_fallSpeed,_motor.Velocity.y);
            else if (_fallSpeed < 0)
            {
                if (_air01 > .2f) { _landing.V += Mathf.Min(6.5f,-_fallSpeed*.85f); PlantHome(low); }
                _fallSpeed = 0;
            }
            _air01 = Mathf.MoveTowards(_air01,airborne ? 1 : 0,dt*(airborne ? 5 : 11));
            if (jumped || !_upright3 || airborne) { PlantHome(low); _placed = true; _level.X = _planeAt.y; _level.V = 0; }
            Feet(step,speed,dt,low);

            float go = Mathf.Clamp01(pace/1.1f), jog = Ease((pace-1.7f)/1.8f), fast = Ease((pace-3.7f)/2), air = _cadence;
            float right = _phase/(2*Mathf.PI); // the right boot's cycle: lifts at 0, lands at air
            float over = Mathf.Cos(2*Mathf.PI*(right-(1+air)/2)) * go; // +1 with all the weight on the right boot
            float beat = Mathf.Cos(2*Mathf.PI*right-Mathf.Lerp(-.6f,.55f,jog)) * go; // +1 with the right hand forward
            float bob = Mathf.Cos(4*Mathf.PI*(right-air-.02f-(1-air)*.5f*jog)) * go;
            float settled = Mathf.Lerp(.016f,.019f,jog);
            _still = Mathf.MoveTowards(_still,go<.2f && !armed && _upright3 ? 1-low : 0,dt*2.5f);

            // Standing, the weight goes from one hip to the other every few breaths.
            _nextShift -= dt*_still;
            if (_nextShift <= 0)
            {
                _nextShift = 5+8*Chance;
                _side = -_side;
                if (Chance < .4f) _lead = -_side;
                float hands = Chance;
                _restNext = hands < (_byFire ? .1f : .26f) ? 0 : _gear ? 1 : _byFire && hands < .85f ? 4 : hands < .42f ? _side > 0 ? 1 : 2
                    : hands < .56f ? 2 : hands < .72f ? 3 : hands < .88f || _skirts > 0 ? 5 : 6;
            }
            float hipSide = _weight.To(_side,2.6f,dt)*_still;
            _breathRate.To(1.75f+1.5f*jog+1.7f*fast+(armed ? .5f : 0),.7f,dt);
            _breathPhase = Mathf.Repeat(_breathPhase+dt*_breathRate.X,2*Mathf.PI);
            float breath = Mathf.Sin(_breathPhase);

            float emphasis = _accent * Mathf.Sin(4.1f*Time.time + TablePhase);
            float stress = _nodSpring.To(_accent,17,dt,.5f);
            twist += (TableSide != 0 ? emphasis*3.5f : stress*3.2f*(_seed-.5f)) + 8*Toast;
            lean += _accent*2.4f - 4*Toast;
            float shockX=_shockX.To(0,15,dt,.42f), shockZ=_shockZ.To(0,15,dt,.42f), recoil=Mathf.Min(1.4f,(Mathf.Abs(shockX)+Mathf.Abs(shockZ))/15);
            lean += shockZ+13*reel*_push.z;
            twist -= .85f*shockX+16*reel*_push.x;

            // Speed changes throw the chest: into a start, back against a stop.
            float slowX=_slowX.To(_velocity.x/_unit,5.5f,dt), slowZ=_slowZ.To(_velocity.z/_unit,5.5f,dt);
            float surge=Mathf.Clamp(_velocity.z/_unit-slowZ,-3,3), slew=Mathf.Clamp(_velocity.x/_unit-slowX,-3,3);
            float bank=_bank.To(Mathf.Clamp(_turnRate*pace*.011f,-9,9)*(1-.6f*_ready.X)+slew*2.2f,9,dt);
            lean += surge*3.4f;
            float gesture=0, glance=0;
            if(TableSide!=0)
            {
                float cycle=Time.time*.89f+TablePhase;
                glance=Mathf.SmoothStep(0,1,.65f+.55f*Mathf.Sin(cycle*.72f+TableSide*.41f));
                gesture=Mathf.SmoothStep(0,1,TableSide*Mathf.Sin(cycle));
                twist+=TableSide*13*glance;
                lean+=2*gesture;
            }
            lean+=RankLean;

            Neutral();
            Vector3 across=_planeTurn*Vector3.right, upward=_planeTurn*Vector3.up, onward=_planeTurn*Vector3.forward;
            float hipTurn=_hipTurn.X;
            float yawHips=hipLead+hipTurn+go*(5+4*jog+3*fast)*beat;
            float rollHips=over*(3.6f-1.2f*jog)+4.4f*hipSide-4*_kick;
            float pitchHips=4*jog+5*fast+13*low+5*sink/.09f;
            float landing=_landing.To(0,12.5f,dt,.72f);
            float drop=settled+.009f*_still+(.033f*(1-jog)+.056f*jog+.05f*fast)*go-(.016f+.017f*jog)*bob+(TableSide != 0 ? 0 : .325f*low)
                +.05f*recoil+.041f*_brace+.03f*_ready.X+sink+.09f*_evade+.06f*reel+landing+.72f*fall-.2f*rising+_buckle-.004f*breath;
            if (_upright3) drop -= (_planeAt.y-floor)/_unit;
            if (_motor && _upright3 && !airborne) drop -= Mathf.Clamp(_level.To(_planeAt.y,17,dt)-_planeAt.y,-.26f,.26f)/_unit;
            _hips.localPosition=_rest;
            _hips.position+=_planeTurn*(new Vector3(.03f*over*(1-.45f*jog)+.05f*hipSide-.075f*_kick-.004f*shockX+.05f*reel*_push.x,-drop,
                .085f*_lunge-.1f*low+.004f*shockZ+.06f*reel*_push.z-.3f*fall+.7f*rising+.015f*surge-.5f*_sat)*_unit);
            _hips.Rotate(across,pitchHips-86*fall+160*rising,Space.World);
            _hips.Rotate(onward,rollHips-.3f*bank,Space.World);
            _hips.Rotate(upward,yawHips,Space.World);
            if (_upright3 && fall < .01f)
            {
                float lower=Settle();
                if (lower > 0) { _hips.position-=upward*(lower*_unit); drop+=lower; }
            }

            float pitch=3*go+4*jog+29*low+breath*.9f+lean+11*fast+6*_brace+10*_evade+95*landing+_fold;
            // Shoulders counter the hips and trail them a little.
            float turn=twist+.32f*hipLead+.35f*hipTurn-go*(4.5f+5*jog+5*fast)*Mathf.Cos(2*Mathf.PI*right-Mathf.Lerp(-.6f,.55f,jog)-.3f)+8*_brace
                +.24f*_attention.x;
            float roll=-1.5f*over-3.2f*hipSide-bank-.7f*shockX-9*reel*_push.x;
            _spine.rotation=_planeTurn*_spineFlat;
            _spine.Rotate(across,pitch-80*fall+240*rising,Space.World);
            _spine.Rotate(onward,roll,Space.World);
            _spine.Rotate(upward,turn,Space.World);
            for (int i=0;i<2;i++)
                if (_collar[i])
                {
                    float side=i*2-1;
                    _collar[i].Rotate(upward,-side*beat*side*(3+5*jog),Space.World);
                    _collar[i].Rotate(onward,side*(1.1f*breath-2.5f*_still+4*recoil+5*fast),Space.World);
                }

            Attend(dt,!armed && !dead && fall < .1f && _leftGrip==Vector3.zero);
            float nod=_nod<.85f ? 7*Mathf.Sin(_nod/.85f*2*Mathf.PI-.4f)*Mathf.Sin(_nod/.85f*Mathf.PI) : 0;
            float headTurn=-.8f*turn+(TableSide != 0 ? 0 : _attention.x);
            float headPitch=-(low > .5f ? .8f : .72f)*pitch+(TableSide != 0 ? 3.5f*emphasis : 5*stress-3*_accent)-5*Toast+_attention.y+nod+30*fall-150*rising;
            float headRoll=1.7f*emphasis-.6f*roll-.35f*shockX+(_seed-.5f)*4*_still;
            var neck=_neck ? _neck : _head;
            neck.Rotate(upward,.4f*headTurn,Space.World);
            neck.Rotate(across,.45f*headPitch,Space.World);
            _head.Rotate(upward,(_neck ? .6f : 1)*headTurn+(_prone ? -66 : 34)*_limp,Space.World);
            _head.Rotate(across,(_neck ? .55f : 1)*headPitch-14*_limp,Space.World);
            _head.Rotate(onward,headRoll,Space.World);
            if(TableSide!=0)
            {
                _head.Rotate(upward,43*TableSide*glance,Space.World);
                _head.Rotate(across,6*(1-glance)+4*gesture*breath,Space.World);
            }
            if(Headgear) Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            Step(_leftLeg, -1);
            Step(_rightLeg, 1);
            if(OnRoad && _gear && !_gear.enabled && _gear.Pivot && _gear.Pivot.gameObject.activeSelf)
                WearBlade();

            Vector3 down = -transform.up;
            if(armed && Mathf.Abs(give)>.004f)
            {
                // The guard is driven in toward the chest and tips; the next blow finds it back in place.
                bool board=_gear.Shield && _gear.Shield.gameObject.activeInHierarchy;
                var guard=board ? _gear.Shield : _gear.Pivot;
                if(guard)
                {
                    guard.position+=transform.TransformVector(new Vector3(.02f,-.035f,-.15f)*give);
                    guard.Rotate(transform.right,(board ? -13 : -20)*give,Space.World);
                }
            }
            if(Lyre)
            {
                float rhythm=Time.time*6f;
                Lyre.localPosition=new Vector3(-.09f,1.19f+.012f*breath,.39f);
                Lyre.localRotation=Quaternion.Euler(-9,5*breath,-8+2*Mathf.Sin(rhythm*.25f));
                _shield.Reach(Lyre.TransformPoint(-.145f,.07f,-.002f)-_shield.PalmOffset,down-transform.right);
                _shield.Hold(Lyre.TransformPoint(-.145f,.07f,-.002f),Lyre.up,.014f);
                var strings=Lyre.TransformPoint(.027f+.057f*Mathf.Sin(rhythm),.052f+.027f*Mathf.Cos(rhythm*.5f),.076f);
                _sword.Reach(strings+transform.right*.069f,down+transform.right+transform.forward);
                return;
            }
            if(Trainer)
            {
                Wield(Trainer,new Vector3(.35f,1.04f,.22f),Quaternion.Euler(-38+2*breath,14,0));
                _shield.Reach(transform.TransformPoint(-.36f,1.07f,.22f),down-transform.right);
                var angle=transform.rotation*Quaternion.Euler(-47-2*breath,-17,0);
                _shield.AlignPalm(angle*Vector3.forward);
                PupilSword.SetPositionAndRotation(_shield.Wrist+_shield.PalmOffset,angle);
                return;
            }
            if(WatchLamp)
            {
                // The stealth light stays on its original anchor while the handle swings.
                float swing=_stride*Mathf.Sin(_phase);
                _sword.Reach(transform.TransformPoint(.42f,1.01f-drop,.25f+.19f*swing),down+transform.right);
                _sword.AlignPalm(transform.right,.01f);
                WatchLamp.SetPositionAndRotation(_sword.Wrist+_sword.PalmOffset,
                    transform.rotation*Quaternion.Euler(19*swing,0,2*beat));
                _shield.Reach(transform.TransformPoint(-.41f,1.17f-drop,.17f-.14f*swing),down-transform.right);
                WatchPole.SetPositionAndRotation(_shield.Wrist+_shield.PalmOffset,
                    transform.rotation*Quaternion.Euler(8-8*swing,0,4));
                _shield.AlignPalm(WatchPole.up,.019f);
                WatchPole.position = _shield.Wrist+_shield.PalmOffset;
                return;
            }
            if(RaidAxe)
            {
                float stride=_stride*Mathf.Sin(_phase);
                Wield(RaidAxe,new Vector3(.36f,1.07f-drop,.28f+.14f*stride),Quaternion.Euler(-57-12*stride,11,0));
                RankShield.localPosition=new Vector3(-.47f,1.07f-drop,.31f-.11f*stride);
                _shield.Reach(RankShield.position-RankShield.forward*.096f,down-transform.right);
                _shield.Hold(RankShield.position-RankShield.forward*.096f,RankShield.up,.016f);
                return;
            }
            if (HeldKnife)
            {
                Vector3 wrist=Vector3.Lerp(new Vector3(.37f,1.75f,.045f),new Vector3(.28f,1.46f,.69f),cast);
                wrist.y+=.15f*4*cast*(1-cast);
                wrist=Vector3.Lerp(new Vector3(.34f,.99f,.16f),wrist,loadArm);
                _sword.Reach(transform.TransformPoint(wrist),transform.right+down*.6f-transform.forward*.45f);
                _shield.Reach(transform.TransformPoint(-.34f,1.04f+.24f*(1-cast)*loadArm,.21f+.25f*(1-cast)*loadArm),down-transform.right);
                var rotation=transform.rotation*Quaternion.Euler(-105*(1-cast),0,0);
                _sword.AlignPalm(rotation*Vector3.forward);
                HeldKnife.SetPositionAndRotation(_sword.Wrist+_sword.PalmOffset+rotation*Vector3.forward*.09f,rotation);
                return;
            }
            if(Burden)
            {
                Burden.localPosition=new Vector3(0,1.49f-drop,-.042f);
                Burden.localRotation=Quaternion.Euler(0,turn,3*beat);
                _sword.Reach(Burden.TransformPoint(.39f,-.048f,.06f),down+transform.forward);
                _shield.Reach(Burden.TransformPoint(-.39f,-.048f,.06f),down+transform.forward);
                return;
            }
            if(_leftGrip!=Vector3.zero)
            {
                _sword.Reach(_rightGrip,down+transform.right-transform.forward);
                _shield.Reach(_leftGrip,down-transform.right-transform.forward);
                return;
            }
            if(RankSpear)
            {
                GripRankWeapons();
                return;
            }
            if(stowed && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy)
                WearBlade();
            if(fall>.01f && armed)
            {
                // Down on his back, the weapon goes where the hand goes.
                FreeArms(beat,low,breath,.45f*turn,0);
                float loose=Ease(fall*2.5f);
                var lying=Quaternion.LookRotation(transform.forward+transform.right*.5f,transform.up);
                _gear.Pivot.SetPositionAndRotation(Vector3.Lerp(_gear.Pivot.position,_sword.Wrist+_sword.PalmOffset,loose),
                    Quaternion.Slerp(_gear.Pivot.rotation,lying,loose));
                if(_gear.Shield) _gear.Shield.SetPositionAndRotation(
                    Vector3.Lerp(_gear.Shield.position,_shield.Wrist+transform.up*.12f,loose),
                    Quaternion.Slerp(_gear.Shield.rotation,transform.rotation,loose));
            }
            if(Companion || OnRoad || stowed || dead || (_move && _move.Locked && !_gear))
            {
                // Table guests, ranks and a raised horn reach for places; everyone else hangs and swings the arm itself.
                bool placed=InRanks || TableSide!=0;
                Vector3 hand, off;
                if(placed)
                {
                    float sway=.19f*beat;
                    hand=transform.TransformPoint(.34f,InRanks?1.04f:.944f,InRanks?.214f:.152f+sway);
                    off=transform.TransformPoint(-.329f,InRanks?1.06f:.934f,InRanks?.296f:.143f-sway);
                    if(gesture>0)
                    {
                        // Lift the fingertips clear of the table before reaching forward.
                        var target=transform.TransformPoint(TableSide*.37f,1.26f+.05f*breath,.14f+.19f*gesture);
                        if(TableSide>0) hand=Vector3.Lerp(hand,target,gesture);
                        else off=Vector3.Lerp(off,target,gesture);
                    }
                    _sword.Reach(hand,down+transform.right-transform.forward);
                    _shield.Reach(off,down-transform.right-transform.forward);
                }
                else
                {
                    if(_upright3) { Company(dt); Converse(dt); }
                    float open=(1-low)*(1-go)*(1-reel)*(1-fall);
                    FreeArms(beat,low,breath,.45f*turn,open,stowed && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy ? _gear.Pivot : null);
                    if(Toast>0)
                    {
                        _sword.Reach(Vector3.Lerp(_sword.Wrist,transform.TransformPoint(.43f,1.72f,.43f),Toast),down+transform.right-transform.forward);
                        _sword.Ease(35,.62f,down);
                    }
                    hand=_sword.Wrist;
                    off=_shield.Wrist;
                }
                if (!dead && fighter && fighter.Practice)
                {
                    _sword.Reach(_gear.Pivot.position - transform.forward*.055f, down+transform.right-transform.forward);
                    _sword.AlignPalm(_gear.Pivot.forward);
                    _gear.Blade.transform.position = _sword.Wrist + _sword.PalmOffset;
                    if (_gear.Shield && _gear.Shield.gameObject.activeInHierarchy)
                    {
                        off = _gear.Shield.position - _gear.Shield.up*.104f - transform.forward*.05f;
                        _shield.Reach(off, down-transform.right-transform.forward);
                        _shield.AlignPalm(_gear.Shield.forward);
                        _gear.Shield.position = _shield.Wrist + _shield.PalmOffset + _gear.Shield.up*.079f;
                    }
                    else _shield.Reach(off,down-transform.right-transform.forward);
                    return;
                }
                if((OnRoad || stowed) && _gear && _gear.Shield)
                    _gear.Shield.SetPositionAndRotation(_spine.TransformPoint(_backAt),_spine.rotation*_backTurn);
                else if(!dead && _gear && _gear.enabled && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy)
                {
                    hand=_gear.Pivot.position-_gear.Pivot.forward*.085f;
                    if(_gear.Shield && _gear.Shield.gameObject.activeInHierarchy)
                        off=_gear.Shield.position-_gear.Shield.up*.20f;
                    _sword.Reach(hand,down+transform.right-transform.forward);
                    if(_gear.Shield && _gear.Shield.gameObject.activeInHierarchy) _shield.Reach(off,down-transform.right-transform.forward);
                    else if(fighter && fighter.Weapon==WeaponKind.DaneAxe)
                    {
                        // A long axe is swung with both hands, the left below the right, whenever the haft is in front of him.
                        var haft=_gear.Pivot.position-_gear.Pivot.forward*.2f;
                        float near=Ease((transform.InverseTransformPoint(haft).z/_unit-.12f)/.16f)*(1-reel);
                        if(near>.01f)
                        {
                            _shield.Reach(Vector3.Lerp(_shield.Wrist,haft,near),down-transform.right-transform.forward);
                            if(near>.9f) _shield.Hold(haft,_gear.Pivot.forward,.016f);
                        }
                    }
                }
                if(dead) { Bear(); DropBlade(); return; }
                if (!OnRoad && !stowed && _gear && _gear.enabled && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy)
                {
                    _sword.Hold(_gear.Pivot.position,_gear.Pivot.forward,.016f);
                    if (_gear.Shield && _gear.Shield.gameObject.activeInHierarchy)
                        _shield.Hold(_gear.Shield.position-_gear.Shield.up*.1f,_gear.Shield.forward,.016f);
                }
                return;
            }
            // Only move the visible sword. Base and Tip stay on the combat sweep.
            Vector3 offset = _crouch * (down * .44f + transform.forward * .28f);
            Vector3 local = _gear.Pivot.InverseTransformVector(offset);
            local += _gear.Pivot.InverseTransformVector(_sprint*(transform.forward*(.075f+.098f*beat)+down*(.13f+.038f*beat)));
            _grip.localPosition = _gripRest + local;
            var blade=_gear.Blade.transform;
            blade.localPosition = Vector3.forward*(.12f+.5f*blade.localScale.z)+local;
            if (_axe && _axe.gameObject.activeSelf)
                _axe.localPosition=Vector3.forward*(blade.localScale.z-.03f)+local;
            var ride = transform.InverseTransformVector(offset) + _sprint*new Vector3(-.042f,.084f,-.094f*beat)
                // The shield is strapped to the arm: it sinks with the shoulders (the crouch above already lowers it).
                + Vector3.down*(Mathf.Clamp(drop-.325f*low,-.05f,.3f)*_unit);
            _gear.Shield.localPosition += ride - _gear.ShieldOffset; // now, not a frame late
            _gear.ShieldOffset = ride;
            float draw=Mathf.SmoothStep(0,1,-2*Vector3.Dot(_gear.Pivot.forward,transform.forward));
            _sword.Reach(_grip.position - _gear.Pivot.forward*(.105f+.083f*draw) + transform.right * .03f + down * .04f - transform.forward*.065f,
                down + transform.right * .8f - transform.forward);
            _sword.Hold(_grip.position,_gear.Pivot.forward,.018f);
            var shift = _sword.Wrist + _sword.PalmOffset - _grip.position;
            _grip.position += shift;
            blade.position += shift;
            if (_axe && _axe.gameObject.activeSelf) _axe.position += shift;
            _shield.Reach(_gear.Shield.position - _gear.Shield.up * .20f, down - transform.right - transform.forward);
            if (_gear.Shield.gameObject.activeInHierarchy)
            {
                var centre = _gear.Shield.position - _gear.Shield.up*.1f;
                _shield.Hold(centre,_gear.Shield.forward,.016f,_gear.Shield.up);
                _gear.Shield.position += _shield.Wrist + _shield.PalmOffset - centre;
            }
        }

        Vector3 _backAt;
        Quaternion _backTurn;

        void WearBlade()
        {
            // The scabbard rides the belt. Clear the left thigh as the knee turns out in a crouch.
            var belt=_hips.position-_hips.parent.TransformPoint(_rest);
            _gear.Pivot.SetPositionAndRotation(transform.TransformPoint(-.271f-.05f*_crouch,.98f,.06f)+belt,
                Quaternion.LookRotation(-transform.forward*.72f-transform.up*.66f-transform.right*.11f,transform.right));
            if(_grip)_grip.localPosition=_gripRest;
            var steel=_gear.Blade.transform;
            steel.localPosition=Vector3.forward*(.12f+.5f*steel.localScale.z);
            if(_axe)_axe.localPosition=Vector3.forward*(steel.localScale.z-.03f);
        }

        public void Recline(float time,float fallen=0)
        {
            float breath=Mathf.Sin(time*1.64f);
            Neutral();
            _spine.Rotate(transform.right,1.6f+breath*.76f,Space.World);
            _head.Rotate(transform.up,-12+3*Mathf.Sin(.53f*time),Space.World);
            _head.Rotate(transform.right,6+breath,Space.World);
            _leftLeg.Reach(transform.TransformPoint(-.114f,.135f,-.04f),transform.forward-transform.right*.27f,true);
            _rightLeg.Reach(transform.TransformPoint(.114f,.17f,-.035f),transform.forward+transform.right*.32f,true);
            _leftLeg.RollFoot(12);
            _rightLeg.RollFoot(18);
            if(fallen!=0)
            {
                _head.Rotate(transform.up,fallen*46,Space.World);
                _leftLeg.Reach(transform.TransformPoint(-.19f,.18f,.09f*fallen),transform.forward-transform.right*.38f,true);
                _shield.Reach(transform.TransformPoint(-.5f,.98f+.32f*fallen,-.071f),-transform.right-transform.up);
                _sword.Reach(transform.TransformPoint(.42f,.93f-.29f*fallen,-.07f),transform.right-transform.up);
                return;
            }
            _shield.Reach(transform.TransformPoint(-.32f,.86f,.014f),-transform.right);
            _sword.Reach(transform.TransformPoint(.045f,1.09f,.255f+.008f*breath),transform.right-transform.up);
        }

        public Vector3 InShallows()
        {
            Recline(0);
            if(Headgear)Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            _shield.Reach(transform.TransformPoint(-.54f,1.05f,-.068f),-transform.right-transform.up);
            _shield.OpenPalm();
            return _shield.Wrist;
        }

        internal void ShareSupper(Vector3 muzzle, float offer)
        {
            _held = Time.frameCount;
            _hips.position -= transform.up*(.09f+.055f*offer);
            _spine.Rotate(transform.right,24+18*offer,Space.World);
            _head.Rotate(transform.right,11-8*offer,Space.World);
            Step(_leftLeg,-1);
            Step(_rightLeg,1);
            _shield.Reach(Vector3.Lerp(_shield.Wrist,muzzle,offer),-transform.up-transform.right);
            _shield.OpenPalm();
            _sword.Reach(transform.TransformPoint(.27f,.78f,.32f),transform.right-transform.up);
        }

        internal void TestBar(Vector3 centre, float effort)
        {
            var down = -transform.up;
            _held = Time.frameCount;
            _spine.Rotate(transform.right,9*effort,Space.World);
            _head.Rotate(transform.right,7*effort,Space.World);
            var right = centre + transform.right*.138f;
            var left = centre - transform.right*.138f;
            _sword.Reach(right,down+transform.right);
            _shield.Reach(left,down-transform.right);
            _sword.Hold(right,transform.right,.024f,transform.forward);
            _shield.Hold(left,transform.right,.024f,transform.forward);
        }

        internal Vector3 WeaponWrist=>_sword.Wrist;

        internal void Wield(Transform weapon,Vector3 wrist,Quaternion angle)
        {
            _sword.Reach(transform.TransformPoint(wrist),transform.right-transform.up-transform.forward*.45f);
            var rotation=transform.rotation*angle;
            _sword.AlignPalm(rotation*Vector3.forward);
            weapon.SetPositionAndRotation(_sword.Wrist+_sword.PalmOffset,rotation);
        }

        internal void CatchWrist(Vector3 target) =>
            _sword.Reach(target,transform.right-transform.up);

        internal void FallForward(float knee,float pitch)
        {
            Neutral();
            _hips.position-=transform.up*(.48f*knee*(1-pitch));
            _spine.Rotate(transform.right,25*knee*(1-pitch),Space.World);
            _head.Rotate(transform.up,-68*pitch,Space.World);
            if(Headgear)Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            _leftLeg.Reach(transform.TransformPoint(-.16f,.12f,-.47f*knee*(1-pitch)),transform.forward-transform.right*.22f,true);
            _rightLeg.Reach(transform.TransformPoint(.13f,.13f,-.49f*knee*(1-pitch)),transform.forward+transform.right*.24f,true);
            _shield.Reach(transform.TransformPoint(-.43f,1+.32f*pitch,.15f-.091f*pitch),-transform.right-transform.up);
            _sword.Reach(transform.TransformPoint(.56f,.96f,.14f),transform.right-transform.up);
        }

        internal void GripRankWeapons()
        {
            var down=-transform.up;
            _sword.Reach(RankSpear.position-transform.forward*.062f,down+transform.right-transform.forward);
            _sword.Hold(RankSpear.position,RankSpear.up,.019f);
            if(!RankShield)
                _shield.Reach(transform.TransformPoint(-.336f,.93f,.12f+.14f*_stride*Mathf.Sin(_phase)),down-transform.right);
            else if(RankShield.gameObject.activeSelf)
            {
                _shield.Reach(RankShield.position-RankShield.forward*.103f,down-transform.right-transform.forward);
                _shield.Hold(RankShield.position-RankShield.forward*.096f,RankShield.up,.016f);
            }
            else
            {
                var high = RankSpear.position+RankSpear.up*.3f;
                _shield.Reach(high,down-transform.right);
                _shield.Hold(high,RankSpear.up,.019f);
            }
        }

        public void Kneel(float turn,float tilt=0,bool pray=false)
        {
            Neutral();
            _hips.position-=transform.up*.47f;
            _spine.Rotate(transform.right,29,Space.World);
            _spine.Rotate(transform.up,turn,Space.World);
            _head.Rotate(transform.up,turn,Space.World);
            _head.Rotate(transform.right,tilt,Space.World);
            if(Headgear)Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            _leftLeg.Reach(transform.TransformPoint(-.21f,.13f,.41f),transform.up-transform.right*.38f,true);
            _rightLeg.Reach(transform.TransformPoint(.19f,.12f,-.34f),transform.forward,true);
            _rightLeg.RollFoot(63);
            if(pray)
            {
                _shield.Reach(transform.TransformPoint(-.071f,.84f,.55f),-transform.right-transform.up);
                _sword.Reach(transform.TransformPoint(.071f,.842f,.55f),transform.right-transform.up);
                return;
            }
            _shield.Reach(transform.TransformPoint(-.27f,.52f,.41f),-transform.right);
            _sword.Reach(transform.TransformPoint(.27f,.36f,.54f),transform.right-transform.up);
        }

        public void Ride(Transform horse,float turn)
        {
            Sit(turn,horse.TransformPoint(-.22f,1.85f,.36f),horse.TransformPoint(.22f,1.85f,.36f),-11,mounted:true);
            _leftLeg.Reach(horse.TransformPoint(-.46f,.93f,.19f),transform.forward-transform.right*1.4f,true);
            _rightLeg.Reach(horse.TransformPoint(.46f,.93f,.19f),transform.forward+transform.right*1.4f,true);
        }

        public void Sit(float turn, Vector3 left, Vector3 right, float lean=0, bool grounded=false, float rest=0, bool mounted=false)
        {
            Neutral();
            _hips.position -= transform.up * (grounded?.77f:mounted?.34f:.44f);
            float breath=Mathf.Sin(1.75f*Time.time+6*_seed);
            _spine.Rotate(transform.right, 19 + lean - 11 * Mathf.Abs(turn) + breath, Space.World);
            _spine.Rotate(transform.up, 24 * turn, Space.World);
            if(Headgear) Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            if(grounded)
            {
                _leftLeg.Reach(transform.TransformPoint(-.155f,.15f,.72f),transform.up-transform.right*.42f,true);
                _rightLeg.Reach(transform.TransformPoint(.155f,.15f,.56f),transform.up+transform.right*.48f,true);
                _leftLeg.RollFoot(-32);
                _rightLeg.RollFoot(-22);
                _spine.Rotate(transform.forward,25*rest,Space.World);
                _head.Rotate(transform.up,30*turn,Space.World);
                _head.Rotate(transform.forward,21*rest,Space.World);
                _head.Rotate(transform.right,13*rest,Space.World);
            }
            else if(!mounted)
            {
                _leftLeg.Reach(transform.TransformPoint(-.24f,.12f,.46f), transform.forward - transform.right*.16f, true);
                _rightLeg.Reach(transform.TransformPoint(.24f,.12f,.4f), transform.forward + transform.right*.16f, true);
            }
            _shield.Reach(left, -transform.up - transform.right);
            _sword.Reach(right, -transform.up + transform.right);
        }

        internal void Skate(float phase,float speed)
        {
            float push=Mathf.Sin(phase)*speed;
            Neutral();
            _hips.position+=transform.right*(push*.115f)-transform.up*(.08f+.11f*speed);
            _spine.Rotate(transform.right,22*speed,Space.World);
            _spine.Rotate(transform.up,-14*push,Space.World);
            _leftLeg.Reach(transform.TransformPoint(-.17f-.2f*Mathf.Max(0,push),.12f,-push*.28f),transform.forward-transform.right*.25f,true);
            _rightLeg.Reach(transform.TransformPoint(.17f-.2f*Mathf.Min(0,push),.12f,push*.28f),transform.forward+transform.right*.25f,true);
        }

        sealed class Limb
        {
            readonly Transform _upper, _lower, _end, _body;
            readonly Quaternion _a, _b, _flat;
            readonly float _u, _v, _side;
            readonly FingerRig _hand;
            Vector3 _bend;

            public Limb(Animator a, B upper, B lower, B end)
            {
                _body = a.transform;
                _upper = a.GetBoneTransform(upper);
                _lower = a.GetBoneTransform(lower);
                _end = a.GetBoneTransform(end);
                if (end == B.RightHand || end == B.LeftHand)
                {
                    _side = end == B.RightHand ? 1 : -1;
                    _hand = new FingerRig(_end, _side, Mathf.Abs(_body.lossyScale.y));
                    Relax();
                }
                _a = _upper.localRotation;
                _b = _lower.localRotation;
                _flat = Quaternion.Inverse(a.transform.rotation) * _end.rotation;
                _u = Vector3.Distance(_upper.position, _lower.position);
                _v = Vector3.Distance(_lower.position, _end.position);
            }

            public Vector3 PalmOffset => _hand.Offset;
            public Vector3 Root => _upper.position;
            public Vector3 Knee => _lower.position;
            public float Side => _side;
            public float Upper => _u;
            public float Fore => _v;
            public float Length => _u + _v;
            public void TurnFoot(Quaternion facing) => _end.rotation = facing * _flat;

            /// <summary>A hand at rest on its forearm: the wrist hangs a little, the fingers curl more toward the little one.</summary>
            public void Ease(float palm, float curl, Vector3 down)
            {
                var forward = (Wrist - _lower.position).normalized;
                var inside = Vector3.ProjectOnPlane(-_side*_body.right, forward);
                if (inside.sqrMagnitude < .001f) inside = _body.forward;
                inside = Quaternion.AngleAxis(-_side*palm,forward) * inside;
                forward = Vector3.Slerp(forward,down,.16f);
                _hand.Relax(Quaternion.LookRotation(forward,inside),curl + .02f*Mathf.Sin(Time.time*1.3f + _side));
            }
            public Vector3 Wrist => _end.position;
            void Relax()
            {
                var forward = Wrist - _lower.position;
                var inside = Vector3.ProjectOnPlane(-_side*_body.right, forward);
                if (inside.sqrMagnitude < .001f) inside = _body.forward;
                _hand.Relax(Quaternion.LookRotation(forward,inside),.38f + .03f*Mathf.Sin(Time.time*1.3f + _side));
            }
            public void OpenPalm() => _hand.Pose(Quaternion.LookRotation(Wrist-_lower.position,_body.up),0);

            public void AlignPalm(Vector3 shaft, float radius = .017f)
            {
                var across = shaft.normalized;
                var reach = Vector3.ProjectOnPlane(Wrist - _lower.position, across);
                if (reach.sqrMagnitude < .0004f) reach = Vector3.ProjectOnPlane(Wrist-_upper.position,across);
                if (reach.sqrMagnitude < .0001f) reach = Vector3.Cross(across,_body.right);
                if (reach.sqrMagnitude < .0001f) reach = Vector3.Cross(across,_body.up);
                var inward = Vector3.Cross(reach,across);
                // Keep the thumb on the same end of the hilt through a backswing.
                inward *= _side;
                _hand.Pose(Quaternion.LookRotation(reach,inward),1,radius);
            }

            public void Hold(Vector3 centre, Vector3 shaft, float radius, Vector3 facing = default)
            {
                if (shaft.sqrMagnitude < .000001f) return;
                if (facing == default) AlignPalm(shaft,radius);
                else _hand.Pose(Quaternion.LookRotation(facing, Vector3.Cross(facing, shaft)),1,radius);
                var offset = PalmOffset;
                var rotation = _hand.Rotation;
                Solve(centre-offset,_bend);
                _hand.Rotation = rotation;
            }

            public void RollFoot(float pitch) => _end.Rotate(_body.right,pitch,Space.World);

            // Solve the triangle in the bend plane, clamping unreachable targets without stretching.
            public void Reach(Vector3 target, Vector3 bend, bool foot = false)
            {
                _bend = bend;
                Solve(target,bend);
                if (foot) _end.rotation = _body.rotation * _flat;
                else Relax();
            }

            void Solve(Vector3 target, Vector3 bend)
            {
                _upper.localRotation = _a;
                _lower.localRotation = _b;
                Vector3 delta = target - _upper.position;
                float d = Mathf.Clamp(delta.magnitude, Mathf.Abs(_u - _v) + .001f, _u + _v - .001f);
                Vector3 axis = delta.normalized;
                float x = (d * d + _u * _u - _v * _v) / (2 * d);
                Vector3 elbow = axis * x + Vector3.ProjectOnPlane(bend, axis).normalized * Mathf.Sqrt(Mathf.Max(0, _u * _u - x * x));
                _upper.rotation = Quaternion.FromToRotation(_lower.position - _upper.position, elbow) * _upper.rotation;
                _lower.rotation = Quaternion.FromToRotation(_end.position - _lower.position, axis * d - elbow) * _lower.rotation;
            }
        }
    }
}
