using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        readonly Carving soil=new();
        Material pressed, clods, slick, strawStem;
        int sideIndex;
        internal static void Thaw(string level)
        {
            bool spring=level=="Spring",ashby=level=="Ashby",burh=level=="Haldwick";
            var ground=GameObject.Find(burh?"Haldwick":ashby?"Ashby Ridge":"Sigtrygg's steading").transform;
            var bank=ground.Find(burh?"Ground":ashby?"Land":spring?"Meadow":"Snow").GetComponent<MeshRenderer>().sharedMaterial;
            var mud=FieldArt.Surface("brown_mud_03",Color.white,.93f);
            var path=Surfaces.Dir+"/"+level+"Thaw.mat";
            var road=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!road)
            {
                road=new Material(Shader.Find("Wolf/Thaw"));
                UnityEditor.AssetDatabase.CreateAsset(road,path);
            }
            if(burh) road.EnableKeyword("HALDWICK");
            else if(ashby) road.EnableKeyword("ASHBY");
            else if(spring) road.EnableKeyword("MEADOW");
            else road.DisableKeyword("MEADOW");
            road.SetTexture("_BaseMap",mud.GetTexture("_BaseMap"));
            road.SetTexture("_BumpMap",mud.GetTexture("_BumpMap"));
            road.SetTexture("_Bank",bank.GetTexture("_BaseMap"));
            road.SetTexture("_BankBump",bank.GetTexture("_BumpMap"));
            UnityEditor.EditorUtility.SetDirty(road);
            if(burh)
            {
                ground.Find("Ground").GetComponent<MeshRenderer>().sharedMaterial=road;
                Pools(GameObject.Find("HaldwickSoil").GetComponent<MeshRenderer>(),road,true);
                return;
            }
            if(ashby)
            {
                var lane=new Carving();
                lane.Patch(road,new V(-3.5f,.003f,-106),new V(-3.5f,.003f,39),new V(3.5f,.003f,39),new V(3.5f,.003f,-106));
                lane.Save("Ashby lane");
                HouseFinish.WellTrack(ground);
            }
            else foreach(var id in new[]{"Track","Grove path"})
                ground.Find(id).GetComponent<MeshRenderer>().sharedMaterial=road;
            var soil=GameObject.Find(level+"Soil").GetComponent<MeshRenderer>();
            var edge=FieldArt.Surface(spring||ashby?"mud_forest":"snow_03",Color.white,.63f);
            soil.sharedMaterials=System.Array.ConvertAll(soil.sharedMaterials,m=>m==edge ? road : m);
            Pools(soil,road);
            if(spring) QuayRoad(road);
        }

        internal static void QuayRoad(Material road)
        {
            var patch=new Carving();
            var sedge=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir+"/SpringSedge.mat");
            var chips=FieldArt.Surface("medieval_wood",new Color(.86f,.8f,.66f),.26f);
            var gravel=FieldArt.Surface("mossy_rock",new Color(.34f,.33f,.31f),.24f);
            var rng=new System.Random(749);
            float Roll(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
            // Join the main track at its eastern edge, below existing footprints and puddles.
            patch.Patch(road,new V(3,.003f,-37),new V(3,.003f,-16),new V(48,.003f,-16),new V(48,.003f,-37));
            void Grass(V p,float height)
            {
                for(int j=0;j<6;j++)
                {
                    var at=p+new V(Roll(-.18f,.18f),-.01f,Roll(-.18f,.18f));
                    var w=Quaternion.Euler(0,Roll(0,180),0)*V.right*Roll(.07f,.18f);
                    patch.GrassFan(sedge,at,w,new V(Roll(-.06f,.08f),height*Roll(.57f,1.24f),.046f));
                }
            }
            for(int j=0;j<1450;j++)
            {
                float x=Roll(3.7f,44),z=Roll(-41,-15);
                float gap=Abs(z+31-1.4f*Sin(.093f*x));
                if(gap<1.6f || (Abs(x-30)<5 && z>-26 && z<-18) || (Abs(x-30)<1.6f && z>-31 && z<-26))continue;
                float density=PerlinNoise(x*.37f,z*.42f);
                if(density>.5f)Grass(new V(x,0,z),Roll(.26f,.74f)*density);
            }
            foreach(var spot in Object.FindAnyObjectByType<Wolf.World.SpringStory>().Watch.HideSpots)
            {
                var p=spot.transform.parent.position;
                foreach(int side in Sides)
                for(int j=0;j<37;j++)
                {
                    var foot=p+new V(Roll(-1.97f,1.97f),0,side*Roll(.39f,.91f));
                    if(j%3==0) Grass(foot,Roll(.14f,.37f));
                    float r=Roll(.017f,.065f);
                    patch.Oval(gravel,foot,r,.43f*r,.67f*r,6);
                    var chip=p+new V(side*Roll(1.59f,2.32f),Roll(.006f,.016f),Roll(-.58f,.58f));
                    patch.Beam(chips,chip,chip+new V(Roll(-.124f,.139f),.004f,Roll(-.04f,.07f)),Roll(.009f,.033f),.009f);
                }
            }
            patch.Save("Quay road");
        }

        // Pool emits one 24-triangle fan per puddle, with dedicated vertices.
        // Its second coordinate stores a shared phase so drops land at different times.
        static void Pools(MeshRenderer soil,Material road,bool yard=false)
        {
            var slots=soil.sharedMaterials;
            int water=System.Array.FindIndex(slots,m=>m.name=="M_ShallowWater" || m.name=="Meltwater");
            if(water<0)throw new System.IO.InvalidDataException(soil.name+" missing puddle faces");
            var mesh=soil.GetComponent<MeshFilter>().sharedMesh;
            var tris=mesh.GetTriangles(water);
            var pos=mesh.vertices;
            var uv=mesh.uv;
            if(tris.Length%72!=0)throw new System.IO.InvalidDataException(mesh.name+" incomplete water rim");
            for(int j=0;j<tris.Length;j+=3)
            {
                if(yard)
                    for(int k=0;k<3;k++)pos[tris[j+k]].y=.004f;
                float phase=Repeat((j/72)*.618034f,1);
                uv[tris[j]]=new Vector2(0,phase);
                uv[tris[j+1]]=uv[tris[j+2]]=new Vector2(1,phase);
            }
            // Keep the slushy shoulder under the water plane instead of slicing through it.
            if(!yard)
                foreach(var i in mesh.GetTriangles(System.Array.IndexOf(slots,road)))
                    pos[i].y=Min(pos[i].y,.009f);
            mesh.vertices=pos;
            mesh.uv=uv;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            UnityEditor.EditorUtility.SetDirty(mesh);

            const string file=Surfaces.Dir+"/Meltwater.mat";
            var pool=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(file);
            if(!pool)
            {
                pool=new Material(road.shader);
                UnityEditor.AssetDatabase.CreateAsset(pool,file);
            }
            pool.EnableKeyword("PUDDLE");
            pool.SetTexture("_BaseMap",road.GetTexture("_BaseMap"));
            pool.SetTexture("_BumpMap",road.GetTexture("_BumpMap"));
            UnityEditor.EditorUtility.SetDirty(pool);
            slots[water]=pool;
            var rut=FieldArt.Surface("brown_mud_03",new Color(.74f,.69f,.64f),.76f);
            var lip=FieldArt.Surface("brown_mud_rocks_01",new Color(.79f,.75f,.71f),.58f);
            for(int j=0;j<slots.Length;j++)
            {
                if(slots[j].name=="brown_mud_03_82796D_88")slots[j]=rut;
                if(slots[j].name=="brown_mud_rocks_01_E0D6C9_76")slots[j]=lip;
            }
            soil.sharedMaterials=slots;
        }

        void GroundLife(string level)
        {
            pressed=FieldArt.Surface("brown_mud_03",new Color(.51f,.473f,.426f),.88f);
            clods=FieldArt.Surface("brown_mud_rocks_01",new Color(.88f,.84f,.79f),.76f);
            slick=SandboxKit.Mat("M_ShallowWater",new Color(.21f,.219f,.224f),.98f);
            slick.SetFloat("_Metallic",.32f);
            strawStem=SandboxKit.Mat("M_CutStraw",new Color(.596f,.439f,.21f),.12f);
            switch(level)
            {
                case "Court":
                    Cartway(0,-162,11,.006f,2.3f,false);
                    Cartway(23,-37,4,.006f,1.9f,false);
                    YardLitter(0,0,7,6,.012f);
                    YardLitter(-7,-36,4,7,.012f);
                    break;
                case "Ashby":
                    Cartway(0,-104,-8,.007f,2.34f,false);
                    Cartway(0,9,37,.006f,1.92f,false);
                    break;
                case "Jorvik":
                    Cartway(0,-35,43,.005f,2.54f,false);
                    V Road(float z,float side)=>new V(23+Sin(z*.24f)*.33f+side*(1.9f+.25f*Sin(.56f*z+side)+.13f*Sin(4*z)),.004f,z);
                    for(int i=-100;i<48;i++)
                    {
                        float z=i*.25f;
                        soil.Patch(clods,Road(z,-1),Road(z+.25f,-1),Road(z+.25f,1),Road(z,1));
                    }
                    Cartway(23,-25,12,.008f,2.04f,false);
                    for(int i=0;i<210;i++)
                    {
                        float x=R(-22,29),z=(i%2==0?-16:-3)+Sin(.21f*x)+R(-1,1);
                        var p=new V(x,.008f,z);
                        Patch(p,R(.45f,1.54f),R(.37f,1.1f),clods,R(.008f,.018f));
                        if(i%9==0) Pool(p+V.up*.016f,R(.17f,.68f),R(.16f,.35f));
                        Print(p+V.up*.02f,PI/2+R(-.32f,.32f),false);
                    }
                    break;
                case "Spring":
                    Cartway(0,-137,-2,.004f,2.97f,false,melt:true);
                    Cartway(-18,10,145,.0055f,1.97f,false,false);
                    for(int j=0;j<104;j++)
                    {
                        float x=R(-29,48);
                        float z=-31+Sin(.093f*x)*1.4f+R(-1.4f,1.4f);
                        Patch(new V(x,.006f,z),R(.54f,1.48f),R(.37f,.93f),clods,R(.009f,.029f));
                        if(j%6==0) Pool(new V(x,.024f,z),R(.22f,.49f),R(.21f,.42f));
                        Print(new V(x,.023f,z),PI/2+R(-.17f,.17f),false);
                    }
                    break;
                case "Yule":
                    Cartway(0,-137,-2,.004f,2.97f,true,melt:true);
                    Cartway(-18,10,145,.0055f,1.97f,true,false);
                    pressed=FieldArt.Surface("snow_02",new Color(.56f,.61f,.67f),.56f);
                    clods=FieldArt.Surface("snow_03",Color.white,.26f);
                    for(int i=0;i<80;i++)
                    {
                        float angle=R(0,2*PI);
                        V p=new V(40+Cos(angle)*R(2.52f,4.61f),.001f,-25+Sin(angle)*R(2.43f,4.2f));
                        Print(p,R(-3,3),false);
                    }
                    break;
                case "Steading":
                    Cartway(0,-175,-10,.015f,2.49f,false);
                    YardLitter(0,0,13,8,.015f);
                    break;
                case "Monastery":
                case "Farm":
                    Cartway(0,-30,-.42f,.016f,2.99f,false);
                    YardLitter(0,13,4.35f,12,.016f);
                    break;
                case "Ship":
                    Cartway(0,-55,-10,0,3.99f,false,false);
                    break;
                case "Haldwick":
                    YardLitter(0,-39,14,17,0);
                    for(int i=0;i<42;i++) Rushes(new V(R(-6,6),.005f,R(-15,15)),8);
                    break;
                case "Stream":
                    foreach(int s in Sides)
                        for(int i=0;i<63;i++)
                        {
                            V p=new V(R(-31,31),.602f,s*R(8.3f,9.41f));
                            Patch(p,R(.39f,.94f),R(.38f,.97f),clods,.023f);
                            if(i%6==0) Branch(p);
                        }
                    break;
            }
            soil.Save(level+"Soil");
        }

        void YardLitter(float x,float z,float w,float h,float y)
        {
            for(int i=0;i<60;i++)
            {
                V p=new V(x+R(-w,w),y,z+R(-h,h));
                if(i%5==0) Pool(p,R(.25f,.78f),R(.39f,.87f));
                else if(i%3==0) Patch(p,R(.15f,.64f),R(.12f,.73f),pressed,.007f);
                else Rushes(p+V.up*.006f,16);
                if(i%9==0) Branch(p);
            }
            for(int i=0;i<28;i++) Print(new V(x+Sin(i*.39f)+.104f*(i%2),y+.004f,z-h+i*h/14),.13f*Sin(i),false);
        }

        void Cartway(float x,float start,float end,float y,float w,bool winter,bool wheels=true,bool melt=false)
        {
            var edge=FieldArt.Surface(winter?"snow_03":"mud_forest",Color.white,.63f);
            // Continuous paired compressed ruts with a heaped outer lip.
            float Bend(float z)=>.14f*Sin(z*.26f)+.21f*Sin(z*.079f);
            foreach(int s in Sides)
            {
                V[] prev=null;
                for(float z=start;z<=end;z+=.35f)
                {
                    if(!wheels) break;
                    float at=x+s*(.879f+.031f*Sin(2.1f*z))+Bend(z)+.054f*Sin(1.23f*z);
                    float depth=R(.65f,1.41f)*(.74f+.61f*Sin(z*1.1f+s));
                    var row=new V[5];
                    for(int j=0;j<5;j++)
                    {
                        float rise=j==2?.002f:j==1||j==3?.017f*depth:0;
                        if(melt) rise=Min(rise,.004f); // Keep the lip below meltwater at y + .006.
                        row[j]=new V(at+(j-2)*R(.048f,.092f),y+rise+.001f,z);
                    }
                    if(prev!=null)
                        for(int j=0;j<4;j++) soil.Patch(j==0||j==3 ? clods:pressed,prev[j],row[j],row[j+1],prev[j+1]);
                    prev=row;
                }
                for(float z=start;z<end;z+=R(.72f,1.64f))
                {
                    var verge=new V(x+s*(w-R(.19f,.46f)),y+.003f,z);
                    Patch(verge,R(.34f,.82f),R(.64f,1.21f),edge,R(.011f,.053f));
                    if(random.Next(5)==0) Branch(verge-V.right*s*.22f);
                    if(random.Next(3)==0) Rushes(verge+V.up*.036f,10);
                    if(random.Next(6)==0) Pool(new V(x+Bend(z)+s*R(.68f,1.41f),y+.006f,z),R(.22f,.51f),R(.31f,.94f));
                    if(random.Next(4)==0)
                        Patch(new V(x+s*R(.36f,1.48f),y+.001f,z),R(.16f,.48f),R(.16f,.76f),clods,.011f);
                }
            }
            for(float z=start+.54f;z<end;z+=R(.57f,.78f))
            {
                int side=(sideIndex++%2==0?1:-1);
                Print(new V(x+Bend(z)+side*.17f,y+.003f,z),R(-.24f,.24f),wheels);
                if(wheels && random.Next(3)!=0)
                    Print(new V(x+side*.116f+1.69f+.14f*Sin(.4f*z),y+.004f,z),R(-.24f,.24f),false);
            }
        }

        void Branch(V p) => FieldArt.Place("Bough"+random.Next(3),plants,p+V.up*.013f,R(0,360),R(.37f,.91f));

        void Rushes(V p,int count)
        {
            for(int i=0;i<count;i++)
            {
                V a=p+new V(R(-.31f,.31f),R(0,.009f),R(-.27f,.27f));
                V b=a+new V(R(-.19f,.19f),.003f,R(-.17f,.18f));
                soil.Beam(i%3==0?straw:strawStem,a,b,.0054f,.003f);
            }
        }

        void Patch(V p,float w,float d,Material m,float h)
        {
            V last=p+V.right*w;
            for(int j=1;j<=11;j++)
            {
                float a=2*PI*j/11;
                V next=p+new V(w*Cos(a),0,d*Sin(a))*(j==11?1:R(.68f,1.26f));
                soil.Patch(m,p+V.up*h,next,last);
                last=next;
            }
        }

        void Pool(V p,float w,float d)
        {
            float phase=R(0,6.28f);
            V Rim(int i)
            {
                float a=i*PI/12;
                return new V(w*Cos(a),0,d*Sin(a))*(1+.157f*Sin(3*a+phase)+.116f*Cos(7*a+phase));
            }
            V last=Rim(0);
            for(int i=1;i<=24;i++)
            {
                V next=Rim(i);
                soil.Patch(slick,p,p+next,p+last);
                soil.Patch(pressed,p+last,p+next,p+next*1.14f+V.up*.014f,p+last*1.14f+V.up*.014f);
                soil.Patch(clods,p+last*1.14f+V.up*.014f,p+next*1.14f+V.up*.014f,p+next*1.44f-V.up*.008f,p+last*1.44f-V.up*.008f);
                if(i%3==0)
                {
                    V rock=p+next*R(.8f,1.31f);
                    soil.Tube(shale,rock,rock+V.up*R(.016f,.052f),R(.02f,.049f),.017f,5);
                }
                last=next;
            }
        }

        void Print(V p,float yaw,bool hoof)
        {
            V Mark(float x,float z)=>p+new V(Cos(yaw)*x+Sin(yaw)*z,0,Cos(yaw)*z-Sin(yaw)*x);
            V last=default;
            for(int i=0;i<=12;i++)
            {
                float a=i*PI/6;
                V at=Mark(.071f*Cos(a)*(hoof?1.18f:1+.24f*Sin(a)),(hoof?.094f:.144f)*Sin(a));
                if(i>0)
                {
                    soil.Patch(pressed,p,at,last);
                    if(!hoof || at.z>=p.z-.052f)
                        soil.Patch(clods,last,at,V.LerpUnclamped(p,at,1.24f)+V.up*.012f,V.LerpUnclamped(p,last,1.24f)+V.up*.012f);
                }
                last=at;
            }
            if(hoof) Patch(p+V.up*.002f,.046f,.055f,clods,.006f);
            else soil.Beam(clods,Mark(-.058f,-.053f),Mark(.058f,-.053f),.009f);
        }
    }
}
