using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        void Cask(V p,float scale)
        {
            FieldArt.Place("OakCask0",plants,p+V.up*(.43f*scale),R(0,360),scale);
        }

        void Logs(V p)
        {
            for(int j=0;j<3;j++)
                for(int i=0;i<4-j;i++)
                {
                    V a=p+new V(R(-1.56f,-1.42f),.178f+.31f*j,(i+j*.5f-1.5f)*.369f);
                    V b=a+V.right*R(2.83f,3.04f);
                    c.Tube(bark,a,b,.183f,.177f,9);
                    foreach(int sign in Sides)
                    {
                        V end=(sign<0?a:b)+V.right*(sign*.004f);
                        V outwards=V.right*sign;
                        c.Tube(timber,end,end+outwards*.006f,.155f,.153f,14);
                        for(int ring=1;ring<=3;ring++)
                        {
                            V core=end+outwards*.007f+new V(0,.018f*Sin(i+j),.014f*Cos(i-j));
                            c.Surface(straw,16,1,(t,v)=>{
                                float r=.04f*ring+.004f*Sin(t*3+j)+.003f*v;
                                return core+new V(0,r*Cos(t),r*Sin(t)*sign);
                            });
                        }
                        V split=V.up*Cos(i*3+j)+V.forward*Sin(i*3+j);
                        c.Beam(bark,end+split*.05f+outwards*.008f,end+split*.157f+outwards*.008f,.006f);
                    }
                }
        }

        void Diamond(V p,float r,Material m)
        {
            foreach(int s in Sides)
                foreach(int j in Sides)
                    c.Beam(m,p+V.right*r*s,p+V.up*r*j,r*.185f);
        }

        void Standard(V p,Material m)
        {
            c.Tube(bark,p,p+V.up*3.84f,.064f,.04f);
            c.Tube(gold,p+V.up*3.82f,p+V.up*4.13f,.104f,0,5);
            V bar=p+V.up*3.61f+V.back*.106f;
            c.Tube(timber,bar-V.right*.68f,bar+V.right*.68f,.047f,.047f,12);
            foreach(int sign in Sides)
            {
                c.Tube(gold,bar+V.right*(sign*.61f),bar+V.right*(sign*.69f),.052f,.062f,12);
                c.Beam(iron,p+V.up*3.81f,bar+V.right*(sign*.49f),.027f);
            }
            for(int k=0;k<11;k++)
            {
                V loop=bar+V.right*((k-5)*.099f);
                // Keep the original eleven random draws so the rest of the map stays in place.
                float r=R(.053f,.059f);
                c.Tube(straw,loop-V.right*.019f,loop+V.right*.019f,r,r,12);
            }
            int fold=Abs(RoundToInt(11*p.x+5*p.z))%3;
            string path=FieldArt.Folder+"WolfStandard"+fold+".fbx";
            var flag=Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path),plants);
            flag.transform.localPosition=p;
            var cloth=flag.GetComponentInChildren<MeshRenderer>();
            if(!cloth || cloth.sharedMaterials.Length!=3 || cloth.bounds.size.y<1.99f || cloth.bounds.size.y>2.2f)
                throw new System.InvalidOperationException("Check standard scale and woven material slots in "+path);
            if(cloth.bounds.center.z>p.z) flag.transform.Rotate(V.up,180,Space.World);
            Material Wool(Color tint)=>FieldArt.Surface("poly_wool_herringbone",tint,.21f);
            var slots=cloth.sharedMaterials;
            for(int i=0;i<slots.Length;i++)
                slots[i]=Wool(slots[i].name switch {
                    "Ochre"=>new Color(.98f,.65f,.21f),
                    "Linen"=>new Color(.97f,.9f,.71f),
                    _=>m.GetColor("_BaseColor")
                });
            cloth.sharedMaterials=System.Array.ConvertAll(slots,WindCloth);
        }

        internal static Material WindCloth(Material source)
        {
            if(source.shader.name=="Wolf/Standard Cloth")return source;
            var path=Surfaces.Dir+"/Flag_"+source.name+".mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material)
            {
                material=new Material(Shader.Find("Wolf/Standard Cloth"));
                AssetDatabase.CreateAsset(material,path);
            }
            material.CopyPropertiesFromMaterial(source);
            Embroider(material);
            return material;
        }

        /// The standards' wool carries the sewn wolf; the two thread colours are drawn by the stitches themselves.
        internal static void Embroider(Material material)
        {
            var dye=material.GetColor("_BaseColor");
            if(dye.r+dye.g<1.2f)material.SetTexture("_Stitch",AssetDatabase.LoadAssetAtPath<Texture2D>(FieldArt.Folder+"WolfStandard_Stitch.png"));
            EditorUtility.SetDirty(material);
        }

        void Feast(V p,V dir,int count)
        {
            V side=V.Cross(V.up,dir);
            for(int i=0;i<count;i++)
            {
                V plate=p+dir*((i-(count-1)*.5f)*.94f)+side*(i%2==0?.114f:-.11f);
                c.Tube(timber,plate,plate+V.up*.039f,.148f,.204f,12);
                c.Tube(bone,plate+V.up*.04f,plate+V.up*.051f,.163f,.18f,12);
                for(int j=-1;j<2;j++)
                {
                    V apple=plate+V.up*.093f+dir*.091f*j+side*(j==0?.044f:-.012f);
                    c.Surface(i%3==1?red:straw,12,8,(a,t)=>{
                        float r=.046f*Sin(PI*t)*(1-.13f*Cos(PI*t)+.047f*Sin(5*a));
                        return apple+new V(r*Cos(a),-.047f*Cos(PI*t)-.01f*Pow(t,12),r*Sin(a));
                    });
                    V stem=apple+V.up*.055f+dir*.009f;
                    c.Tube(bark,apple+V.up*.032f,stem,.003f,.002f,5);
                    if(j==0) c.Oval(leaf,stem+V.right*.018f,.022f,.003f,.008f,8);
                }
                V cup=p+dir*((i-count*.5f)*.94f)+side*.15f;
                c.Tube(straw,cup,cup+V.up*.197f,.089f,.078f);
                c.Tube(gold,cup+V.up*.17f,cup+V.up*.203f,.082f,.086f);
                c.Tube(bark,cup+V.up*.205f,cup+V.up*.209f,.069f,.068f);
                if(i%3==1)
                {
                    V wick=p+dir*(i-count*.5f)+side*(-.206f);
                    c.Tube(iron,wick,wick+V.up*.11f,.088f,.037f);
                    c.Tube(bone,wick+V.up*.11f,wick+V.up*.344f,.041f,.041f);
                    c.Tube(glow,wick+V.up*.344f,wick+V.up*.449f,.034f,0,6);
                }
            }
        }

        internal static void SetSupper(Transform table,string meal=null)
        {
            var p=table.position;
            bool high=table.name=="HighTable" || table.name=="High table";
            string asset=meal ?? (high?"HighSupper":p.x>0?"TrestleEast":"TrestleWest");
            var model=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(FieldArt.Folder+asset+".obj");
            var mesh=model.GetComponentInChildren<MeshFilter>().sharedMesh;
            if(mesh.subMeshCount!=2 || mesh.bounds.size.x>Max(table.localScale.x,table.localScale.z))
                throw new System.InvalidOperationException(asset);
            var t=SandboxKit.Group(asset,table.parent);
            t.position=p+V.up*table.localScale.y*.5f;
            t.rotation=Quaternion.Euler(0,high?0:Sign(p.x)*90,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var dishes=FieldArt.Surface("Feast",Color.white,.27f,false,false);
            const string path=Surfaces.Dir+"/Tallow.mat";
            var candle=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!candle)
            {
                candle=new Material(Shader.Find("Wolf/Tallow"));
                UnityEditor.AssetDatabase.CreateAsset(candle,path);
            }
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=new[]{dishes,candle};
        }

        void Architecture(bool haldwick)
        {
            foreach(var t in Object.FindObjectsByType<Transform>())
            {
                V p=t.position, size=t.localScale;
                var n=t.name;
                if(n=="Door" || n=="HallDoor")
                {
                    bool sideDoor=size.z>size.x;
                    V forward=sideDoor ? -Sign(p.x)*V.right:V.back;
                    V right=V.Cross(forward,V.up);
                    float w=Max(size.x,size.z);
                    V face=p+forward*(Min(size.x,size.z)*.5f+.03f);
                    foreach(int s in Sides)
                    {
                        V post=face+right*(w*.51f*s);
                        c.Beam(bark,post-V.up*size.y*.5f,post+V.up*size.y*.5f,.156f);
                        V brace=face+V.up*(size.y*.311f*s);
                        c.Beam(iron,brace-right*w*.49f,brace+right*w*.49f,.058f,.11f);
                        for(int i=-3;i<=3;i++)
                            c.Box(gold,brace+right*w*i*.14f+forward*.039f,.04f,.04f,.04f);
                    }
                    c.Beam(bark,face+V.up*size.y*.5f-right*w*.6f,face+V.up*size.y*.5f+right*w*.6f,.215f);
                    V grip=face+right*w*.27f;
                    c.Tube(iron,grip,grip+forward*.031f,.107f,.094f,10);
                    c.Tube(gold,grip+forward*.031f,grip+forward*.089f,.047f,.033f,10);
                    V ring=grip+forward*.078f-V.up*.09f;
                    c.Surface(iron,24,8,(a,t)=>{
                        V spoke=V.up*Cos(a)+right*Sin(a);
                        return ring+spoke*(.094f+.014f*Cos(2*PI*t))-forward*(.014f*Sin(2*PI*t));
                    });
                }
                if((n=="Alder" || n=="Apple" || n=="Ash") && size.x>.22f && t.TryGetComponent<MeshRenderer>(out var trunk))
                    trunk.enabled=false;
                if(n=="Crown" || n=="Leaves")
                {
                    if(!t.TryGetComponent<MeshRenderer>(out var canopy)) continue;
                    canopy.enabled=false;
                    Tree(p-V.up*p.y,size.y+R(1.4f,3.9f));
                    continue;
                }
                if(n=="Trestle" || n=="HighTable")
                {
                    if(!t.TryGetComponent<MeshRenderer>(out _) || size.y>.25f) continue;
                    if(haldwick && (n=="Trestle" || n=="HighTable")) { SetSupper(t); continue; }
                    bool along=size.z>size.x;
                    Feast(p+V.up*size.y*.5f,along?V.forward:V.right,FloorToInt(Max(size.x,size.z)));
                    continue;
                }
                if(n=="Banner")
                {
                    if(t.parent && t.parent.name=="Longhouse")continue;
                    bool along=size.x<size.z;
                    var q=along?Quaternion.Euler(0,p.x>0?90:-90,0):Quaternion.identity;
                    V center=p+q*V.back*(Min(size.x,size.z)*.5f+.017f);
                    foreach(int s in Sides)
                    {
                        V edge=center+q*V.right*s*.59f;
                        c.Beam(gold,edge-V.up*size.y*.493f,edge+V.up*size.y*.493f,.043f);
                        for(int i=-1;i<=1;i++)
                        {
                            V top=center+V.up*i*.86f;
                            V tip=top+q*V.right*(s*.41f);
                            c.Beam(gold,top+V.up*.424f,tip,.046f);
                            c.Beam(gold,top-V.up*.424f,tip,.046f);
                        }
                    }
                    continue;
                }
                if(n=="Croft"||n=="Walls"||n=="Longhall"||n=="Longhouse"||n=="Storehouse"||n=="Byre"||n=="Wall")
                {
                    if(!t.TryGetComponent<MeshRenderer>(out _)) continue;
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int j=0;j<=CeilToInt(size.z/2.7f);j++)
                        {
                            float z=size.z*(j/(float)CeilToInt(size.z/2.7f)-.5f);
                            V post=p+new V(side*size.x*.5f,0,z);
                            c.Box(bark,post,.218f,size.y,.218f);
                            c.Box(granite,post-V.up*(size.y*.5f-.2f),.31f,.395f,.33f);
                        }
                        for(int j=0;j<2;j++)
                            c.Box(bark,p+new V(0,(.5f*size.y-.11f)*(j==0?-1:1),side*size.z*.5f),size.x+.26f,.233f,.204f);
                        if(n=="Wall") continue;
                        V pane=p+new V(side*size.x*.315f,.29f,-size.z*.5f-.044f);
                        c.Box(bark,pane,1.03f,1.05f,.18f);
                        c.Box(glow,pane+V.back*.091f,.77f,.75f,.016f);
                        for(int k=-1;k<=1;k++)
                            c.Box(bark,pane+new V(k*.227f,0,-.113f),.067f,.86f,.046f);
                        c.Box(bark,pane+V.back*.11f,.88f,.081f,.043f);
                        c.Box(timber,pane+new V(0,-.553f,-.04f),1.13f,.108f,.328f);
                    }
                    if(n=="Croft" || n=="Longhouse" || n=="Byre" || n=="Storehouse")
                    {
                        Gable(p+V.up*(size.y*.5f-.04f),size.x,2.37f,size.z);
                        V front=p+new V(0,size.y*.5f,-size.z*.5f-.136f);
                        c.Beam(bark,front,front+V.up*2.3f,.17f);
                        foreach(int s in Sides) c.Beam(bark,front,front+new V(s*1.53f,1.32f,0),.133f);
                        Diamond(front+V.up*.93f+V.back*.122f,.404f,straw);
                    }
                    if(n=="Walls")
                    {
                        for(int s=-1;s<=1;s+=2)
                            c.Box(straw,p+new V(0,size.y*.5f+1.65f,s*size.z*.25f),new V(size.x+.89f,.31f,size.z*.68f),Quaternion.Euler(31*s,0,0));
                    }
                    continue;
                }
                if(n=="Roof" || n=="Thatch")
                {
                    if(size.y>.55f) continue;
                    bool across=size.x>size.z;
                    float length=across?size.x:size.z, span=across?size.z:size.x;
                    V along=across?t.right:t.forward, slope=across?t.forward:t.right;
                    for(int j=0;j<=CeilToInt(length/2);j++)
                    {
                        V beam=p+along*(j/Ceil(length/2)-.5f)*length+t.up*size.y*.5f;
                        c.Beam(bark,beam-slope*span*.5f,beam+slope*span*.5f,.126f);
                    }
                    continue;
                }
                if(!(n.StartsWith("Palisade") || n.EndsWith("Fence") || n=="Rail" || n=="Rope" || n=="Entry")) continue;
                if(n=="Palisade" && t.parent && t.parent.name=="Sigtrygg's steading")continue;
                bool alongX=size.x>size.z;
                V axis=alongX?t.right:t.forward;
                float run=Max(size.x,size.z);
                float radius=Min(size.x,size.z)*.5f+.028f;
                bool fort=n.StartsWith("Palisade");
                int total=CeilToInt(run/(fort?radius*1.92f:2.53f));
                if(!fort && t.TryGetComponent<MeshRenderer>(out var panel)) panel.enabled=false;
                for(int i=0;i<=total;i++)
                {
                    V foot=p+axis*((float)i/total-.5f)*run-V.up*size.y*.5f;
                    V top=foot+V.up*(size.y+R(.028f,.156f));
                    var wood=i%3==0?bark:timber;
                    c.Tube(wood,foot,top,radius,radius,7);
                    if(fort) c.Tube(wood,top,top+V.up*.36f,radius,0,7);
                    else c.Tube(straw,top-V.up*.23f,top-V.up*.146f,radius+.012f,radius+.012f);
                }
                foreach(int s in Sides)
                {
                    V mid=p+V.up*(s*.285f*size.y);
                    c.Beam(bark,mid-axis*run*.5f,mid+axis*run*.5f,n=="Rope"?.038f:.12f);
                }
            }
        }
    }
}
