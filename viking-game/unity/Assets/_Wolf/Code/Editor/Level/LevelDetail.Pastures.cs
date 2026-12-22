using System.Linq;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using static Wolf.EditorTools.SandboxKit;
using V=UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        // Winter seed heads now live in the wind meshes. Keep the scenery seed sequence
        // so rebuilding the road does not relocate trees, boulders or puddles.
        void Verge(V p,int count,float radius,float height,bool winter)
        {
            if(!winter) Tufts(p,count,radius,height);
            else for(int j=0;j<count*7;j++)random.NextDouble();
        }

        static void Waysides(bool winter)
        {
            string season=winter?"Yule":"Spring";
            string path=Surfaces.Dir+"/"+season+"Sedge.mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat)
            {
                mat=new Material(Shader.Find("Wolf/Bent Grass"));
                AssetDatabase.CreateAsset(mat,path);
            }
            mat.SetFloat("_Frost",winter?1:0);
            EditorUtility.SetDirty(mat);
            var group=Group("Roadside sedges");
            var rng=new System.Random(88314);
            float Pick(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
            // Keep the gate patches last so the seeded south road and grove path stay unchanged.
            for(int road=0;road<3;road++)
            {
                float x=road==0?0:-18;
                float width=road==0?3:2;
                int blocks=road==2?2:road==0 && !winter?4:5;
                for(int block=0;block<blocks;block++)
                {
                    float start=(road==0?-139:12)+27*block;
                    var patch=new Carving();
                    foreach(int side in Sides)
                    for(int j=0;j<390;j++)
                    {
                        float z=start+Pick(0,27);
                        float inset=Pick(-.32f,j<110?1.37f:13);
                        float at=x+side*(width+inset+.23f*Sin(z*.81f));
                        if(road==0 && (z>-17 || (!winter && z>-53)))continue;
                        if(road==1 && z<46 && at>-7)continue;
                        if(road==2)
                        {
                            at=(block==0?-1:1)*Pick(4.6f,27.9f);
                            inset=Pick(.51f,winter?1.46f:1.23f);
                            z=-14+side*inset;
                        }
                        float density=PerlinNoise(83+at*.48f,147+z*.32f);
                        if(density<(winter?.47f:.32f))continue;
                        float h=Pick(.28f,.81f)*density*Lerp(.58f,1,Clamp01(inset));
                        for(int k=0;k<5;k++)
                        {
                            var p=new V(at+Pick(-.23f,.23f),-.018f,z+Pick(-.21f,.21f));
                            float a=Pick(0,PI);
                            var w=new V(Sin(a),0,Cos(a))*Pick(.062f,.163f);
                            patch.GrassFan(mat,p,w,new V(Pick(-.067f,.102f),h*Pick(.67f,1.36f),Pick(-.082f,.093f)));
                        }
                    }
                    patch.Save(season+"Sedge"+road+block,group);
                }
            }
        }

        internal static void CroftWindows()
        {
            const string path=Surfaces.Dir+"/HornPane.mat";
            var horn=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!horn)
            {
                horn=new Material(Shader.Find("Wolf/Horn Pane"));
                AssetDatabase.CreateAsset(horn,path);
            }
            var wood=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C7AD8A_29.mat");
            var iron=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_C2CFDB_45.mat");
            var trim=new Carving();
            foreach(var house in Object.FindObjectsByType<Transform>().Where(t=>t.name=="Croft").OrderBy(t=>t.position.z))
            foreach(int side in Sides)
            {
                var p=house.position+new V(side*house.localScale.x*.315f,.29f,-house.localScale.z*.5f);
                // Fit between the baked orange pane and the projecting mullions.
                trim.Box(horn,p+V.back*.152f,.79f,.77f,.009f);
                var grain=Quaternion.Euler(0,0,90);
                trim.Box(wood,p+new V(0,.535f,-.105f),new V(.089f,1.15f,.26f),grain);
                trim.Box(wood,p+new V(0,-.553f,-.046f),new V(.114f,1.14f,.333f),grain);
                for(int j=0;j<4;j++)
                    trim.Box(wood,p+new V(side*(.59f+j*.125f),0,-.125f),.119f,.966f,.068f);
                foreach(int end in Sides)
                {
                    var strap=p+new V(side*.742f,end*.305f,-.173f);
                    trim.Box(iron,strap,.59f,.054f,.033f);
                    foreach(int rivet in Sides)
                        trim.Box(iron,strap+new V(.202f*rivet,0,-.021f),.034f,.034f,.023f);
                }
            }
            trim.Save("CroftWindows",GameObject.Find("Outfields").transform);
        }

        internal static void Pastures()
        {
            var field=GameObject.Find("Fields");
            var group=Group("Outfields",field.transform.parent);
            CroftWindows();
            var rng=new System.Random(87129);
            float Pick(float lo,float hi)=>Lerp(lo,hi,(float)rng.NextDouble());
            var crofts=Object.FindObjectsByType<Transform>().Where(t=>t.name=="Croft").OrderBy(t=>t.position.z).ToArray();
            foreach(var house in crofts)
            {
                if(house.position.z> -40 || Pick(0,1)>.67f)continue;
                Drift("Peat smoke",house.position+new V(0,4.03f,1.31f),new V(.44f,.72f,.12f),
                    new Color(.37f,.35f,.31f,.145f),new Color(.66f,.65f,.61f,.068f),4.8f,6.8f,.87f,4.6f,.74f,.55f,group);
            }
            const string path=Surfaces.Dir+"/BentGrass.mat";
            var grass=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!grass)
            {
                grass=new Material(Shader.Find("Wolf/Bent Grass"));
                AssetDatabase.CreateAsset(grass,path);
            }
            var wood=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C7AD8A_29.mat");
            var bark=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"knotted_pine_bark_78614F_25.mat");
            foreach(int side in Sides)
            {
                for(int chunk=0;chunk<6;chunk++)
                {
                    float start=-180+chunk*28;
                    var patch=new Carving();
                    for(int i=0;i<1050;i++)
                    {
                        float x=Pick(5.17f,42);
                        if(i<250)x=Pick(5.14f,9.5f);
                        float z=Pick(start,start+28);
                        var p=new V(side*x,-.016f,z);
                        if(crofts.Any(h=>Abs(z-h.position.z)<5.12f && (Abs(x-Abs(h.position.x))<3.6f || (x<Abs(h.position.x) && Abs(z-h.position.z)<1.08f))))continue;
                        float cover=PerlinNoise(47+p.x*.21f,91+z*.166f);
                        if(cover<.30f)continue;
                        float height=Pick(.25f,.97f)*cover;
                        for(int j=0;j<5;j++)
                        {
                            var foot=p+new V(Pick(-.41f,.41f),0,Pick(-.4f,.4f));
                            float angle=Pick(0,PI);
                            var w=new V(Sin(angle),0,Cos(angle))*Pick(.1f,.22f);
                            var rise=new V(Pick(-.075f,.12f),height*Pick(.63f,1.18f),Pick(-.09f,.09f));
                            patch.GrassFan(grass,foot,w,rise);
                        }
                    }
                    // Boundary rails sit outside the playable lane.
                    var post=new V(side*Pick(26,33),0,start+1);
                    for(int j=0;j<9;j++)
                    {
                        var next=post+new V(Pick(-.42f,.42f),0,Pick(2.5f,3.1f));
                        patch.Tube(bark,post,post+new V(Pick(-.11f,.11f),Pick(1.12f,1.44f),.02f),.105f,.077f,6);
                        if(j<8)for(int rail=0;rail<2;rail++)
                        {
                            var lift=V.up*(.42f+rail*.49f);
                            patch.Beam(wood,post+lift,next+lift+V.up*Pick(-.084f,.073f),.091f,.12f);
                        }
                        if(j%4==0)
                            FieldArt.Place("Summer",group,post+V.right*side*Pick(2,9),Pick(0,360),Pick(1.06f,1.93f));
                        post=next;
                    }
                    patch.Save("Pasture"+(side<0?"West":"East")+chunk,group);
                }
            }
        }
    }
}