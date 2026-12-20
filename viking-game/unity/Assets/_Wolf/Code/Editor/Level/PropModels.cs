using UnityEditor;
using UnityEngine;
using F = Wolf.EditorTools.PlaceholderFigures;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Modelled props (viking-game/art/sculta): placed by the level builders, painted here by part name, no colliders.
    /// With a model missing, a plain disc stands in.
    /// </summary>
    public static class PropModels
    {
        public const string ShieldPath = "Assets/_Wolf/Art/Models/ShieldRound.obj";

        public static Material Bone => SandboxKit.Mat("M_ShieldBone", new Color(0.86f, 0.8f, 0.66f), 0.15f);
        public static Material Blood => SandboxKit.Mat("M_ShieldRed", new Color(0.55f, 0.09f, 0.07f), 0.15f);
        public static Material Iron => SandboxKit.Mat("M_Iron", new Color(0.24f, 0.24f, 0.26f), 0.5f);
        public static Material Rawhide => SandboxKit.Mat("M_Rawhide", new Color(0.42f, 0.3f, 0.18f), 0.1f);
        public static Material Seam => SandboxKit.Mat("M_ShieldSeam", new Color(0.18f, 0.12f, 0.08f), 0.05f);

        /// <summary>
        /// A round shield (0.84 m) at <paramref name="at"/> under <paramref name="parent"/>, its face (boss) toward the
        /// parent's local <paramref name="facing"/>. The boards alternate <paramref name="paintA"/> and <paramref name="paintB"/>.
        /// </summary>
        public static GameObject Shield(string name, Transform parent, Vector3 at, Quaternion facing, Material paintA, Material paintB)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ShieldPath);
            GameObject go;
            if (model == null)
            {
                Debug.LogWarning("[Props] " + ShieldPath + " is missing: a plain disc stands in");
                go = SandboxKit.Block(PrimitiveType.Cylinder, name, parent, Vector3.zero, Quaternion.Euler(90f, 0f, 0f), new Vector3(0.84f, 0.006f, 0.84f), paintA, false);
            }
            else
            {
                go = Object.Instantiate(model, parent);
                go.name = name;
                foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
                    r.sharedMaterial = Paint(r.gameObject.name, paintA, paintB);
            }
            go.transform.localPosition = at;
            go.transform.localRotation = facing;
            return go;
        }

        static Material Paint(string part, Material a, Material b)
        {
            if (part.StartsWith("board") && part.Length > 5 && int.TryParse(part.Substring(5), out int i)) return i % 2 == 0 ? a : b;
            switch (part)
            {
                case "boss": return Iron;
                case "rim": return Rawhide;
                case "grip": return F.Wood;
                default: return Seam;
            }
        }
    }
}
