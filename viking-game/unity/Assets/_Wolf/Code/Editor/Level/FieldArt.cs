using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Wolf.EditorTools
{
    // Prepared assets are checked in. This import is only needed when replacing a source scan.
    internal static class FieldArt
    {
        public const string Folder="Assets/_Wolf/Art/Field/";
        public static void Pack()
        {
            string root=System.Environment.GetEnvironmentVariable("WOLF_SCANS");
            if(!Directory.Exists(root)) throw new DirectoryNotFoundException("Set WOLF_SCANS to the Poly Haven source folder.");
            Texture2D Load(string path)
            {
                var t=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
                if(!ImageConversion.LoadImage(t,File.ReadAllBytes(path))) throw new IOException(path);
                return t;
            }

            void PackSet(string name,string diffuse,string normal,string alpha=null)
            {
                string output=Folder+name+".png";
                var d=Load(diffuse);
                var colors=d.GetPixels32();
                if(!string.IsNullOrEmpty(alpha))
                {
                    var a=Load(alpha);
                    var mask=a.GetPixels32();
                    bool rough=alpha.EndsWith("Rough.jpg");
                    for(int i=0;i<colors.Length;i++)
                    {
                        int x=(i%d.width)*a.width/d.width,y=i/d.width*a.height/d.height;
                        byte v=mask[y*a.width+x].r;
                        colors[i].a=rough?(byte)(255-v):v;
                    }
                    Object.DestroyImmediate(a);
                }
                var packed=new Texture2D(d.width,d.height,TextureFormat.RGBA32,false,true);
                packed.SetPixels32(colors);
                packed.Apply();
                File.WriteAllBytes(output,packed.EncodeToPNG());
                Object.DestroyImmediate(d);
                Object.DestroyImmediate(packed);
                string bump=Folder+name+"_Normal"+Path.GetExtension(normal);
                File.Copy(normal,bump,true);
                foreach(string path in new[]{output,bump})
                {
                    AssetDatabase.ImportAsset(path);
                    var imp=(TextureImporter)AssetImporter.GetAtPath(path);
                    imp.textureType=path==bump?TextureImporterType.NormalMap:TextureImporterType.Default;
                    imp.anisoLevel=8;
                    imp.alphaIsTransparency=path==output && alpha!=null && !alpha.EndsWith("Rough.jpg");
                    imp.SaveAndReimport();
                }
            }

            foreach(string n in "brown_mud_03 snow_02 mud_forest brown_mud_rocks_01 medieval_wood dark_wooden_planks knotted_pine_bark mossy_stone_wall thatch_roof_angled grass_ground snow_03 poly_wool_herringbone mossy_rock brown_leather".Split(' '))
            {
                string src=Path.Combine(root,n)+"/";
                PackSet(n,src+"Diffuse.jpg",src+"nor_gl.jpg",File.Exists(src+"Rough.jpg")?src+"Rough.jpg":null);
            }
            void Model(string n,string suffix="",bool cut=false)
            {
                string pref=Path.Combine(root,n,"textures",n+suffix);
                string Find(string part)=>File.Exists(pref+part+".jpg") ? pref+part+".jpg":pref+part+".png";
                PackSet(n+suffix,Find("_diff_1k"),Find("_nor_gl_1k"),cut?Find("_alpha_1k"):null);
            }
            Model("fir_sapling_medium","_branches");
            Model("fir_sapling_medium","_twigs",true);
            Model("tree_small_02");
            Model("tree_small_02","_branch");
            Model("tree_small_02","_leaves",true);
            foreach(string n in "grass_medium_01 rock_moss_set_01 wine_barrel_01 dry_branches_medium_01 fern_02 tree_stump_01".Split(' ')) Model(n,"",n=="grass_medium_01" || n=="fern_02");
            foreach(string path in Directory.GetFiles(Folder,"*.fbx"))
            {
                var obj=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach(var r in obj.GetComponentsInChildren<MeshRenderer>())
                    Debug.Log("[Field] "+path+" "+r.bounds+" "+string.Join(",",r.sharedMaterials.Select(m=>m.name)));
            }
            Debug.Log("[Field] packed");
        }

        static readonly Dictionary<string,Material> materials=new();
        static readonly Dictionary<string,GameObject> models=new();
        public static void Reset()
        {
            materials.Clear();
            models.Clear();
        }

        public static GameObject Place(string id,Transform parent,Vector3 p,float yaw,float scale, bool frosted=false)
        {
            if(!models.TryGetValue(id,out var prefab))
                models[id]=prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+id+".fbx");
            var go=Object.Instantiate(prefab,parent);
            go.name=id;
            go.transform.localPosition=p;
            go.transform.localRotation=Quaternion.Euler(0,yaw,0)*go.transform.localRotation;
            go.transform.localScale*=scale;
            var renderers=go.GetComponentsInChildren<MeshRenderer>();
            foreach(var r in renderers)
            {
                var slots=r.sharedMaterials;
                for(int i=0;i<slots.Length;i++)
                {
                    string key=slots[i].name switch {
                        "tree_small_02_branches"=>"tree_small_02_branch",
                        "tree_small_02_trunk"=>"tree_small_02",
                        "fir_sapling_medium_branches_dead"=>"fir_sapling_medium_branches",
                        _=>slots[i].name };
                    bool mask=key.EndsWith("_twigs") || key.EndsWith("_leaves") || key=="grass_medium_01" || key=="fern_02";
                    var mat=Surface(key,Color.white,mask?.12f:.27f,mask,false);
                    if(frosted) mat=Frost(mat);
                    slots[i]=mat;
                }
                r.sharedMaterials=slots;
            }
            var lod=go.AddComponent<LODGroup>();
            float cutoff=id.StartsWith("Grass")?.012f:id.StartsWith("Fern")?.016f:.008f;
            lod.SetLODs(new[]{new LOD(cutoff,renderers)});
            lod.RecalculateBounds();
            return go;
        }

        // Ice and dyed cloth borrow the snow scan too; they stay as they are.
        static bool LyingSnow(Material m)
        {
            var c=m.GetColor("_BaseColor");
            return m.name.StartsWith("snow_0") && c.b>=c.r && c.r>.5f && int.Parse(m.name.Split('_')[^1])<65;
        }

        [MenuItem("Wolf/Art/Lay the snow")]
        public static void Snowfall()
        {
            foreach(string path in Directory.GetFiles(Folder,"snow_0*.mat"))
            {
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!LyingSnow(m)) continue;
                m.shader=Shader.Find("Wolf/Snow");
                EditorUtility.SetDirty(m);
                Debug.Log("[Snow] "+m.name);
            }
            AssetDatabase.SaveAssets();
            ShipLook.Views("sigtrygg");
        }

        static bool Wood(string name) => name.StartsWith("fir_sapling_medium") || name.StartsWith("tree_small_02");

        /// <summary>After ArtSource/trees has been run again: how the atlases are read, and every tree's materials.</summary>
        [MenuItem("Wolf/Art/Dress the trees")]
        public static void DressTrees()
        {
            foreach(string name in "fir_sapling_medium_branches fir_sapling_medium_twigs tree_small_02 tree_small_02_branch tree_small_02_leaves".Split(' '))
            {
                bool cut=name.EndsWith("_twigs") || name.EndsWith("_leaves");
                var light=(TextureImporter)AssetImporter.GetAtPath(Folder+name+"_Light.png");
                light.sRGBTexture=false; light.anisoLevel=4;
                light.SaveAndReimport();
                var color=(TextureImporter)AssetImporter.GetAtPath(Folder+name+".png");
                color.anisoLevel=4; color.mipMapBias=cut || name=="tree_small_02_branch"?-.8f:0;   // needles and twigs stay lines
                color.mipMapsPreserveCoverage=false;   // Wolf/Tree keeps it
                color.alphaIsTransparency=cut || name=="tree_small_02_branch";
                color.SaveAndReimport();
                var m=Surface(name,Color.white,cut?.12f:.27f,cut,false);
                if(name!="tree_small_02_leaves") Frost(m);
            }
            AssetDatabase.SaveAssets();
        }

        static Material Frost(Material source)
        {
            string id=source.name+"_Snow";
            if(materials.TryGetValue(id,out var found) && found) return found;
            string path=Folder+id+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m)
            {
                m=new Material(source);
                m.shader=Shader.Find("Wolf/Frost");
                AssetDatabase.CreateAsset(m,path);
            }
            if(Wood(source.name))
            {
                m.shader=source.shader;
                m.CopyPropertiesFromMaterial(source);
                m.EnableKeyword("_WINTER");
                m.SetFloat("_Winter",1);
                EditorUtility.SetDirty(m);
                return materials[id]=m;
            }
            m.SetTexture("_BaseMap",source.GetTexture("_BaseMap"));
            m.SetTexture("_BumpMap",source.GetTexture("_BumpMap"));
            m.SetTexture("_Snow",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"snow_02.png"));
            if(source.IsKeywordEnabled("_ALPHATEST_ON")) m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Cutoff",source.IsKeywordEnabled("_ALPHATEST_ON")?.4f:0);
            m.enableInstancing=true;
            EditorUtility.SetDirty(m);
            materials[id]=m;
            return m;
        }

        public static Material Surface(string name,Color tint,float smooth=.42f,bool cut=false,bool scanned=true)
        {
            string id=name+"_"+ColorUtility.ToHtmlStringRGB(tint)+"_"+(int)(smooth*100);
            cut|=name=="tree_small_02_branch";   // bark on one half of the sheet, bare twigs on the other
            if(materials.TryGetValue(id,out var cached) && cached) return cached;
            var path=Folder+id+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m)
            {
                m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m,path);
            }
            var color=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+name+(File.Exists(Folder+name+".png")?".png":".jpg"));
            string normal=Folder+name+"_Normal";
            string bumpFile=normal+(File.Exists(normal+".jpg")?".jpg":".png");
            var imp=AssetImporter.GetAtPath(bumpFile) as TextureImporter;
            if(imp && imp.textureType!=TextureImporterType.NormalMap)
            {
                imp.textureType=TextureImporterType.NormalMap;
                imp.SaveAndReimport();
            }
            var bump=AssetDatabase.LoadAssetAtPath<Texture2D>(bumpFile);
            if(!color || !bump) throw new FileNotFoundException(name);
            m.SetTexture("_BaseMap",color);
            m.SetTexture("_BumpMap",bump);
            m.EnableKeyword("_NORMALMAP");
            m.SetFloat("_BumpScale",cut?.45f:.94f);
            m.SetColor("_BaseColor",tint);
            m.SetFloat("_Smoothness",smooth);
            // Packed scan channels use URP's green for ambient occlusion and alpha for smoothness.
            if(!scanned && File.Exists(Folder+name+"_Finish.png"))
            {
                string finishPath=Folder+name+"_Finish.png";
                var settings=(TextureImporter)AssetImporter.GetAtPath(finishPath);
                if(settings.sRGBTexture || settings.anisoLevel!=8)
                {
                    settings.sRGBTexture=false;
                    settings.anisoLevel=8;
                    settings.SaveAndReimport();
                }
                var finish=AssetDatabase.LoadAssetAtPath<Texture2D>(finishPath);
                m.SetTexture("_MetallicGlossMap",finish);
                m.SetTexture("_OcclusionMap",finish);
                m.SetFloat("_OcclusionStrength",.56f);
                m.SetFloat("_Smoothness",name=="grass_medium_01"?.36f:.69f);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
                m.EnableKeyword("_OCCLUSIONMAP");
            }
            if(cut)
            {
                m.SetFloat("_Cull",0);
                m.SetFloat("_AlphaClip",1);
                m.SetFloat("_Cutoff",.41f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetOverrideTag("RenderType","TransparentCutout");
                m.renderQueue=2450;
            }
            else if(scanned)
            {
                m.SetFloat("_SmoothnessTextureChannel",1);
                m.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
            }
            if(LyingSnow(m)) m.shader=Shader.Find("Wolf/Snow");
            if(Wood(name))
            {
                m.shader=Shader.Find("Wolf/Tree");
                m.SetTexture("_Light",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+name+"_Light.png"));
                m.SetTexture("_Snow",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"snow_02.png"));
                m.SetFloat("_BumpScale",cut?1.1f:1);
                m.SetFloat("_Smoothness",cut?.5f:.9f);
                m.SetFloat("_Cutoff",.4f);
                m.SetFloat("_AlphaToMask",cut?1:0);
                m.SetFloat("_Cull",cut?0:2);
                m.SetFloat("_OcclusionStrength",name.EndsWith("_leaves") || name.EndsWith("_twigs")?1:0);
            }
            m.enableInstancing=true;
            EditorUtility.SetDirty(m);
            materials[id]=m;
            return m;
        }
    }
}
