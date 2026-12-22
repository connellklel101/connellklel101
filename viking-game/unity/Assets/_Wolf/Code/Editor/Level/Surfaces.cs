using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    // Tileable, seeded height fields. Keep albedo and relief in register at every scale.
    internal static class Surfaces
    {
        public const string Dir = "Assets/_Wolf/Art/Steading";
        const int N = 512;
        static float Hash(int x,int y)
        {
            unchecked
            {
                uint n=(uint)(x*73428767 ^ y*912931 ^ 882);
                n=(n ^ (n>>16))*0x7feb352du;
                n=(n ^ (n>>15))*0x846ca68bu;
                return ((n ^ (n>>16)) & 65535)/65535f;
            }
        }
        static float Noise(float u,float v,int w,int h)
        {
            float x=Repeat(u,1)*w, y=Repeat(v,1)*h;
            int i=(int)x,j=(int)y;
            float a=SmoothStep(0,1,x-i), b=SmoothStep(0,1,y-j);
            int k=(i+1)%w,l=(j+1)%h;
            return Lerp(Lerp(Hash(i,j),Hash(k,j),a),Lerp(Hash(i,l),Hash(k,l),a),b);
        }

        static float Relief(string kind,float u,float v)
        {
            float r=Noise(u,v,6,6), grit=Noise(u,v,186,186), speck=Noise(u,v,492,492);
            float rough=.24f*r+.26f*Noise(u,v,17,17)+.22f*Noise(u,v,53,53)+.18f*grit+.1f*speck;
            switch(kind)
            {
                case "Oak":
                case "Boards":
                    float t=v+.04f*Noise(u,v,4,9)+.009f*Noise(u,v,12,20);
                    float wood=.38f*Noise(u,t,4,59)+.26f*Noise(u,t,11,215)+.18f*rough+.18f*Noise(u,t,29,360);
                    if(kind=="Oak") return wood;
                    float row=v*9+.022f*(rough-.5f);
                    float seam=Abs(Repeat(row+.5f,1)-.5f);
                    return wood*.83f+.15f*Hash(4,FloorToInt(row))-.38f*(1-SmoothStep(0,1,seam*23));
                case "Masonry":
                    float y=v*8+.24f*rough;
                    int course=FloorToInt(y);
                    float x=u*4+.5f*course+.2f*r+.1f*grit;
                    float edge=Min(.5f-Abs(Repeat(y,1)-.5f),1.7f*(.5f-Abs(Repeat(x,1)-.5f)));
                    return .55f*rough+.26f*Hash(FloorToInt(x)%4,course%8)+.19f*SmoothStep(0,1,edge*9);
                case "Straw":
                    return .48f*Noise(u,v+.013f*r,8,285)+.23f*Noise(u,v,18,124)+.17f*grit+.12f*Repeat(5*u+.22f*rough,1);
                case "Wool":
                    return .52f*rough+.12f*(Cos(628.3185f*u)+Sin(628.3185f*v))+.24f+.13f*speck;
                case "Snow":
                    return .34f*Noise(u,v,8,18)+.5f*rough+.16f*speck;
                case "Dirt":
                    float stone=Noise(u,v,64,64);
                    return .7f*rough+.16f*speck+.14f*SmoothStep(0,1,(stone-.64f)*9);
                case "Water":
                    return .46f*Noise(u,v+.04f*r,7,42)+.35f*Noise(u,v+.02f*r,16,92)+.19f*Noise(u,v,30,176);
                default: return rough;
            }
        }

        public static void Bake()
        {
            SandboxBuilder.EnsureFolder(Dir);
            foreach(string kind in new[]{"Oak","Boards","Straw","Masonry","Wool","Dirt","Snow","Water","Meadow"})
            {
                var f=new float[N*N];
                for(int i=0;i<f.Length;i++) f[i]=Relief(kind,(i%N)/(float)N,(i/N)/(float)N);
                var baseMap=new Color32[f.Length];
                var normals=new Color32[f.Length];
                float H(int x,int y)=>f[(x+N)%N+(y+N)%N*N];
                for(int i=0;i<f.Length;i++)
                {
                    int x=i%N,y=i/N;
                    float a=Clamp01(.73f+(f[i]-.5f)*(kind=="Snow"?.43f:1.31f));
                    var c=new Color(a,a,a);
                    if(kind=="Meadow"||kind=="Dirt") c*=Color.Lerp(new Color(1,.77f,.58f),new Color(.76f,.94f,.85f),Noise(x/(float)N,y/(float)N,4,4));
                    baseMap[i]=c;
                    var normal=new Vector3(H(x-1,y)-H(x+1,y),H(x,y-1)-H(x,y+1),.42f).normalized;
                    normals[i]=new Color(.5f+.5f*normal.x,.5f+.5f*normal.y,.5f+.5f*normal.z);
                }
                Write(kind,baseMap,false);
                Write(kind+"Normal",normals,true);
            }
        }

        static void Write(string name,Color32[] pixels,bool normal)
        {
            string path=Dir+"/"+name+".png";
            var t=new Texture2D(N,N,TextureFormat.RGB24,false);
            t.SetPixels32(pixels);
            t.Apply();
            System.IO.File.WriteAllBytes(path,t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=normal ? TextureImporterType.NormalMap:TextureImporterType.Default;
            importer.anisoLevel=5;
            importer.SaveAndReimport();
        }

        // The wide ground planes and narrow posts need the same texel density.
        public static void Dress(Mesh store)
        {
            var variants=new Dictionary<(string,string),Material>();
            var cubes=new Dictionary<Vector3,Mesh>();
            var pathToStore=AssetDatabase.GetAssetPath(store);
            var existing=new Dictionary<string,Mesh>();
            foreach(var part in AssetDatabase.LoadAllAssetsAtPath(pathToStore))
                if(part is Mesh prior && part!=store) existing[prior.name]=prior;
            foreach(var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
            {
                var src=mr.sharedMaterial;
                if(src==null || !AssetDatabase.GetAssetPath(src).StartsWith(SandboxKit.MaterialDir+"/")) continue;
                string kind=src.name switch {
                    "M_YuleSnow"=>"Snow", "M_YuleTrack" or "M_YardEarth"=>"Dirt",
                    "M_SpringGrass"=>"Meadow", "M_Ford" or "M_NightSea"=>"Water",
                    "M_Wood" or "M_Timber" or "M_HallFloor"=>"Boards",
                    "M_Stone"=>"Masonry","M_Thatch"=>"Straw",
                    "M_MerchantCloak" or "M_ScopTunic" or "M_HaldwickBlue" or "M_LeofrunDress" or "M_WatchCloak" or "M_OsricGreen" or "M_ShieldRed" or "M_Raider"=>"Wool",
                    _=>null };
                if(mr.name=="Thatch") kind="Straw";
                if(mr.name=="River" || mr.name=="Water") kind="Water";
                if(kind==null) continue;
                var filter=mr.GetComponent<MeshFilter>();
                if(!filter || !filter.sharedMesh || AssetDatabase.GetAssetPath(filter.sharedMesh).StartsWith("Assets/")) continue;
                var size=mr.transform.localScale;
                if(kind=="Boards" && (filter.sharedMesh.name!="Cube" || size.x*size.y+size.z*(size.x+size.y)<3)) kind="Oak";
                var key=(src.name,kind);
                if(!variants.TryGetValue(key,out var mat))
                {
                    string path=Dir+"/"+src.name+"_"+kind+".mat";
                    mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(!mat) { mat=new Material(src); AssetDatabase.CreateAsset(mat,path); }
                    mat.shader=kind=="Water"?Shader.Find("Wolf/Current"):src.shader;
                    mat.CopyPropertiesFromMaterial(src);
                    mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+kind+".png"));
                    mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"/"+kind+"Normal.png"));
                    mat.SetFloat("_BumpScale",kind=="Water"?.41f:kind=="Snow"?.28f:.53f);
                    mat.EnableKeyword("_NORMALMAP");
                    Color tint=src.GetColor("_BaseColor")*(kind=="Snow"?1.18f:1.12f);
                    if(kind=="Water") mat.SetOverrideTag("RenderType","Transparent");
                    tint.a=1;
                    mat.SetColor("_BaseColor",tint);
                    EditorUtility.SetDirty(mat);
                    variants.Add(key,mat);
                }
                var white=Color.white;
                mr.sharedMaterial=kind switch {
                    "Dirt" => FieldArt.Surface(mr.name=="Mud bank" || mr.name=="Ground" ? "mud_forest":
                        mr.name=="Yard" || mr.name=="TrainingYard" ? "brown_mud_rocks_01":"brown_mud_03",white,.93f),
                    "Snow" => FieldArt.Surface("snow_02",white,.39f),
                    "Meadow" => FieldArt.Surface("grass_ground",white,.35f),
                    "Masonry" => FieldArt.Surface("mossy_stone_wall",white,.28f),
                    "Boards" => FieldArt.Surface(mr.name=="Floor" || mr.name=="Dais" ? "dark_wooden_planks":"medieval_wood",white,.41f),
                    "Straw" => FieldArt.Surface("thatch_roof_angled",white,.21f),
                    "Wool" => FieldArt.Surface("poly_wool_herringbone",src.GetColor("_BaseColor"),.21f),
                    _=>mat
                };
                if(kind=="Water") {OceanGrid.Fit(filter);continue;}
                if(filter.sharedMesh.name!="Cube") continue;
                float span=kind switch { "Dirt"=>3.66f, "Meadow"=>3.6f, "Snow"=>4.3f, "Straw"=>1.26f, "Wool"=>1, _=>2.4f };
                var scale=size/span;
                if(!cubes.TryGetValue(scale,out var cube))
                {
                    string id="Tiled "+scale.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
                    bool fresh=!existing.TryGetValue(id,out cube);
                    if(fresh) cube=Object.Instantiate(filter.sharedMesh);
                    cube.name=id;
                    var uv=cube.uv;
                    var normals=cube.normals;
                    var verts=cube.vertices;
                    for(int j=0;j<uv.Length;j++)
                    {
                        var n=normals[j];
                        var p=Vector3.Scale(verts[j],scale);
                        bool side=Abs(n.x)>.5f, top=Abs(n.y)>.5f;
                        var q=new Vector2(side?p.z:p.x,top?p.z:p.y);
                        bool rotate=top ? size.z>size.x : size.y>(side?size.z:size.x);
                        if(kind=="Boards" || kind=="Dirt" || kind=="Straw") rotate=!rotate;
                        if(kind=="Masonry") rotate=false;
                        uv[j]=rotate?new Vector2(q.y,q.x):q;
                    }
                    cube.uv=uv;
                    cube.RecalculateTangents();
                    if(fresh) AssetDatabase.AddObjectToAsset(cube,store);
                    else EditorUtility.SetDirty(cube);
                    cubes.Add(scale,cube);
                }
                filter.sharedMesh=cube;
            }
        }
    }
}
