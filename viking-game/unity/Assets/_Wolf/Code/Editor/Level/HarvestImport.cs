using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using Wolf.Combat;
using Wolf.AI;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class HarvestImport
    {
        const string Enemies="Assets/_Wolf/Content/Enemies/";

        // Blender writes position and UV pairs in game coordinates, then indexed triangles.
        static void Import(string folder,string name)
        {
            using var input=new BinaryReader(File.OpenRead(Path.Combine(folder,name+".mesh")));
            int count=input.ReadInt32(),indices=input.ReadInt32();
            if(count<=0 || indices<=0 || indices%3!=0 || 8L+20L*count+4L*indices!=input.BaseStream.Length)
                throw new InvalidDataException(name);
            var points=new Vector3[count];
            var uv=new Vector2[count];
            var triangles=new int[indices];
            for(int i=0;i<count;i++)
            {
                points[i]=new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle());
                if(!float.IsFinite(points[i].sqrMagnitude+uv[i].sqrMagnitude))throw new InvalidDataException(name);
            }
            for(int i=0;i<indices;i++)
            {
                triangles[i]=input.ReadInt32();
                if((uint)triangles[i]>=count)throw new InvalidDataException(name);
            }
            string path="Assets/_Wolf/Art/Placeholder/"+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)
            {
                mesh=new Mesh {name=name};
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.indexFormat=count>65535?IndexFormat.UInt32:IndexFormat.UInt16;
            mesh.vertices=points;
            mesh.uv=uv;
            mesh.triangles=triangles;
            mesh.RecalculateNormals();
            if(name is "Barley" or "FirCrown")
            {
                var normals=mesh.normals;
                for(int i=0;i<count;i++)
                {
                    var n=normals[i];
                    if(n.y<0)n=-n;
                    normals[i]=(n+Vector3.up*.74f).normalized;
                }
                mesh.normals=normals;
            }
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            Debug.Log($"[Harvest] {name} {count} vertices, {mesh.bounds}");
        }

        static void Raider(bool leader)
        {
            string source=leader?"Raider_Fireguard":"Grim";
            var a=AssetDatabase.LoadAssetAtPath<EnemyArchetype>(Enemies+(leader?"arch_raider_leader":"arch_raider")+".asset");
            var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Enemies+source+".prefab"));
            try
            {
                go.name=leader?"ArenaHuskarl":"ArenaSwordsman";
                var swing=go.GetComponent<WeaponSwing>();
                var pivot=swing.Pivot;
                var fighter=go.GetComponent<Combatant>();
                fighter.Weapon=a.Weapon;
                fighter.HasShield=a.HasShield;
                fighter.Helmet=a.Helmet;
                fighter.Armour=a.Armour;
                float tip=AttackDef.ReachOf(a.Weapon)-.48f;
                var detector=go.GetComponent<HitDetector>();
                if(leader)
                {
                    UnityEngine.Object.DestroyImmediate(swing.Shield.gameObject);
                    swing.Shield=null;
                    var pole=pivot.Find("Haft");
                    pole.localScale=new Vector3(1,tip/detector.Tip.localPosition.z,1);
                    var axe=pivot.Find("Axe head");
                    axe.localPosition=Vector3.forward*(tip-.15f);
                    axe.localScale*=1.23f;
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(pivot.Find("Haft").gameObject);
                    UnityEngine.Object.DestroyImmediate(pivot.Find("Axe head").gameObject);
                    float length=tip-.12f;
                    swing.Blade=Block(PrimitiveType.Cube,"Blade",pivot,Vector3.forward*(.12f+.5f*length),
                        new Vector3(.05f,.08f,length),PropModels.Iron,false).GetComponent<Renderer>();
                    Block(PrimitiveType.Cube,"Grip",pivot,Vector3.forward*.02f,new Vector3(.04f,.04f,.22f),PropModels.Rawhide,false);
                    LevelDetail.Forge(swing);
                    foreach(var part in go.GetComponentsInChildren<Transform>())
                        if(part.name.StartsWith("Helm_"))part.gameObject.SetActive(false);
                }
                detector.Tip.localPosition=Vector3.forward*tip;
                a.Prefab=PrefabUtility.SaveAsPrefabAsset(go,Enemies+go.name+".prefab");
                if(!a.Prefab)throw new InvalidDataException(go.name);
                EditorUtility.SetDirty(a);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        internal static void Fit(GameObject prop,string mesh,string material)
        {
            prop.GetComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Wolf/Art/Placeholder/"+mesh+".asset");
            prop.GetComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Wolf/Art/"+material+".mat");
        }

        public static void Apply()
        {
            string folder=Environment.GetEnvironmentVariable("WOLF_HARVEST");
            foreach(string name in new[]{"Barley","FirCrown","ShipMail","CleaningRod","RiverPebble","FlourBundles"})Import(folder,name);
            Raider(false);
            Raider(true);
            SurfaceRelief.Apply();
        }
    }
}
