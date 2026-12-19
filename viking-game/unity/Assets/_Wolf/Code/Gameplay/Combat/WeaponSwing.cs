using UnityEngine;

namespace Wolf.Combat
{
    /// <summary>
    /// Placeholder visuals so fights read with capsules (tech 5.3): swings the weapon pivot through draw-back,
    /// arc and recovery from the action state, raises the shield while guarding, and shows the telegraphs:
    /// a heavy lifts the weapon high with a pale glint, an unblockable holds it high glowing red-orange over a ring
    /// on the ground (the shape cue for colour-blind players). Builds primitive weapon, shield and ring when none
    /// are assigned, and hands the blade's sockets to the HitDetector. No text.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public sealed class WeaponSwing : MonoBehaviour
    {
        public Combatant Owner;
        [Tooltip("Turns at the shoulder; the blade points along its forward.")] public Transform Pivot;
        public Renderer Blade;
        public Transform Shield;
        [Tooltip("A flat ring at the feet, shown through an unblockable wind-up.")] public Transform Ring;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");
        static readonly Color Steel = new Color(0.55f, 0.57f, 0.6f), Glint = new Color(1f, 0.95f, 0.75f), Glow = new Color(1f, 0.35f, 0.08f);

        // Pivot poses (pitch, yaw, roll) at the right shoulder; the blade points along +z.
        static readonly Quaternion Rest = Quaternion.Euler(35f, 15f, 0f),
            LightBack = Quaternion.Euler(10f, 120f, 0f), LightThrough = Quaternion.Euler(15f, -75f, 0f),
            HighBack = Quaternion.Euler(-125f, 10f, 0f), HighThrough = Quaternion.Euler(65f, -5f, 0f),
            Reeling = Quaternion.Euler(-20f, 60f, 30f), Down = Quaternion.Euler(80f, 0f, 0f);

        static readonly Vector3 ShieldRest = new Vector3(-0.38f, 1.05f, 0.18f), ShieldUp = new Vector3(-0.12f, 1.35f, 0.45f),
            ShieldThrust = new Vector3(-0.08f, 1.3f, 0.8f), ShieldDropped = new Vector3(-0.4f, 0.75f, 0.25f);

        MaterialPropertyBlock _block;
        int _tell = -1; // 0 none, 1 glint, 2 glow

        void Awake()
        {
            if (Owner == null) Owner = GetComponentInParent<Combatant>();
            _block = new MaterialPropertyBlock();
            if (Pivot == null) BuildWeapon();
            if (Shield == null && Owner != null && Owner.HasShield) Shield = Part(PrimitiveType.Cylinder, "Shield", transform, ShieldRest, new Vector3(0.65f, 0.03f, 0.65f), new Color(0.45f, 0.3f, 0.18f)).transform;
            if (Ring == null) Ring = Part(PrimitiveType.Cylinder, "TellRing", transform, new Vector3(0f, 0.02f, 0f), new Vector3(1.8f, 0.005f, 1.8f), Glow).transform;
            Ring.gameObject.SetActive(false);
        }

        void BuildWeapon()
        {
            Pivot = new GameObject("WeaponPivot").transform;
            Pivot.SetParent(transform, false);
            Pivot.localPosition = new Vector3(0.32f, 1.35f, 0.1f);
            Pivot.localRotation = Rest;
            float reach = AttackDef.ReachOf(Owner != null ? Owner.Weapon : WeaponKind.Sword);
            float length = Mathf.Clamp(reach - 0.6f, 0.35f, 1.9f);
            Blade = Part(PrimitiveType.Cube, "Blade", Pivot, new Vector3(0f, 0f, 0.12f + length * 0.5f), new Vector3(0.05f, 0.08f, length), Steel);
            var bas = new GameObject("Base").transform;
            bas.SetParent(Pivot, false);
            bas.localPosition = new Vector3(0f, 0f, 0.15f);
            var tip = new GameObject("Tip").transform;
            tip.SetParent(Pivot, false);
            tip.localPosition = new Vector3(0f, 0f, 0.12f + length);
            var detector = Owner != null ? Owner.GetComponent<HitDetector>() : null;
            if (detector != null && detector.Tip == null) { detector.Tip = tip; detector.Base = bas; }
        }

        static Renderer Part(PrimitiveType shape, string name, Transform parent, Vector3 at, Vector3 size, Color colour)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            var mpb = new MaterialPropertyBlock();
            mpb.SetColor(BaseColor, colour);
            r.SetPropertyBlock(mpb);
            return r;
        }

        void Update()
        {
            if (Owner == null || Pivot == null) return;
            var m = Owner.Machine;
            var attack = Owner.CurrentAttack;
            bool high = attack != null && attack.Heavy;
            float t = Smooth(m.Progress);
            Quaternion want;
            switch (m.State)
            {
                case ActionState.Windup:
                case ActionState.Riposte: want = Quaternion.Slerp(Rest, high ? HighBack : LightBack, t); break;
                case ActionState.Active: want = Quaternion.Slerp(high ? HighBack : LightBack, high ? HighThrough : LightThrough, t); break;
                case ActionState.Recovery: want = Quaternion.Slerp(high ? HighThrough : LightThrough, Rest, t); break;
                case ActionState.Staggered:
                case ActionState.KnockedDown: want = Reeling; break;
                case ActionState.Dead: want = Down; break;
                default: want = Rest; break;
            }
            bool swinging = m.Attacking && attack != null && !attack.Shove;
            Pivot.localRotation = swinging ? want : Quaternion.Slerp(Pivot.localRotation, want, 1f - Mathf.Exp(-20f * Time.deltaTime));

            if (Shield != null)
            {
                Shield.gameObject.SetActive(Owner.ShieldUp && !Owner.IsDead);
                Vector3 at = Owner.ShieldHooked ? ShieldDropped
                    : attack != null && attack.Kind == AttackKind.Bash && m.State == ActionState.Active ? ShieldThrust
                    : Owner.Guarding ? ShieldUp : ShieldRest;
                Shield.localPosition = Vector3.Lerp(Shield.localPosition, at, 1f - Mathf.Exp(-25f * Time.deltaTime));
                Shield.localRotation = Quaternion.Euler(90f, Owner.Guarding ? 0f : -70f, 0f); // the disc faces forward when raised
            }

            bool winding = m.State == ActionState.Windup || (m.State == ActionState.Active && high);
            int tell = !winding || attack == null ? 0 : attack.Telegraph == TelegraphKind.Unblockable ? 2 : attack.Telegraph == TelegraphKind.Heavy ? 1 : 0;
            if (tell != _tell) ShowTell(tell);
        }

        void ShowTell(int tell)
        {
            _tell = tell;
            if (Ring != null) Ring.gameObject.SetActive(tell == 2);
            if (Blade == null) return;
            Color c = tell == 2 ? Glow : tell == 1 ? Glint : Steel;
            _block.SetColor(BaseColor, c);
            _block.SetColor(EmissionColor, tell == 0 ? Color.black : c * (tell == 2 ? 2f : 1.2f));
            Blade.SetPropertyBlock(_block);
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
