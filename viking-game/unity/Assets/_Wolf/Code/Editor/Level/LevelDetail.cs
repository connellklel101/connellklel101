using System.Linq;
using UnityEngine;
using UnityEditor;
using Wolf.World;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using F=Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        [MenuItem("Wolf/Levels/Rebuild the story maps")]
        public static void BuildBatch()
        {
            CharacterShading();
            HaldwickBuilder.Build();
            SteadingBuilder.BuildBatch();
            StreamBuilder.BuildBatch();
            FarmBuilder.BuildBatch();
            ShipBuilder.BuildBatch();
            YuleBuilder.BuildBatch();
            FarmBuilder.Build(true);
            YuleBuilder.BuildSpring();
            JorvikBuilder.Build();
            AshbyBuilder.Build();
            CourtBuilder.Build();
            AssetDatabase.SaveAssets();
        }

        readonly System.Random random=new(882);
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        readonly Material timber=F.Wood, bark=PropModels.Seam, iron=PropModels.Iron, gold=F.Gold, straw=F.Scop,
            red=PropModels.Blood, blue=F.Haldwick, bone=PropModels.Bone,
            pine=Mat("M_Pine",new Color(.105f,.2f,.159f),.07f),
            leaf=Mat("M_Sage",new Color(.31f,.386f,.166f),.07f),
            moss=Mat("M_Lichen",new Color(.55f,.54f,.263f),.12f),
            snow=Mat("M_Rime",new Color(.76f,.845f,.93f),.19f),
            shale=Mat("M_Shale",new Color(.294f,.3f,.321f),.16f),
            granite=Mat("M_Granite",new Color(.43f,.435f,.42f),.16f),
            glow=Mat("M_Coals",new Color(1,.47f,.12f),.04f);
        readonly Transform plants=Group("Woodland");
        readonly Carving c=new();
        readonly Carving land=new();
        static readonly int[] Sides={-1,1};

        public static void Finish(string level)
        {
            if(!System.IO.File.Exists(Surfaces.Dir+"/MeadowNormal.png")) Surfaces.Bake();
            FieldArt.Reset();
            var d=new LevelDetail();
            foreach(var swing in Object.FindObjectsByType<Wolf.Combat.WeaponSwing>())
            {
                if(level=="Steading" && !swing.Shield && swing.Owner && swing.Owner.Practice)
                {
                    swing.Shield=PropModels.ArmShield(swing.transform,d.red);
                    continue;
                }
                if(level=="Haldwick" || !swing.Shield) continue;
                // The Yule duel can exchange the sword for an axe, the lesson uses a wooden trainer.
                if(level!="Yule" && level!="Steading" && swing.Blade && swing.Pivot.Find("Grip"))
                    Forge(swing);
                Object.DestroyImmediate(swing.Shield.gameObject);
                swing.Shield=PropModels.ArmShield(swing.transform,d.blue);
            }
            d.Architecture(level=="Haldwick");
            switch(level)
            {
                case "Court": d.Cyneburh(); break;
                case "Ashby": d.AshbyRidge(); break;
                case "Jorvik": d.JorvikField(); break;
                case "Haldwick": d.Burh(); break;
                case "Steading": d.Lane(); Pastures(); break;
                case "Stream": d.Ford(); break;
                case "Farm": d.Homestead(); break;
                case "Monastery":
                    d.Abbey();
                    d.LaneEdges(0,-30,-1,3.2f,false);
                    foreach(int side in Sides)
                        for(int i=0;i<60;i++)
                        {
                            d.Rock(new V(side*d.R(15,30),0,d.R(-33,31)),d.R(.5f,2.2f));
                            d.Tree(new V(side*d.R(19,40),0,d.R(-23,30)),d.R(4,10));
                        }
                    break;
                case "Ship": d.Landing(); break;
                case "Yule": d.Steading(true); break;
                case "Spring": d.Steading(false); d.Spring(); break;
            }
            HouseFinish.Apply();
            d.GroundLife(level);
            d.Atmosphere();
            d.land.Save(level+"Land");
            var store=d.c.Save(level+"Craft");
            Surfaces.Dress(store);
            if(level=="Yule" || level=="Spring" || level=="Ashby" || level=="Haldwick") Thaw(level);
        }

        internal static void CharacterShading()
        {
            const string dir="Assets/_Wolf/Art/Ulfr/";
            Texture2D Map(string suffix,bool normal=false)
            {
                string path=dir+"Ulfr_"+suffix+".png";
                var imp=(TextureImporter)AssetImporter.GetAtPath(path);
                var type=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
                if(imp.textureType!=type || imp.sRGBTexture || imp.anisoLevel!=8)
                {
                    imp.textureType=type;
                    imp.sRGBTexture=false;
                    imp.anisoLevel=8;
                    imp.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            var ao=Map("AO");
            var mask=Map("Cloth");
            var finish=Map("Finish");
            var weave=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Wolf/Art/Relief/TwillNORMAL.png");
            for(int i=-1;i<4;i++)
            {
                var cloth=AssetDatabase.LoadAssetAtPath<Material>(i<0?dir+"Ulfr.mat":Surfaces.Dir+"/Wool"+i+".mat");
                if(!cloth) continue;
                cloth.SetTexture("_MetallicGlossMap",finish);
                cloth.SetTexture("_DetailMask",mask);
                cloth.SetTexture("_DetailNormalMap",weave);
                cloth.SetTextureScale("_DetailAlbedoMap",Vector2.one*8);
                cloth.SetFloat("_DetailNormalMapScale",.67f);
                cloth.EnableKeyword("_DETAIL_MULX2");
                cloth.SetTexture("_OcclusionMap",ao);
                cloth.EnableKeyword("_OCCLUSIONMAP");
                cloth.SetFloat("_OcclusionStrength",.63f);
                EditorUtility.SetDirty(cloth);
            }
        }

        internal static void Forge(Wolf.Combat.WeaponSwing swing)
        {
            Mesh Part(string id) => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Art/Models/"+id+".obj")
                .GetComponentInChildren<MeshFilter>().sharedMesh;
            var grip=swing.Pivot.Find("Grip");
            grip.GetComponent<MeshFilter>().sharedMesh=Part("FordHilt");
            var brass=Mat("M_HiltBrass",new Color(.75f,.48f,.21f),.55f);
            var iron=Mat("M_HiltIron",new Color(.25f,.27f,.28f),.46f);
            var steel=Mat("M_FordSteel",new Color(.68f,.72f,.78f),.68f);
            foreach(var m in new[]{brass,iron,steel}) m.SetFloat("_Metallic",.77f);
            grip.GetComponent<MeshRenderer>().sharedMaterials=new[]{
                FieldArt.Surface("brown_leather",new Color(.6f,.41f,.29f),.27f),brass,iron};
            swing.Blade.GetComponent<MeshFilter>().sharedMesh=Part("FordBlade");
            swing.Blade.sharedMaterial=steel;
        }

        void Atmosphere()
        {
            var sky=AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir+"/Sky.mat");
            if(!sky)
            {
                sky=new Material(Shader.Find("Wolf/Northern Sky"));
                AssetDatabase.CreateAsset(sky,Surfaces.Dir+"/Sky.mat");
            }
            sky.SetTexture("_Clouds",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Wolf/Art/Title/SeaClouds.png"));
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox=sky;
            Camera.main.clearFlags=CameraClearFlags.Skybox;
            var f=new GameObject("River and firelight").AddComponent<Firelight>();
            f.Fires=Object.FindObjectsByType<Light>(FindObjectsInactive.Include)
                .Where(l=>l.type==LightType.Point && l.color.r>l.color.b && l.name!="Lamplight").ToArray();
            foreach(var m in new[]{glow,F.Flame,AssetDatabase.LoadAssetAtPath<Material>(MaterialDir+"/M_HallBlaze.mat")})
            {
                if(!m) continue;
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",new Color(1.6f,.34f,.035f));
                m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
                EditorUtility.SetDirty(m);
            }
        }

        void Rock(V p,float r,bool winter=false)
        {
            if(r>.21f)
            {
                FieldArt.Place("Stone"+random.Next(3),plants,p,R(0,360),r,winter);
                return;
            }
            if(!winter) land.Tube(granite,p-V.up*.009f,p+V.up*r*.34f,r,r*.6f,6,.67f);
        }

        void Tufts(V p,int count,float radius,float height,bool reeds=false)
        {
            if(!reeds)
            {
                for(int j=0;j<3;j++)
                {
                    V root=p+new V(R(-radius,radius),0,R(-radius,radius));
                    bool fern=j==0 && height>.23f && random.Next(6)==0;
                    FieldArt.Place((fern?"Fern":"Grass")+random.Next(3),plants,root,R(0,360),height*R(4.9f,8.5f)*(fern?.48f:1));
                }
                return;
            }
            for(int i=0;i<count;i++)
            {
                V at=p+new V(R(-radius,radius),0,R(-radius,radius));
                float h=height*R(.35f,1.32f);
                var m=reeds ? (i%2==0 ? straw:moss) : (i%4==0 ? moss:leaf);
                for(int j=0;j<4;j++) land.Tuft(m,at,h*R(.71f,1.15f),.026f,j*1.66f+i);
                if(reeds && i%4==0)
                {
                    var top=at+new V(.14f,h*1.21f,.06f);
                    land.Beam(m,at,top,.016f);
                    land.Tube(bark,top,top+V.up*.16f,.027f,.023f,5);
                }
            }
        }

        void Tree(V p,float height,bool winter=false)
        {
            bool fir=!winter && random.Next(3)!=0;
            string model=fir?"Fir"+(char)('a'+random.Next(3)):winter?"Bare":"Summer";
            FieldArt.Place(model,plants,p-V.up*.09f,R(0,360),height/(fir?8:4.5f),winter);
            if(random.Next(4)==0)
                FieldArt.Place("Stump0",plants,p+new V(1.18f,0,.59f),R(0,360),R(.41f,1.14f),winter);
        }

        void Hills(V center,float width,float depth,bool winter=false,float relief=1) =>
            Uplands(land,center,width,depth,winter,relief);

        static void Uplands(Carving land,V center,float width,float depth,bool winter,float relief)
        {
            Material Horizon(bool trees)
            {
                string path=Surfaces.Dir+"/"+(winter?"Winter":"Summer")+(trees?"Treeline":"Uplands")+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!mat)
                {
                    mat=new Material(Shader.Find("Wolf/Uplands"));
                    AssetDatabase.CreateAsset(mat,path);
                }
                mat.SetFloat("_Winter",winter?1:0);
                mat.SetFloat("_Trees",trees?1:0);
                mat.SetTexture("_Rock",AssetDatabase.LoadAssetAtPath<Texture2D>(FieldArt.Folder+"mossy_rock.png"));
                EditorUtility.SetDirty(mat);
                return mat;
            }
            var slope=Horizon(false);
            var woods=Horizon(true);
            var grove=new System.Random(871);
            float Unit()=>(float)grove.NextDouble();
            // Sample the same continuous ground for the trees and the ridge beneath them.
            for(int band=0;band<2;band++)
            {
                V Ground(float a,float t)
                {
                    float x=Cos(a),z=Sin(a);
                    float Noise(float f,float d=0)=>PerlinNoise(42+band*27+x*f+d,41+z*f+t*2.4f);
                    float crest=(6+Noise(2)*10+Noise(5)*7+Noise(14)*2.2f+Noise(37)*.63f)*(1+band*.83f);
                    float r=band*37+t*41+Noise(4)*7+Sin(5*t+12*a)*1.8f;
                    float h=crest*SmoothStep(0,1,t)+Noise(22)*1.26f+Noise(9,2)*2.2f;
                    return center+new V((width+r)*x,(h-5)*relief,(depth+r)*z);
                }
                V[] prev=null;
                const int steps=448;
                for(int i=0;i<=steps;i++)
                {
                    float angle=(i%steps)*(2*PI/steps);
                    var row=new V[10];
                    for(int j=0;j<row.Length;j++)
                    {
                        row[j]=Ground(angle,j/9f);
                        if(prev!=null && j>0)land.Patch(slope,prev[j-1],row[j-1],row[j],prev[j]);
                    }
                    prev=row;
                }
                // Inward-facing tree profiles break up the skyline in two distant belts.
                for(int i=0;i<1600;i++)
                {
                    float a=2*PI*(i+Unit())/1600;
                    float t=i%3==0?1:.33f+Unit()*.66f;
                    float density=PerlinNoise(33+Cos(a)*11,70+Sin(a)*11+t*5);
                    if(density<.33f || Unit()>density+.22f)continue;
                    var p=Ground(a,t)-V.up*.72f;
                    float height=(2.3f+Unit()*2.6f)*(.53f+density)*Lerp(.76f,1,relief);
                    var right=new V(Sin(a),0,-Cos(a))*height*(.135f+.115f*Unit());
                    var tip=p+V.up*height+right*(Unit()-.5f)*.31f;
                    land.Patch(woods,p-right,p+right,tip);
                    var crown=V.Lerp(p,tip,.39f);
                    land.Patch(woods,crown-right*.79f,crown+right*.79f,tip);
                }
            }
        }

        void Lane()
        {
            Hills(new V(0,0,-80),61,155);
            LaneEdges(0,-176,-10,2.69f,false);
            for(int side=-1;side<=1;side+=2)
                c.Box(timber,new V(side*13,5.21f,17),.12f,.92f,9);
            foreach(int s in Sides)
            {
                for(int z=-177;z<-10;z++)
                {
                    Tufts(new V(s*R(2.8f,4.7f),0,z),10,.52f,.28f);
                    if(z%3==0) Rock(new V(s*R(3.4f,4.75f),0,z),R(.08f,.34f));
                    if(z%5==0) Tree(new V(s*R(21,36),0,z),R(6,12));
                    if(z%19==0) Cask(new V(s*4.29f,0,z),.84f);

                }
                for(int i=0;i<12;i++) Tree(new V(s*R(18,30),0,R(-10,29)),R(4,11));
                Cask(new V(s*12,0,8),1.04f);
                Logs(new V(s*9,0,9));
                for(int i=0;i<5;i++) Standard(new V(s*(4+i*2.38f),0,9.91f),i%2==0?blue:red);
            }
        }

        void Ford()
        {
            Hills(V.zero,73,50);
            foreach(int s in Sides)
            {
                for(int i=0;i<94;i++)
                {
                    float x=R(-38,38),z=s*R(7.42f,8.23f);
                    Rock(new V(x,.07f,z),R(.25f,.94f));
                    Tufts(new V(x,.065f,z-s*.65f),5,.43f,.83f,true);
                    Tufts(new V(x,.58f,z+s*1.61f),8,.76f,.44f);
                    if(i%3==0) Tree(new V(x,.6f,s*R(11,24)),R(4,9));
                    if(i%9==0) Rock(new V(s*R(6,16),.045f,R(-6,6)),R(.24f,.56f));
                }
                for(int j=-2;j<3;j++) Standard(new V(j*3.1f,.6f,s*9.6f),s<0?blue:red);
            }
        }

        void Homestead()
        {
            Hills(V.zero,65,64);
            LaneEdges(0,-30,-1,3.2f,false);
            Flame(new V(-7,4.7f,13),1.84f,8.1f,2.7f);
            Drift("Thatch smoke",new V(-7,5,13),new V(2,7,.1f),new Color(.14f,.095f,.068f,.37f),new Color(.19f,.16f,.14f,.13f),26,5,2.8f,2.66f,1.85f,1.46f);
            foreach(var flame in Object.FindObjectsByType<MeshRenderer>())
                if(flame.name=="Flame") flame.enabled=false;
            foreach(int side in Sides)
            {
                for(int i=0;i<72;i++)
                {
                    float z=R(-31,30);
                    Tufts(new V(side*R(11.6f,13.3f),0,z),7,.54f,.38f);
                    if(i%3==0) Tree(new V(side*R(18,36),0,z),R(5,10));
                    if(i%4==0) Rock(new V(side*R(11,13),0,z),R(.15f,.68f));
                    Tufts(new V(R(-29,29),-.1f,-35.49f),4,.51f,.77f,true);
                }
                Cask(new V(5.9f*side,.02f,4.5f),1);
                Cask(new V(6.65f*side,.02f,4),.85f);
                Logs(new V(10*side,0,6));
                Standard(new V(3.14f*side,2.95f,0),red);
            }
            for(int i=0;i<24;i++)
            {
                float x=R(-2.87f,2.87f);
                Rock(new V(x,.01f,R(-28,-2)),R(.028f,.104f));
            }
        }

        void Landing()
        {
            foreach(int s in Sides)
            {
                for(int i=0;i<43;i++)
                {
                    float z=R(-55,-11);
                    if(s==1)
                    {
                        Rock(new V(R(4.26f,5.26f),-.12f,z),R(.28f,.84f));
                        Tufts(new V(5.5f,-.12f,z),6,.57f,.88f,true);
                    }
                    else Tree(new V(-R(12,26),0,z),R(4,10));
                    Tufts(new V(R(3.2f,3.94f)*s,0,z),5,.26f,.28f);
                    if(i%2==0) Tree(new V(s*i,0,R(34,42)),R(6,15));
                }
                for(int j=0;j<3;j++)
                {
                    V p=new V(2.85f*s,0,-14-j*14+(s==1?0:-7));
                    Cask(p,.97f);
                    Cask(p+V.forward*.74f,.68f);
                }
                for(int j=0;j<4;j++)
                {
                    V p=new V(1.45f*s,-.19f,-4.25f-j*1.88f);
                    c.Tube(bark,p,p+V.up*1.28f,.113f,.095f);
                    for(int k=0;k<3;k++) c.Tube(straw,p+V.up*(1+k*.048f),p+V.up*(1.04f+k*.048f),.121f,.121f);
                }
            }
            Rigging(GameObject.Find("Longship").transform);
        }

        void Rigging(Transform ship)=>RigShip(ship);

        /// <summary>Stays, shrouds and the posts they make fast to. With no ship, only the shared mesh is remade.</summary>
        internal static void RigShip(Transform ship)
        {
            var boat=new Carving();
            var rope=FieldArt.Surface("ShipRope",Color.white,1f,false,false);
            var post=FieldArt.Surface("ShipTimber",Color.white,1f,false,false);
            foreach(int s in Sides)
            {
                boat.Rope(rope,new V(s*1.42f,.57f,3.71f),new V(s*.06f,6.7f,-2.8f),.021f,.05f);
                for(int i=0;i<4;i++)
                {
                    // Keep the aft shrouds behind the full sail and the forward stays clear of its belly.
                    float z=i==1?-2.78f:-4+i*2.63f;
                    boat.Rope(rope,new V(s*1.44f,.61f,z),new V(s*.06f,i<2?6.2f:6.78f,-2.8f),.015f,.035f);
                    boat.Beam(post,new V(s*1.43f,.56f,z),new V(s*1.43f,.24f,z),.11f);
                    // Three turns round the post and the tail hanging down inside.
                    for(int k=0;k<3;k++)
                    {
                        var at=new V(s*1.43f,.43f+k*.036f,z);
                        for(int j=0;j<8;j++)
                            boat.Rope(rope,at+Quaternion.Euler(0,j*45,0)*V.right*.079f,at+Quaternion.Euler(0,j*45+45,0)*V.right*.079f,.017f,0,1);
                    }
                    boat.Rope(rope,new V(s*1.355f,.46f,z+.02f),new V(s*1.33f,.17f,z+.05f),.013f,0,2);
                }
            }
            for(int k=0;k<5;k++)
                for(int j=0;j<10;j++)
                {
                    var at=new V(0,6.12f+k*.036f,-2.8f);
                    boat.Rope(rope,at+Quaternion.Euler(0,j*36,0)*V.right*.115f,at+Quaternion.Euler(0,j*36+36,0)*V.right*.115f,.018f,0,1);
                }
            boat.Save("KeelAndRigging",ship);
            if(!ship)Object.DestroyImmediate(GameObject.Find("KeelAndRigging"));
        }

        void Burh()
        {
            Hills(new V(0,0,-18),88,76);
            Gable(new V(0,4.44f,0),15,3,40);
            foreach(int s in Sides)
            {
                c.Box(bark,new V(s*3.86f,5.94f,0),new V(8.58f,.26f,41),Quaternion.Euler(0,0,-s*21.8f));
                for(int z=-19;z<21;z+=4)
                    c.Beam(timber,new V(0,7.28f,z),new V(s*7.57f,4.23f,z),.31f);
                HaldwickBuilder.Fire("Dais brazier",null,new V(s*2.79f,2.96f,16.25f),9,11);
                HaldwickBuilder.Fire("Hall lamp",null,new V(s*3.8f,2.47f,-10),6,12);
            }
            HallHearth(Flame(new V(0,.33f,0),.77f,7,.87f));
            for(int i=0;i<113;i++)
            {
                float x=R(-34,34),z=R(-64,-21);
                Tufts(new V(x,0,z),6,.41f,.169f);
                if(i%3==0) Tree(new V(i%2==0 ? 39:-40,0,z),R(5,11));
                if(i%2==0) Rock(new V(x,0,-64.6f),R(.08f,.26f));
            }
            foreach(int s in Sides)
            {
                for(int j=0;j<6;j++)
                {
                    float z=-15+j*6;
                    V p=new V(s*3.8f,0,z);
                    foreach(float y in new[]{.24f,3.18f,4.13f})
                        c.Tube(iron,p+V.up*y,p+V.up*(y+.123f),.322f,.322f,12);
                    c.Beam(bark,p+V.up*3.56f,new V(s*2.21f,4.41f,z),.246f);
                    if(s>0) c.Box(timber,new V(0,4.41f,z),14.62f,.25f,.26f);
                }
                Cask(new V(s*6.4f,0,-18.5f),1);
                Cask(new V(s*6.36f,0,15.12f),.82f);
            }
            // Gilt boar and running lozenge border on the blue wall hanging.
            ClearRavine(plants);
            HangBoars();
            foreach(var p in new[]{new V(-21,0,-33),new V(18,0,-28.8f),new V(-10,0,-60.91f),new V(21,0,-42)})
            {
                Cask(p,1);
                Cask(p+.72f*V.right,.83f);
            }
        }

        internal static void ClearRavine(Transform woodland)
        {
            foreach(Transform tree in woodland)
            {
                var p=tree.position;
                if(p.x < -35 && Mathf.Abs(p.z+50)<5)
                    tree.position=p+V.forward*(p.z<-50?-7:7);
            }
        }

        internal static void HangBoars()
        {
            var tapestry=GameObject.Find("Tapestry");
            tapestry.GetComponent<MeshRenderer>().enabled=false;
            GameObject.Find("Boar").GetComponent<MeshRenderer>().enabled=false;
            const string file=Surfaces.Dir+"/BoarWeave";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(file+".mat");
            if(!mat)
            {
                mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat,file+".mat");
            }
            mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(file+".png");
            mat.SetFloat("_Smoothness",.13f);
            mat.SetFloat("_Cull",0);
            EditorUtility.SetDirty(mat);
            var cloth=Group("BoarWeave",tapestry.transform.parent);
            cloth.localPosition=tapestry.transform.localPosition+V.back*.16f;
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(file+".obj");
            cloth.gameObject.AddComponent<MeshFilter>().sharedMesh=model.GetComponentInChildren<MeshFilter>().sharedMesh;
            cloth.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            var rod=new Carving();
            var oak=FieldArt.Surface("knotted_pine_bark",new Color(.47f,.38f,.31f),.25f);
            var p=cloth.position+V.up*1.55f;
            rod.Tube(oak,p-V.right*5.21f,p+V.right*5.21f,.054f,.054f,12);
            for(int i=-6;i<=6;i++)
            {
                var q=p+V.right*(i*4.98f/6);
                rod.Box(PropModels.Rawhide,q+new V(0,-.052f,-.054f),.089f,.226f,.036f);
                rod.Box(F.Gold,q+new V(0,-.102f,-.08f),.043f,.043f,.028f);
            }
            rod.Save("Tapestry rail");
        }

        void Steading(bool winter)
        {
            Hills(new V(-4,0,8),83,207,winter);
            Waysides(winter);
            LaneEdges(0,-136,-1,3.21f,winter);
            LaneEdges(-18,11,145,2.26f,winter);
            if(winter) Snowfall(new V(0,9,-73),28,140);
            if(winter) Snowfall(new V(-19,9,82),19,160);
            if(winter) Snowfall(new V(40,9,-25),23,24);
            HallHearth(Flame(new V(0,.43f,24),.86f,19,.74f),true);
            FireMotion(Flame(new V(-21,1.22f,8),.99f,.98f,1.04f));
            foreach(var r in Object.FindObjectsByType<MeshRenderer>())
                if(r.name=="Flame") r.enabled=false;
            foreach(var light in Object.FindObjectsByType<Light>())
                if(light.name=="Offering" || light.name=="Gate fire")
                {
                    V foot=light.transform.position;
                    foot.y=0;
                    c.Tube(shale,foot,foot+V.up*.33f,.36f,.42f);
                    c.Tube(iron,foot+V.up*.33f,foot+V.up*.52f,.36f,.48f);
                    FireMotion(Flame(foot+V.up*.5f,.53f,.48f,.85f));
                    light.transform.position=foot+V.up*1.06f;
                }
            for(int i=-1;i<=1;i+=2)
            {
                V post=new V(2.47f*i,0,-.16f);
                c.Box(bark,post+V.up*2.32f,.34f,4.64f,.39f);
                for(int j=0;j<10;j++) Diamond(post+new V(0,.34f+j*.416f,-.21f),.144f,gold);
                c.Beam(bark,new V(i*6.44f,5.55f,-1.53f),new V(-i*1.38f,9.11f,-1.53f),.316f);
                PropModels.Shield("Gate shield",null,new V(i*4.21f,2.82f,-.266f),Quaternion.Euler(0,180,0),red,bone);
            }
            c.Box(bark,new V(0,4.39f,-.23f),5.9f,.47f,.46f);
            for(int i=-6;i<=6;i++) Diamond(new V(.38f*i,4.39f,-.48f),.165f,gold);
            foreach(int s in Sides)
            {
                for(int i=0;i<148;i++)
                {
                    float z=R(-137,-15);
                    float x=s*R(3.6f,8);
                    if(!winter && z>-51) continue;
                    Rock(new V(x,-.046f,z),R(.12f,1.16f),winter);
                    Verge(new V(x,.01f,z),4,.62f,.25f,winter);
                    if(i%4==0) Tree(new V(s*R(5,19),0,z),R(4,10),winter);
                    z=R(12,147);
                    x=-18+s*R(2.8f,10.5f);
                    Rock(new V(x,-.052f,z),R(.23f,1.39f),winter);
                    Verge(new V(x,0,z),4,.57f,.32f,winter);
                    if(i%4==0) Tree(new V(x,0,z),R(5,10),winter);
                }
                Standard(new V(3.94f*s,3.8f,-14.23f),red);
                Cask(new V(5.2f*s,0,-1),1);
                Logs(new V(7.19f*s,0,5.3f));
                for(int i=0;i<7;i++)
                {
                    V p=new V(s*5.6f,0,3+6*i);
                    c.Beam(bark,p+V.up*3.24f,p+new V(-s*1.84f,5.28f,0),.24f);
                    foreach(float y in new[]{.36f,2.97f,4.03f})
                        c.Box(gold,p+V.up*y,.495f,.083f,.493f);
                    V lamp=p+new V(-s*.6f,2.21f,0);
                    c.Beam(iron,p+V.up*1.66f,lamp,.086f);
                    c.Tube(iron,lamp-V.up*.06f,lamp+V.up*.09f,.09f,.189f,7);
                }
                for(int z=1;winter && z<45;z+=2)
                {
                    V p=new V(6.67f*s,5.54f,z);
                    c.Tube(snow,p,p+V.up*R(-.75f,-.27f),.071f,0,6);
                }
                for(int i=0;winter && i<30;i++)
                {
                    float z=R(-63,16);
                    Rock(new V(50+R(-1,2),0,z),R(.21f,1.77f),winter);
                    if(i%2==0) Tree(new V(R(26,50),0,R(-64,-38)),R(4,9),winter);
                }
                for(int i=0;winter && i<10;i++)
                    Tree(new V(R(29,48),0,R(-12,2)),R(4,10),winter);
            }
            foreach(int side in Sides)
            {
                for(int i=0;i<3;i++)
                {
                    V rack=new V(40+side*3,.46f,-25.49f+i*1.06f);
                    c.Beam(bark,rack-V.up*.46f,rack+V.up*.65f,.087f);
                    c.Box(iron,rack+V.up*.58f,.094f,.08f,.095f);
                }
                c.Box(timber,new V(40+side*3,.56f,-24.43f),.07f,.096f,2.24f);
                for(int i=0;i<25;i++)
                    c.Box(gold,new V(40+side*1.52f,.05f,-26.42f+i*.119f),.098f,.012f,.042f);
            }
            for(int i=0;i<15;i++)
            {
                float angle=i*PI/14;
                V p=new V(-18+Cos(angle)*9,0,152+Sin(angle)*9);
                Tree(p,R(6,12),winter);
                Rock(p,R(.67f,2),winter);
                if(i%3==0) Standard(p,red);
            }
            Logs(new V(-22.6f,0,4));
            Cask(new V(-20.6f,0,3.62f),1);
            HouseFinish.SouthGate(GameObject.Find("Sigtrygg's steading").transform,winter);
            HouseFinish.HallTimbers();
            HouseFinish.Smithy(winter);
            HouseFinish.OfferingCoals();
        }
    }
}
