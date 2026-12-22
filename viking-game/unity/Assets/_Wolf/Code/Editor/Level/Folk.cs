using UnityEngine;
using UnityEditor;
using Wolf.Player;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    internal static class Folk
    {
        const string Dir="Assets/_Wolf/Art/Folk/";
        static T Load<T>(string id) where T:Object =>
            AssetDatabase.LoadAssetAtPath<T>(Dir+id) ?? throw new System.IO.FileNotFoundException(Dir+id);

        internal static Transform Hair(Transform parent,string id,params Material[] materials)
        {
            var t=Group(id,parent);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=Load<GameObject>(id+".obj").GetComponentInChildren<MeshFilter>().sharedMesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials.Length==0?new[]{Load<Material>(id+".mat")}:materials;
            return t;
        }

        public static (string id,string face,string hair,string beard,string coat,int dye) Look(Transform root,float scale)
        {
            string role=root.name=="Visual"?root.parent.name:root.name;
            int x=Mathf.RoundToInt(root.localPosition.x*100), z=Mathf.RoundToInt(root.localPosition.z*100);
            int choice=Mathf.Abs(x*37+z*61+root.GetSiblingIndex());
            var (face,hair,beard,coat)=role switch
            {
                "Player" or "Aldric" => ("Aldric","Youth","","Tunic"),
                "Eadric" => ("Hallbjorn","Brown","Brown","Noble"),
                "Aethelhard" => ("Wigmund","Silver","Silver","Habit"),
                "Ealhstan" => ("Wigmund","Monk","Silver","Habit"),
                "Harvester" or "Hild" => ("Gytha","Woman","","Dress"),
                "Reeve" => ("Cenwulf","Silver","Silver","Cloak"),
                "Skuli" => ("Radbod","Black","Fork","Cloak"),
                "Wilfrith" => ("Godric","Brown","","Noble"),
                "Cynewald" => ("Cenwulf","Black","Black","Noble"),
                "Bassa" => ("Scout","Flax","Stubble","Tunic"),
                "Ecgi" => ("Aldric","Youth","","Tunic"),
                "Oswig" => ("Wigmund","Monk","","Habit"),
                "Alfdis" or "Tette" => ("Leofrun","Woman","","Dress"),
                "Breguswith" or "Saethryth" or "Hunig" => ("Gytha","Woman","","Dress"),
                "Mildgyth" => ("Gytha","Woman","","Dress"),
                "Wilburh" => ("Leofrun","Woman","","Dress"),
                "Cudda" => ("Saxon","Flax","","Tunic"),
                "Kolbeinn" => ("Saxon","Flax","","Tunic"),
                "Hogni" => ("Thorvald","Black","Fork","Cloak"),
                "Beonna" => ("Godric","Brown","Stubble","Tunic"),
                "Ceolwine" => ("Cenwulf","Silver","Silver","Cloak"),
                "Ceolmund" => ("Cenwulf","Silver","Silver","Cloak"),
                "Gunnar" => ("Thorvald","Flax","Flax","Tunic"),
                "Shepherd" => ("Villager","Brown","Brown","Tunic"),
                "Clerk" => ("Wynstan","Monk","","Habit"),
                "Wulfhild" => ("Gytha","Woman","","Dress"),
                "Miller" => ("Godric","Silver","Silver","Cloak"),
                "Raider" => ("Scout","Flax","","Tunic"),
                "Woolwife" => ("Gytha","Woman","","Dress"),
                "Girl" or "Weaver" or "Asa" => ("Leofrun","Blonde","","Dress"),
                "Sacristan" => ("Wigmund","Monk","Monk","Habit"),
                "Hereswith" => ("Gytha","Woman","","Habit"),
                "Tosti" or "Child" => ("Saxon","Flax","","Tunic"),
                "Bersi" => ("Aldric","Youth","","Tunic"),
                "Cuthwine" => ("Scout","Brown","Stubble","Cloak"),
                "Saebald" => ("Villager","Brown","Brown","Noble"),
                "Saxon boy" => ("Saxon","Flax","","Tunic"),
                "AshbyElder" => ("Gytha","Woman","","Dress"),
                "AshbyChild" => ("Leofrun","Blonde","","Dress"),
                "Gytha" => ("Gytha","Woman","","Dress"),
                "Leofrun" => ("Leofrun","Blonde","","Dress"),
                "Brother Wynstan" => ("Wynstan","Monk","Monk","Habit"),
                "Brother" => (choice%2==0?"Wynstan":"Wigmund","Monk",choice%3==0?"":"Monk","Habit"),
                "Bishop_Wigmund" => ("Wigmund","Silver","Silver","Habit"),
                "Cenwulf" => ("Cenwulf","Silver","Silver","Noble"),
                "Arnbjorn" => ("Thorvald","Silver","Silver","Noble"),
                "Thorvald" => ("Thorvald","Silver","Silver","Cloak"),
                "Godric_Scop" => ("Godric","Flax","Flax","Cloak"),
                "Osric" => ("Osric","Black","Stubble","Tunic"),
                "Radbod" or "Radbod_Brazier" => ("Radbod","Black","Black","Cloak"),
                "Trader" => z switch
                {
                    -2200 => ("Villager","Brown","Brown","Noble"),
                    -1600 => ("Godric","Flax","Flax","Tunic"),
                    -1000 => ("Cenwulf","Silver","Silver","Cloak"),
                    -400 => ("Scout","Black","Fork","Noble"),
                    _ => ("Trader","Black","Black","Tunic")
                },
                "Hallbjorn" => ("Hallbjorn","Brown","Brown","Noble"),
                "Hooded stranger" => ("Osric","Brown","Stubble","Cloak"),
                "Hrolf's scout" or "Scout" or "Rear guard" => ("Scout","Brown","Stubble","Cloak"),
                "Captive" when scale<.91f => ("Saxon","Youth","","Tunic"),
                _ => ((choice%6) switch
                {
                    0 => ("Trader","Black","Black","Cloak"),
                    1 => ("Villager","Brown","Stubble","Tunic"),
                    2 => ("Guest","Brown","Brown","Noble"),
                    3 => ("Godric","Flax","Flax","Tunic"),
                    4 => ("Cenwulf","Silver","Silver","Cloak"),
                    _ => ("Scout","Black","Stubble","Tunic")
                })
            };
            if(role is "Captive" or "Villager") coat="Tunic";
            int dye=role switch
            {
                "Mildgyth" or "Kolbeinn" or "Cudda" or "Gunnar" or "Wulfhild" or "Tette" or "Bassa" or "Wilfrith" or "Eadric" or "Hereswith" or "Bersi" => 2,
                "Clerk" or "Miller" or "Alfdis" or "Breguswith" or "Cynewald" or "AshbyElder" or "Gytha" or "Thorvald" or "Aldric" or "Player" or "Cenwulf" => 1,
                "Bishop_Wigmund" or "Radbod" or "Radbod_Brazier" => 2,
                "Trader" => z switch { -2200 or 200 => 2, -1600 or -400 => 1, _ => 0 },
                "Guest" or "Captive" or "Villager" or "Brother" => choice/3%3,
                _ => 0
            };
            string id=role switch
            {
                "Arnbjorn" or "AshbyElder" or "AshbyChild" => role,
                "Hooded stranger" => "Osric883",
                "Guest" or "Brother" or "Villager" or "Captive" or "Trader" or "Scout" or "Rear guard" or "Hrolf's scout"
                    => $"{face}_{role.Replace(" ","").Replace("'","")}_{x}_{z}",
                _ => face
            };
            return (id,face,hair,beard,coat,dye);
        }

        public static void Dress(Transform root,float scale)
        {
            var (id,face,hair,beard,coat,dye)=Look(root,scale);
            // Their thighs are cut away under the long skirt.
            if(face is "Gytha" or "Leofrun" && coat is not ("Dress" or "Habit"))
                throw new System.InvalidOperationException(root.name+" needs a long garment");
            AddUlfr(root);
            var pose=root.GetComponentInChildren<UlfrPose>(true);
            pose.transform.localScale*=scale;
            pose.Companion=true;
            pose.FittedEyes=Load<GameObject>(face+"Eyes.obj").GetComponentInChildren<MeshFilter>().sharedMesh;
            pose.Groom=Hair(pose.transform,"hair"+hair);
            var tint=AssetDatabase.LoadAssetAtPath<Material>(Dir+id+"Locks.mat");
            if(tint) pose.Groom.GetComponent<MeshRenderer>().sharedMaterial=tint;
            if(root.name=="Hooded stranger")
                Hair(pose.Groom,"Hood",
                    AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"poly_wool_herringbone_1F2E52_21.mat"),
                    AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"poly_wool_herringbone_0F0F12_21.mat"),
                    AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"brown_leather_8A5C38_21.mat"));
            if(beard=="Fork")
            {
                var brass=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_FCB25C_41.mat");
                var wool=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"poly_wool_herringbone_702921_19.mat");
                var black=Load<Material>("beardsBlack.mat");
                Hair(pose.Groom,"Fork",black,brass);
                // Unity imports Cap in fur, trim, clasp, crown order.
                Hair(pose.Groom,"Cap",Load<Material>("beardsBrown.mat"),black,brass,wool);
            }
            else if(id=="Arnbjorn")Hair(pose.Groom,"beardsSilver",Load<Material>("ArnbjornBeard.mat"));
            else if(id=="Osric883")Hair(pose.Groom,"beardsStubble",Load<Material>("Osric883Beard.mat"));
            else if(beard!="") Hair(pose.Groom,"beards"+beard);
            var skin=pose.GetComponentInChildren<SkinnedMeshRenderer>(true);
            skin.sharedMesh=Load<Mesh>(face+".asset");
            skin.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Dir+id+".mat") ?? Load<Material>(face+".mat");
            PrefabUtility.RecordPrefabInstancePropertyModifications(skin);
            var garment=Group(coat,skin.transform).gameObject.AddComponent<SkinnedMeshRenderer>();
            garment.bones=skin.bones;
            garment.rootBone=skin.rootBone;
            garment.sharedMesh=Load<Mesh>(coat+".asset");
            garment.localBounds=skin.localBounds;
            garment.sharedMaterial=Load<Material>(coat+dye+".mat");
        }
    }
}
