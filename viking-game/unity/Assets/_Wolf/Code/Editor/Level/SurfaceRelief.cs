using System;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace Wolf.EditorTools
{
    internal static class SurfaceRelief
    {
        const string Art="Assets/_Wolf/Art/";
        static Texture2D Tile(string name)
        {
            var tile=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Relief/"+name+".png");
            return tile ? tile : throw new FileNotFoundException(name);
        }

        static (string tile,float repeat,float depth) Finish(string name)
        {
            string n=name.ToLowerInvariant();
            if(n.StartsWith("m_"))
            {
                switch(n)
                {
                    case "m_barley": case "m_cutstraw": return ("Reed",2,.43f);
                    case "m_yulefir": case "m_pine": case "m_sage": case "m_lichen": return ("Leaf",3,.65f);
                    case "m_iron": case "m_gold": case "m_steel": case "m_oldlead": case "m_spearedge":
                    case "m_shieldstuds": case "m_fordsteel": case "m_hiltiron": case "m_hiltbrass":
                    case "m_burnishedbronze": case "m_forgedhelm": return ("Iron",3,1.35f);
                    case "m_rawhide": case "m_shieldseam": case "m_shieldbone": return ("Leather",3,.7f);
                    case "m_mare": case "m_raven": case "m_ravenblue": return ("Fleece",4,.7f);
                    case "m_step": case "m_ramp": case "m_pillar": case "m_wall": return ("Oak",3,.65f);
                    case "m_path": case "m_shale": case "m_granite": case "m_rime": case "m_pawflour":
                    case "m_coals": return ("Grit",4,.69f);
                    case "m_lip": case "m_vellum": case "m_skin": case "m_fingerrig":
                    case "m_ravenbill": case "m_socket": return ("Parchment",3,.33f);
                }
                if(n.Contains("mane") || n.Contains("lashes")) return ("Strand",2,.55f);
            }
            if(n.Contains("clasp") || n.Contains("iron_") || n.Contains("inlay")) return ("Iron",4,1.25f);
            if(n.Contains("locks") || n.Contains("hair") || n.Contains("beard") || n.Contains("mane")) return ("Strand",2,.66f);
            if(n.Contains("kolfaxicoat")) return ("Fleece",13,.6f);
            if(n.StartsWith("hwita_") || n.StartsWith("wolfstand")) return ("Fleece",13,.3f);
            if(n.Contains("hwita") || n.Contains("coat")) return ("Fleece",6,.68f);
            if(n.Contains("leather") || n.Contains("muzzle")) return ("Leather",4,.74f);
            if(n.Contains("complexion") || n.Contains("deed") || n.Contains("feast")) return ("Parchment",4,.38f);
            if(n.Contains("wood") || n.Contains("oak") || n.Contains("timber") || n.Contains("board") ||
               n.Contains("bark") || n.Contains("horn") || n.StartsWith("tree_small_02_f")) return ("Oak",3,.57f);
            if(n.Contains("thatch") || n.Contains("straw")) return ("Reed",3,.66f);
            if(n.Contains("branch") || n.Contains("fern") || n.Contains("twig") || n.Contains("grass_medium")) return ("Leaf",3,.59f);
            if(n.Contains("snow") || n.Contains("mud") || n.Contains("rock") || n.Contains("stone") ||
               n.Contains("grass") || n.Contains("dirt") || n.Contains("ground") || n.Contains("thaw")) return ("Grit",5,.65f);
            return ("Twill",8,.64f);
        }

        static void Dress(Material m,string tile)
        {
            if(m.name=="M_Barley")
            {
                m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Field/Harvest.png"));
                m.SetColor("_BaseColor",Color.white);
                m.SetFloat("_Cull",0);
                m.doubleSidedGI=true;
                return;
            }
            if(m.name=="M_YuleFir") m.SetFloat("_Cull",0);
            if(tile=="Iron") m.SetFloat("_Metallic",Mathf.Max(.64f,m.GetFloat("_Metallic")));
            if(m.GetTexture("_BumpMap")) return;
            string source=tile switch
            {
                "Iron"=>"shield_iron_Normal.png", "Oak"=>"medieval_wood_Normal.jpg",
                "Leather"=>"brown_leather_Normal.jpg", "Fleece"=>"Fleece_Normal.png",
                "Twill"=>"poly_wool_herringbone_Normal.jpg", "Grit"=>"mossy_rock_Normal.jpg",
                "Reed"=>"thatch_roof_angled_Normal.jpg", _=>null
            };
            if(source==null)return;
            var bump=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Field/"+source);
            if(!bump)throw new FileNotFoundException(source);
            m.SetTexture("_BumpMap",bump);
            m.SetFloat("_BumpScale",tile=="Iron"?.42f:.56f);
            m.EnableKeyword("_NORMALMAP");
        }

        [MenuItem("Wolf/Art/Apply surface relief")]
        public static void Apply()
        {
            int count=0;
            foreach(var id in AssetDatabase.FindAssets("t:Material",new[]{Art.TrimEnd('/'),"Assets/_Wolf/Scenes/Frontend"}))
            {
                var path=AssetDatabase.GUIDToAssetPath(id);
                if(!path.EndsWith(".mat")) continue;
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!m.HasProperty("_DetailNormalMap")) continue;
                // Eydis brings her own baked relief (Tools/Art/remake/EydisRemake.cs).
                if(m.name is "Eydis" or "EydisHair") continue;
                // Preserve emissive effects, navigation markers and transparent water.
                if(m.name is "M_Marker" or "M_MarkerMajor" or "M_Flame" or "M_HallBlaze" or "M_HornLight"
                    or "M_EyeLight" or "M_Ford" or "M_NightSea" or "M_ShallowWater") continue;
                if(m.name is "Iris" or "M_Iris" or "M_Sclera" or "M_RavenEye" or "M_HazelEyes" or "M_SlateEyes")
                {
                    m.SetFloat("_Smoothness",.68f);
                }
                else
                {
                    var (tile,scale,depth)=Finish(m.name);
                    if(path.Contains("/Placeholder/")) Dress(m,tile);
                    m.SetTexture("_DetailNormalMap",Tile(tile+"NORMAL"));
                    m.SetFloat("_DetailNormalMapScale",depth);
                    m.SetTexture("_DetailAlbedoMap",Tile(tile+"AO"));
                    m.SetTextureScale("_DetailAlbedoMap",Vector2.one*scale);
                    if(m.shader.name=="Universal Render Pipeline/Lit")m.EnableKeyword("_DETAIL_MULX2");
                }
                EditorUtility.SetDirty(m);
                count++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[Relief] Finished "+count+" materials.");
        }
    }
}
