using UnityEngine;
using UnityEditor;
using Wolf.Player;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    // The cast shares a skeleton, but each body preserves its own rest shape and atlas.
    internal static class CastModels
    {
        const string Dir="Assets/_Wolf/Art/Cast/";
        const string Ranks="Assets/_Wolf/Art/Ranks/";
        static T Asset<T>(string file,string dir=Dir) where T:Object =>
            AssetDatabase.LoadAssetAtPath<T>(dir+file) ?? throw new System.IO.FileNotFoundException(dir+file);

        static Transform Detail(Transform parent,string id,string dir=Dir)
        {
            var source=Asset<GameObject>(id+".obj",dir).GetComponentInChildren<MeshFilter>();
            var t=Group(id,parent);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=source.sharedMesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Asset<Material>(id+".mat",dir);
            return t;
        }

        public static void Rank(UlfrPose pose,string role,int slot)
        {
            // Neighbours cycle through four different profiles before repeating.
            int look=role switch
            {
                "Watchman Geir"=>3, "Watchman Rolf"=>8, "Watchman Ketil"=>6,
                "Saxon guard"=>11, "Fyrdman"=>2, "FyrdmanSpear"=>5,
                _ => (slot*5+role.Length*3)%16
            };
            string face=(look%4) switch {0=>"Russet",1=>"Dark",2=>"Flax",_=>"Iron"};
            var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
            skin.sharedMesh=Asset<Mesh>(face+".asset",Ranks);
            skin.sharedMaterial=Asset<Material>(face+(look/4)+".mat",Ranks);
            pose.FittedEyes=Asset<GameObject>(face+"Eyes.obj",Ranks).GetComponentInChildren<MeshFilter>().sharedMesh;
            pose.Groom=Detail(pose.transform,face+"Beard",Ranks);
            if(role is "Oarsman" or "Slinger")
                Folk.Hair(pose.Groom,"hair"+(face switch { "Russet"=>"Brown","Iron"=>"Silver","Dark"=>"Black",_=>face }));
            EditorUtility.SetDirty(pose);
            PrefabUtility.RecordPrefabInstancePropertyModifications(skin);
        }

        public static void Fit(UlfrPose pose,string role)
        {
            if(role=="GreyJarl") role="Sigtrygg";
            if(role=="Father") role="Eadwulf";
            var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
            skin.sharedMesh=Asset<Mesh>(role+".asset");
            skin.sharedMaterial=Asset<Material>(role+".mat");
            pose.Companion=true;
            pose.FittedEyes=Asset<GameObject>(role+"Eyes.obj").GetComponentInChildren<MeshFilter>().sharedMesh;
            pose.Groom=Detail(pose.transform,role+(role=="Eydis"?"Hair":"Beard"));
            if(role=="Eadwulf") Folk.Hair(pose.Groom,"hairBlack");
            pose.Brooches=Detail(pose.transform,role+"Clasps");
            EditorUtility.SetDirty(pose);
            PrefabUtility.RecordPrefabInstancePropertyModifications(skin);
        }

        public static void AddEydis(Transform root,float scale)
        {
            AddUlfr(root);
            var pose=root.GetComponentInChildren<UlfrPose>(true);
            pose.transform.localScale*=scale;
            pose.InRanks=root.Find("Spear");
            Fit(pose,"Eydis");
        }

        public static Transform ShipHelm(Transform parent)
        {
            var t=Group("Iron cap",parent);
            t.localPosition=Vector3.up*.012f;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Surfaces.Dir+"/Helm_silver.asset");
            Material Surface(string id)=>AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+id+".mat");
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=new[]{
                Surface("shield_iron_C2CFDB_45"),Surface("shield_iron_FCB25C_41"),Surface("brown_leather_8F6B54_27")};
            return t;
        }
    }
}
