using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Modelled props (Sculta boards with Blender fittings): placed by the level builders, painted here by part name, no colliders.
    /// With a model missing, a plain disc stands in.
    /// </summary>
    public static class PropModels
    {
        public const string ShieldPath = "Assets/_Wolf/Art/Models/ShieldBound.obj";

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
                {
                    var color = Paint(r.gameObject.name, paintA, paintB);
                    if (r.name.StartsWith("board"))
                    {
                        var filter=r.GetComponent<MeshFilter>();
                        string path=Surfaces.Dir+"/ShieldBound_"+r.name+".asset";
                        var panel=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                        if(!panel)
                        {
                            // The source OBJ has no UVs. Map the boards in their shared local plane.
                            panel=Object.Instantiate(filter.sharedMesh);
                            float start=(r.name[5]-'0')*.381966f;
                            panel.uv=System.Array.ConvertAll(panel.vertices,v=>new Vector2(v.x+.5f,v.y+.5f+start));
                            panel.RecalculateTangents();
                            SandboxBuilder.EnsureFolder(Surfaces.Dir);
                            AssetDatabase.CreateAsset(panel,path);
                        }
                        filter.sharedMesh=panel;
                        color=FieldArt.Surface("medieval_wood",color.GetColor("_BaseColor"),.26f);
                    }
                    r.sharedMaterial = color;
                }
            }
            go.transform.localPosition = at;
            go.transform.localRotation = facing;
            return go;
        }

        internal static Transform ArmShield(Transform holder, Material paint)
        {
            var pivot=SandboxKit.Group("Shield",holder);
            pivot.localPosition=new Vector3(-.38f,1.05f,.18f);
            var board=Shield("Round shield",pivot,Vector3.zero,Quaternion.Euler(-90,0,0),paint,Bone);
            board.transform.localScale*=.79f;
            // Wall hooks need the folded grip. Open the hand clearance on carried shields.
            var handle=board.transform.Find("grip");
            if(handle) handle.localScale=new Vector3(1,1,2.5f);
            return pivot;
        }

        static Material Paint(string part, Material a, Material b)
        {
            if (part.StartsWith("board") && part.Length > 5 && int.TryParse(part.Substring(5), out int i)) return i % 2 == 0 ? a : b;
            switch (part)
            {
                case "boss":
                    var forged=FieldArt.Surface("shield_iron",Color.white,.51f,false,false);
                    forged.SetFloat("_Metallic",.68f);
                    return forged;
                case "studs":
                    var brass=SandboxKit.Mat("M_ShieldStuds",new Color(.72f,.49f,.25f),.58f);
                    brass.SetFloat("_Metallic",.78f);
                    brass.enableInstancing=true;
                    return brass;
                case "rim": return FieldArt.Surface("brown_leather",new Color(.78f,.61f,.48f),.28f);
                case "grip": return FieldArt.Surface("medieval_wood",new Color(.78f,.61f,.46f),.24f);
                case "lacing": return Rawhide;
                default: return Seam;
            }
        }
    }
}
