using UnityEngine;
using Wolf.Combat;
using B = UnityEngine.HumanBodyBones;

namespace Wolf.Player
{
    // The combat simulation owns the weapon and shield. Pose the body after both have moved.
    public sealed class UlfrPose : MonoBehaviour
    {
        public bool Companion;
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
        float _phase, _stride, _crouch, _kick, _extend, _sprint, _lunge, _brace, _evade;
        Vector3 _direction = Vector3.forward;
        Quaternion _look;

        MeshRenderer _eyes;
        MaterialPropertyBlock _lid;
        System.Random _blinks;
        float _untilBlink, _irisRow;
        int _lidFrame = -1;

        internal UlfrPose Listener;
        Vector2 _attention;

        void FaceListener(float dt)
        {
            Vector3 to = transform.InverseTransformDirection(Listener._head.position - _head.position);
            Vector2 target = Vector2.zero;
            if (to.z > .1f && to.sqrMagnitude < 12.25f)
            {
                float weight = Mathf.SmoothStep(0, 1, 3.5f - to.magnitude);
                target.x = Mathf.Clamp(Mathf.Atan2(to.x, to.z)*Mathf.Rad2Deg, -36, 36)*weight;
                target.y = Mathf.Clamp(-Mathf.Atan2(to.y, new Vector2(to.x,to.z).magnitude)*Mathf.Rad2Deg, -16, 21)*weight;
            }
            _attention = Vector2.Lerp(_attention, target, 1-Mathf.Exp(-6*dt));
            _head.Rotate(transform.up, _attention.x, Space.World);
            _head.Rotate(transform.right, _attention.y, Space.World);
        }

        void Blink(float dt, bool dead)
        {
            _untilBlink -= dt;
            if (_untilBlink < -.24f) _untilBlink = 2.4f + 3.2f * (float)_blinks.NextDouble();
            // Eight columns per iris. The upper lid drops faster than it rises.
            float t = -_untilBlink;
            int frame = dead ? 7 : t <= 0 ? 0 : Mathf.RoundToInt(7 * Mathf.Clamp01(Mathf.Min(t / .075f, (.24f - t) / .13f)));
            if (_blinkShape>=0) _face.SetBlendShapeWeight(_blinkShape,100f*frame/7f);
            if (frame == _lidFrame) return;
            _lidFrame = frame;
            _lid.SetVector("_BaseMap_ST", new Vector4(.125f, .25f, frame * .125f, _irisRow));
            _eyes.SetPropertyBlock(_lid);
        }

        SkinnedMeshRenderer _face;
        int _speech, _blinkShape=-1, _lipShape=-1;
        float _voiceEnergy, _accent, _gesture, _strideReach;
        AudioSource _boots;
        LocomotionMotor _motor;
        Combatant _body;
        float _impactTime, _impactSide, _impactStrength;

        void OnEnable()
        {
            _body = GetComponentInParent<Combatant>();
            if (_body) _body.Hit += React;
        }

        void OnDisable()
        {
            if (_body) _body.Hit -= React;
            _impactStrength = 0;
        }

        void React(Combatant attacker, HitResult hit)
        {
            if (hit.Outcome==HitOutcome.Dodged || !attacker) return;
            _impactTime = 0;
            _impactSide = Vector3.Dot(transform.right,(attacker.transform.position-transform.position).normalized);
            _impactStrength = hit.DefenderStaggered ? 1 : hit.Damage>0 ? .76f : .31f;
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
            foreach (var coat in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (coat == body || !coat.sharedMesh) continue;
                int cut = coat.sharedMesh.GetBlendShapeIndex("Cut" + seed % 8);
                if (cut >= 0) coat.SetBlendShapeWeight(cut, 70 + seed / 8 % 31);
            }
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
            Blink(0f, false);
            eyes.transform.SetParent(_head,true);
            if (!Groom && !FittedEyes && !Companion)
                Groom = Instantiate(Resources.Load<GameObject>("UlfrGroom"), transform, false).transform;
            if (Groom)
            {
                Groom.SetParent(_head,true);
                foreach (var locks in Groom.GetComponentsInChildren<MeshRenderer>(true)) AddStrands(locks);
            }
            if(transform.parent && transform.parent.name=="AshbyChild")_head.localScale*=1.24f;
            if(Brooches) Brooches.SetParent(a.GetBoneTransform(B.Chest) ?? a.GetBoneTransform(B.Spine),true);
            if(Headgear)
            {
                _headOffset=_head.InverseTransformPoint(Headgear.position);
                _headRotation=Quaternion.Inverse(_head.rotation)*Headgear.rotation;
            }
            _hips = a.GetBoneTransform(B.Hips);
            _spine = a.GetBoneTransform(B.Spine);
            _rest = _hips.localPosition;
            _upright = _spine.localRotation;
            _leftLeg = new Limb(a, B.LeftUpperLeg, B.LeftLowerLeg, B.LeftFoot);
            _rightLeg = new Limb(a, B.RightUpperLeg, B.RightLowerLeg, B.RightFoot);
            _sword = new Limb(a, B.RightUpperArm, B.RightLowerArm, B.RightHand);
            _shield = new Limb(a, B.LeftUpperArm, B.LeftLowerArm, B.LeftHand);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            float speed=Companion ? (transform.position-_previous).magnitude/Mathf.Max(.0001f,dt):_move.Speed;
            Vector3 step=transform.InverseTransformDirection(transform.position-_previous);
            step.y=0;
            if(step.sqrMagnitude>.000001f) _direction=Vector3.Lerp(_direction,step.normalized,1-Mathf.Exp(-16*dt));
            _previous=transform.position;
            if (dt > 0) _crouch = Mathf.SmoothDamp(_crouch, _move && _move.Crouched ? 1 : 0, ref _crouchVelocity, .115f, Mathf.Infinity, dt);
            float low = Mathf.SmoothStep(0,1,_crouch);
            if (_move && dt>0) speed=_move.Locked && step.magnitude<.12f ? step.magnitude/dt : Mathf.Min(speed,step.magnitude/dt);
            _stride = Mathf.MoveTowards(_stride, Mathf.Clamp01(speed / 4), dt * 6);
            bool running = _move ? _move.Gait == Gait.Sprint : speed>4.6f;
            if (dt > 0) _sprint = Mathf.SmoothDamp(_sprint, running ? Mathf.InverseLerp(2,5,speed) : 0, ref _sprintVelocity, .082f, Mathf.Infinity, dt);
            // Half a stride carries one planted boot from in front of the hip to behind it.
            float distance = step.magnitude;
            float reach = Mathf.Lerp(.31f,.49f,Mathf.InverseLerp(0,4,speed)) + .11f*_sprint - .075f*_crouch;
            _strideReach = Mathf.MoveTowards(_strideReach, Mathf.Min(reach,speed*.26f),dt*3);
            float previous = _phase;
            if (distance < 1 && dt > 0)
                _phase = Mathf.Repeat(_phase + Mathf.Min(.76f,distance * Mathf.PI / (2 * reach)), 2 * Mathf.PI);
            if (!Companion && _motor && _motor.Grounded && _move && !_move.Locked && !_move.CombatLocked && speed>.25f &&
                (_phase<previous || (previous<Mathf.PI && _phase>=Mathf.PI))) Footfall();
            _accent = Mathf.MoveTowards(_accent,_voiceEnergy,dt*(_voiceEnergy>_accent?5:2.6f));
            _gesture = Mathf.Lerp(_gesture,Mathf.Clamp01(_accent*2),1-Mathf.Exp(-dt*4));
            var fighter = _gear && _gear.enabled ? _gear.Owner : null;
            if(OnRoad && _gear && !_gear.enabled && _gear.Pivot && _gear.Pivot.gameObject.activeSelf)
                WearBlade(.025f+.38f*_crouch);
            Blink(dt, fighter && fighter.IsDead);
            float twist = 0, lean = 0;
            _kick = _extend = 0;
            _evade = fighter && fighter.State==ActionState.Dodging ? Mathf.Sin(fighter.Machine.Progress*Mathf.PI) : 0;
            _brace = Mathf.MoveTowards(_brace,fighter && fighter.Guarding ? 1 : 0,dt*9);
            float advance = 0;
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
                else if (attack.Kind==AttackKind.Bash) lean=9*load;
                else
                {
                    // Transfer weight onto the front foot before the edge crosses the body.
                    advance=wind ? -.32f*t : recover ? 1-t : Mathf.SmoothStep(-.32f,1,Mathf.Min(1,t*1.65f));
                    lean=(attack.Heavy ? 10 : 6)*advance;
                    twist=(attack.Heavy ? -10 : -24)*stroke;
                }
            }
            _lunge = Mathf.MoveTowards(_lunge,advance,dt*12);
            float cast=0, loadArm=0;
            if (HeldKnife)
            {
                cast=Mathf.SmoothStep(0,1,ThrowTime/.08f);
                loadArm=ThrowTime<0 ? Mathf.SmoothStep(0,1,1+ThrowTime/.2f) : 1-Mathf.SmoothStep(0,1,(ThrowTime-.11f)/.29f);
                twist=(18-38*cast)*loadArm;
                lean=11*cast*loadArm;
            }
            float beat=Mathf.Clamp01(_strideReach*2.4f)*Mathf.Cos(_phase);
            float weight = Mathf.Sin(_phase) * _stride;
            float emphasis = _accent * Mathf.Sin(4.1f*Time.time + TablePhase);
            twist += emphasis*3.5f + 8*Toast;
            lean += _accent*2 - 4*Toast;
            // The shock travels from the torso to the head. Leave the combat sweep and root untouched.
            _impactTime += dt;
            float recoil = _impactStrength * Mathf.SmoothStep(0,1,_impactTime/.068f)
                * (1-Mathf.SmoothStep(0,1,(_impactTime-.068f)/.29f));
            lean -= 11*recoil;
            twist += 15*_impactSide*recoil;
            float breath=Mathf.Sin(Time.time*2+TablePhase+TableSide);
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
            float drop = .025f + (.31f*transform.lossyScale.y) * low + _stride * (.065f + .035f * Mathf.Cos(2 * _phase));
            drop += .052f*recoil+.041f*_brace+.04f*Mathf.Abs(_lunge)+.099f*_evade+.019f*_sprint*Mathf.Cos(2*_phase);
            _hips.localPosition = _rest;
            _hips.position += transform.forward*(.079f*_lunge-.083f*low)+transform.right*(-.045f*weight-.075f*_kick) - transform.up*(drop-.005f*breath);
            _spine.localRotation = _upright;
            float pitch=5*_stride+26*low+breath*.8f+lean+10*_sprint+6*_brace+10*_evade;
            float turn=twist+(6+5*_sprint)*beat+8*_brace;
            _spine.Rotate(transform.right,pitch,Space.World);
            _spine.Rotate(transform.up,turn,Space.World);
            _head.localRotation=_look;
            _head.Rotate(transform.up,-.78f*turn,Space.World);
            _head.Rotate(transform.right,-.72f*pitch+3.5f*emphasis-5*Toast,Space.World);
            _head.Rotate(transform.forward,1.7f*emphasis+7*recoil*_impactSide,Space.World);
            if(TableSide!=0)
            {
                _head.Rotate(transform.up,43*TableSide*glance,Space.World);
                _head.Rotate(transform.right,6*(1-glance)+4*gesture*breath,Space.World);
            }
            if (Listener && Listener._head && Listener.isActiveAndEnabled) FaceListener(dt);
            if(Headgear) Headgear.SetPositionAndRotation(_head.TransformPoint(_headOffset),_head.rotation*_headRotation);
            Step(_leftLeg, -1);
            Step(_rightLeg, 1);

            Vector3 down = -transform.up;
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
            bool stowed=!Companion && fighter && fighter.Team==Team.Player && !fighter.Practice && fighter.CanAct &&
                !fighter.Guarding && Wolf.Core.Services.TryGet(out Wolf.Core.GameModeService modes) &&
                modes.Current==Wolf.Core.GameMode.Explore;
            if(stowed && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy)
            {
                WearBlade(drop);
            }
            if(Companion || OnRoad || stowed || (_move && _move.Locked && !_gear))
            {
                float sway=.19f*beat*(1-.65f*_sprint)*(1-.55f*low);
                Vector3 hand=transform.TransformPoint(.34f,InRanks?1.04f:.944f,InRanks?.214f:.152f+sway);
                Vector3 off=transform.TransformPoint(-.329f,InRanks?1.06f:.934f,InRanks?.296f:.143f-sway);
                hand += (transform.up*.19f+transform.forward*(.08f+.23f*beat))*_sprint;
                off += (transform.up*.19f+transform.forward*(.08f-.23f*beat))*_sprint;
                Vector3 tuck=transform.TransformVector(0,-.17f*low+.085f*_sprint,.15f*low);
                hand+=tuck;
                off+=tuck;
                if(Companion && TableSide==0 && !InRanks && (!_gear || Toast>0))
                {
                    float cadence = Time.time*2.15f + _irisRow*12 + transform.position.x*.3f;
                    float sweep = Mathf.Sin(cadence);
                    float express = Mathf.Max(Toast,_gesture*(.52f+.22f*sweep));
                    off = Vector3.Lerp(off,transform.TransformPoint(-.35f+.08f*sweep,1.15f,.41f),
                        _gesture*(.33f-.23f*sweep));
                    hand = Vector3.Lerp(hand,transform.TransformPoint(.47f,1.34f+.44f*Toast+.08f*sweep,.42f+.04f*Mathf.Cos(cadence)),express);
                    off += transform.forward*.14f*_accent + transform.up*.13f*Toast;
                }
                if(gesture>0)
                {
                    // Lift the fingertips clear of the table before reaching forward.
                    var target=transform.TransformPoint(TableSide*.37f,1.26f+.05f*breath,.14f+.19f*gesture);
                    if(TableSide>0) hand=Vector3.Lerp(hand,target,gesture);
                    else off=Vector3.Lerp(off,target,gesture);
                }
                if (fighter && fighter.Practice)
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
                    _gear.Shield.SetPositionAndRotation(transform.TransformPoint(0,1.18f-drop,-.29f-.05f*low),transform.rotation*Quaternion.Euler(90-pitch,180,0));
                else if(_gear && _gear.enabled && _gear.Pivot && _gear.Pivot.gameObject.activeInHierarchy)
                {
                    hand=_gear.Pivot.position-_gear.Pivot.forward*.085f;
                    if(_gear.Shield && _gear.Shield.gameObject.activeInHierarchy)
                        off=_gear.Shield.position-_gear.Shield.up*.20f;
                }
                _sword.Reach(hand,down+transform.right-transform.forward);
                _shield.Reach(off,down-transform.right-transform.forward);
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
            _gear.ShieldOffset = transform.InverseTransformVector(offset) + _sprint*new Vector3(-.042f,.084f,-.094f*beat);
            float draw=Mathf.SmoothStep(0,1,-2*Vector3.Dot(_gear.Pivot.forward,transform.forward));
            _sword.Reach(_grip.position - _gear.Pivot.forward*(.105f+.083f*draw) + transform.right * .03f + down * .04f - transform.forward*.065f,
                down + transform.right * .8f - transform.forward);
            _sword.Hold(_grip.position,_gear.Pivot.forward,.018f);
            var shift = _sword.Wrist + _sword.PalmOffset - _grip.position;
            _grip.position += shift;
            blade.position += shift;
            if (_axe && _axe.gameObject.activeSelf) _axe.position += shift;
            _shield.Reach(_gear.Shield.position - _gear.Shield.up * .20f,
                down - transform.right - transform.forward);
            if (_gear.Shield.gameObject.activeInHierarchy)
            {
                var centre = _gear.Shield.position - _gear.Shield.up*.1f;
                _shield.Hold(centre,_gear.Shield.forward,.016f,_gear.Shield.up);
                _gear.Shield.position += _shield.Wrist + _shield.PalmOffset - centre;
            }
        }

        void WearBlade(float drop)
        {
            // Clear the left thigh as the knee turns out in a crouch.
            _gear.Pivot.SetPositionAndRotation(transform.TransformPoint(-.24f-.075f*_crouch,.98f-drop,.06f),
                Quaternion.LookRotation(-transform.forward*.72f-transform.up*.66f-transform.right*.11f,transform.right));
            if(_grip)_grip.localPosition=_gripRest;
            var steel=_gear.Blade.transform;
            steel.localPosition=Vector3.forward*(.12f+.5f*steel.localScale.z);
            if(_axe)_axe.localPosition=Vector3.forward*(steel.localScale.z-.03f);
        }

        public void Recline(float time,float fallen=0)
        {
            float breath=Mathf.Sin(time*1.64f);
            _hips.localPosition=_rest;
            _spine.localRotation=_upright;
            _spine.Rotate(transform.right,1.6f+breath*.76f,Space.World);
            _head.localRotation=_look;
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
            _hips.localPosition=_rest;
            _hips.position-=transform.up*(.48f*knee*(1-pitch));
            _spine.localRotation=_upright;
            _spine.Rotate(transform.right,25*knee*(1-pitch),Space.World);
            _head.localRotation=_look;
            _head.Rotate(transform.up,-68*pitch,Space.World);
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
            _hips.localPosition=_rest;
            _hips.position-=transform.up*.47f;
            _spine.localRotation=_upright;
            _spine.Rotate(transform.right,29,Space.World);
            _spine.Rotate(transform.up,turn,Space.World);
            _head.localRotation=_look;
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
            _hips.localPosition = _rest;
            _hips.position -= transform.up * (grounded?.77f:mounted?.34f:.44f);
            _head.localRotation=_look;
            _spine.localRotation = _upright;
            _spine.Rotate(transform.right, 19 + lean - 11 * Mathf.Abs(turn), Space.World);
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
            _hips.localPosition=_rest;
            _hips.position+=transform.right*(push*.115f)-transform.up*(.08f+.11f*speed);
            _spine.localRotation=_upright;
            _spine.Rotate(transform.right,22*speed,Space.World);
            _spine.Rotate(transform.up,-14*push,Space.World);
            _leftLeg.Reach(transform.TransformPoint(-.17f-.2f*Mathf.Max(0,push),.12f,-push*.28f),transform.forward-transform.right*.25f,true);
            _rightLeg.Reach(transform.TransformPoint(.17f-.2f*Mathf.Min(0,push),.12f,push*.28f),transform.forward+transform.right*.25f,true);
        }

        void Step(Limb leg, int side)
        {
            float lift = Mathf.Max(0, side * Mathf.Sin(_phase)) * _stride;
            float cycle = Mathf.Repeat(_phase+(side<0?Mathf.PI:0),Mathf.PI*2)/Mathf.PI;
            float travel = cycle<1 ? Mathf.SmoothStep(-1,1,cycle) : 3-2*cycle;
            // Short lateral steps leave room between the boots when circling a target.
            Vector3 foot=new Vector3(side*.164f+.116f*_direction.x*travel*Mathf.Clamp01(_strideReach*3),
                .121f+lift*(.16f+.16f*_sprint), .022f+_strideReach*_direction.z*travel);
            foot.z += side*(.095f*_brace+.15f*_lunge);
            foot.x += side*(.084f*_evade+.041f*_crouch);
            foot.y -= .06f*lift*_crouch;
            foot.z -= .087f*_sprint*lift;
            if(side>0)
                foot=Vector3.Lerp(foot,new Vector3(.19f,.49f,.29f),_kick)+new Vector3(0,.22f,.48f)*_extend;
            leg.Reach(transform.TransformPoint(foot),transform.forward + side*.13f*transform.right,true);
            leg.RollFoot((14+23*_sprint)*lift*side*Mathf.Cos(_phase)+18*_sprint*lift-(side>0?16*_extend:0));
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
            public Vector3 Wrist => _end.position;
            void Relax()
            {
                var forward = Wrist - _lower.position;
                var inside = Vector3.ProjectOnPlane(-_side*_body.right, forward);
                if (inside.sqrMagnitude < .001f) inside = _body.forward;
                _hand.Pose(Quaternion.LookRotation(forward,inside),.15f + .042f*Mathf.Sin(Time.time*2 + _side));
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
