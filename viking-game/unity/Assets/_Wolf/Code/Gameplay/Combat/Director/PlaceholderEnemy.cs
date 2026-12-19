using UnityEngine;
using Wolf.AI;
using Wolf.Player;

namespace Wolf.Combat
{
    /// <summary>
    /// A primitive enemy for scenes without art (tech 5.3 placeholder rule): a capsule body and a sphere head under a
    /// "Visual" pivot at the feet, a CharacterController and LocomotionMotor, a Combatant (which adds its hurtboxes and
    /// lock point), a WeaponSwing (which builds the weapon pivot with Tip and Base, and the shield) and an EnemyBrain.
    /// Built under <paramref name="parent"/>, which should be inactive so nothing wakes before the director arms it.
    /// </summary>
    public static class PlaceholderEnemy
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color Skin = new Color(0.85f, 0.68f, 0.55f);

        public static GameObject Build(EnemyArchetype a, Transform parent)
        {
            var go = new GameObject("Enemy " + a.Id);
            go.transform.SetParent(parent, false);
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            go.AddComponent<LocomotionMotor>();

            var visual = new GameObject("Visual").transform;
            visual.SetParent(go.transform, false);
            Part(PrimitiveType.Capsule, "Body", visual, new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.9f, 0.7f), a.Colour);
            Part(PrimitiveType.Sphere, "Head", visual, new Vector3(0f, 1.62f, 0f), new Vector3(0.3f, 0.3f, 0.3f), Skin);

            go.AddComponent<Combatant>();
            go.AddComponent<WeaponSwing>();
            go.AddComponent<EnemyBrain>().Visual = visual;
            return go;
        }

        static void Part(PrimitiveType shape, string name, Transform parent, Vector3 at, Vector3 size, Color colour)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localScale = size;
            var mpb = new MaterialPropertyBlock();
            mpb.SetColor(BaseColor, colour);
            go.GetComponent<Renderer>().SetPropertyBlock(mpb);
        }
    }
}
