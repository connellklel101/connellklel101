using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Scaled figures with a shared costume mesh, a body collider and separate props.
    /// </summary>
    public static class PlaceholderFigures
    {
        public static Material Haldwick => SandboxKit.Mat("M_HaldwickBlue", new Color(0.16f, 0.27f, 0.55f), 0.2f);
        public static Material Gold => SandboxKit.Mat("M_Gold", new Color(0.86f, 0.68f, 0.22f), 0.6f);
        public static Material OsricGreen => SandboxKit.Mat("M_OsricGreen", new Color(0.08f, 0.26f, 0.16f), 0.35f);
        public static Material Church => SandboxKit.Mat("M_Church", new Color(0.42f, 0.32f, 0.21f), 0.15f);
        public static Material Collar => SandboxKit.Mat("M_Accent", new Color(0.95f, 0.95f, 0.9f), 0.3f);
        public static Material Skin => SandboxKit.Mat("M_Skin", new Color(0.85f, 0.68f, 0.55f), 0.3f);
        public static Material Wood => SandboxKit.Mat("M_Wood", new Color(0.45f, 0.3f, 0.18f), 0.15f);
        public static Material Steel => SandboxKit.Mat("M_Steel", new Color(0.55f, 0.57f, 0.6f), 0.7f);
        public static Material Leofrun => SandboxKit.Mat("M_LeofrunDress", new Color(0.62f, 0.4f, 0.55f), 0.2f);
        public static Material Scop => SandboxKit.Mat("M_ScopTunic", new Color(0.5f, 0.3f, 0.12f), 0.2f);
        public static Material Merchant => SandboxKit.Mat("M_MerchantCloak", new Color(0.5f, 0.42f, 0.3f), 0.2f);
        public static Material Watch => SandboxKit.Mat("M_WatchCloak", new Color(0.12f, 0.18f, 0.32f), 0.2f);
        public static Material HoundCoat => SandboxKit.Mat("M_Hwita", new Color(0.92f, 0.9f, 0.86f), 0.25f);
        /// <summary>Raiders in the dark: shapes, never faces (act1 3, beat 7).</summary>
        public static Material Raider => SandboxKit.Mat("M_Raider", new Color(0.06f, 0.06f, 0.07f), 0.1f);
        public static Material Flame => SandboxKit.Mat("M_Flame", new Color(1f, 0.62f, 0.25f), 0.8f);

        /// <summary>A person <paramref name="height"/> metres tall at <paramref name="at"/>, facing <paramref name="yaw"/> degrees.</summary>
        public static GameObject Person(string name, Transform parent, Vector3 at, float yaw, float height, Material bodyMaterial)
        {
            float s = height / 1.8f;
            var root = SandboxKit.Group(name, parent);
            root.localPosition = at;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var body = SandboxKit.Group("Body",root).gameObject.AddComponent<CapsuleCollider>();
            body.center = Vector3.up * .9f*s;
            body.height = 1.8f*s;
            body.radius = .31f*s;
            if(Wardrobe.Armoured(root,bodyMaterial,s)) return root.gameObject;
            Folk.Dress(root,s);
            return root.gameObject;
        }

        /// <summary>A part fixed to a figure (a prop), without a collider.</summary>
        public static GameObject Prop(GameObject figure, PrimitiveType shape, string name, Vector3 at, Vector3 size, Material m, Vector3 euler = default)
            => SandboxKit.Block(shape, name, figure.transform, at, Quaternion.Euler(euler), size, m, false);

        /// <summary>The point over the head where prompts and markers sit.</summary>
        public static Transform PromptPoint(GameObject figure, float height)
        {
            var t = SandboxKit.Group("PromptAt", figure.transform);
            t.localPosition = new Vector3(0f, height + 0.35f, 0f);
            return t;
        }

        /// <summary>A lit lantern held out in the right hand, with its light.</summary>
        public static void Lantern(GameObject figure, float height)
        {
            float s = height / 1.8f;
            var lamp = SandboxKit.Group("Lantern",figure.transform).gameObject;
            lamp.transform.localPosition=new Vector3(.42f,.75f,.25f)*s;
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.7f, 0.4f);
            light.range = 7f;
            light.intensity = 2.2f;
            light.shadows = LightShadows.None;
        }

        /// <summary>Hwita: the white wolfhound, lying or standing.</summary>
        public static GameObject Hound(string name, Transform parent, Vector3 at, float yaw, bool lying)
        {
            var root = SandboxKit.Group(name, parent);
            root.localPosition = at;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            float y = lying ? 0.22f : 0.55f;
            SandboxKit.Block(PrimitiveType.Capsule, "Body", root, new Vector3(0f, y, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.36f, 0.5f, 0.36f), HoundCoat);
            SandboxKit.Block(PrimitiveType.Sphere, "Head", root, new Vector3(0f, y + 0.15f, 0.55f), Vector3.one * 0.26f, HoundCoat, false);
            SandboxKit.Block(PrimitiveType.Cube, "Snout", root, new Vector3(0f, y + 0.1f, 0.72f), new Vector3(0.12f, 0.1f, 0.18f), HoundCoat, false);
            var dog = new Carving();
            foreach(int s in new[]{-1,1})
            {
                dog.Tube(HoundCoat,new Vector3(.083f*s,y+.232f,.49f),new Vector3(.102f*s,y+.394f,.453f),.071f,0,7);
                dog.Box(Raider,new Vector3(.076f*s,y+.182f,.652f),.027f,.027f,.021f);
                if(lying) dog.Beam(HoundCoat,new Vector3(.113f*s,.124f,.23f),new Vector3(.134f*s,.085f,.71f),.115f);
            }
            dog.Box(Raider,new Vector3(0,y+.113f,.819f),.087f,.066f,.052f);
            dog.Tube(HoundCoat,new Vector3(0,y,-.398f),new Vector3(.214f,y-.123f,-.809f),.081f,.022f);
            dog.Tube(PropModels.Rawhide,new Vector3(0,y+.06f,.399f),new Vector3(0,y+.084f,.452f),.154f,.144f);
            dog.Save(lying?"HoundRest":"HoundWatch",root);
            if (!lying)
                foreach (var x in new[] { -0.12f, 0.12f })
                foreach (var z in new[] { -0.3f, 0.3f })
                    SandboxKit.Block(PrimitiveType.Cube, "Leg", root, new Vector3(x, 0.2f, z), new Vector3(0.08f, 0.4f, 0.08f), HoundCoat, false);
            return root.gameObject;
        }
    }
}
