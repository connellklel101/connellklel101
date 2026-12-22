using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wolf.EditorTools
{
    // Decorative shells use the collision blocks as anchors, leaving navigation and triggers intact.
    internal static class HouseFinish
    {
        const string Label = "Hewn timbers and reedwork";

        internal static Transform Place(Transform yard,string id,Vector3 point,params string[] materials)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Wolf/Art/Houses/"+id+".obj");
            var mesh=source.GetComponentInChildren<MeshFilter>().sharedMesh;
            if(mesh.subMeshCount!=materials.Length)throw new InvalidDataException(id);
            var detail=SandboxKit.Group(id,yard);
            detail.localPosition=point;
            detail.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            detail.gameObject.AddComponent<MeshRenderer>().sharedMaterials=System.Array.ConvertAll(materials,
                m=>AssetDatabase.LoadAssetAtPath<Material>((m is "Tallow" or "M_NightSea_Water"?Surfaces.Dir+"/":m is "M_HornLight" or "M_Coals" or "M_Vellum" or "M_HorseHair" or "M_UmberMane" or "M_AmberMane"?SandboxKit.MaterialDir+"/":FieldArt.Folder)+m+".mat") ?? throw new FileNotFoundException(m));
            return detail;
        }

        internal static void HallFeast(Transform people)
        {
            var scop=people.Find("Godric_Scop").GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            scop.Lyre=Place(scop.transform,"Lyre",new Vector3(-.09f,1.19f,.39f),
                "medieval_wood_966E42_23","medieval_wood_DBCCA8_26","medieval_wood_0F0F12_26",
                "M_Vellum","shield_iron_FCB25C_41","poly_wool_herringbone_F7E6B5_21");
            var teacher=people.Find("Cenwulf").GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            teacher.Trainer=PracticeSword(teacher.transform);
            teacher.Trainer.localPosition=new Vector3(.36f,1.08f,.25f);
            teacher.PupilSword=PracticeSword(teacher.transform);
            teacher.PupilSword.localPosition=new Vector3(-.36f,1.08f,.25f);
            teacher.PupilSword.localScale=Vector3.one*.78f;
            Place(people,"Cakes",new Vector3(4.71f,1.051f,17.04f),"medieval_wood_966E42_23","shield_iron_FCB25C_41",
                "medieval_wood_C46E26_19","shield_iron_C27A3B_38","M_Vellum","shield_iron_FCB25C_41");
            Place(people,"Trout",new Vector3(3.74f,1.051f,17.02f),"shield_iron_C2CFDB_45","brown_leather_C9966E_42",
                "medieval_wood_362E29_17","brown_leather_C79C7A_28","mossy_rock_758C6A_22","M_Vellum");
        }

        internal static Transform PracticeSword(Transform parent) =>
            Place(parent,"Waster",Vector3.zero,"medieval_wood_DBCCA8_26","medieval_wood_966E42_23","brown_leather_8A5C38_21");

        internal static void Trail(Transform flour,Transform bone)
        {
            Place(flour,"Flour",new Vector3(.92f,0,0),"poly_wool_herringbone_BAA375_15",
                "poly_wool_herringbone_702921_19","poly_wool_herringbone_F7E6B5_21","M_Vellum");
            Place(bone,"Marrow",Vector3.zero,"M_Vellum","brown_leather_C4A67A_42",
                "brown_leather_8C6657_32","brown_leather_C9966E_42").localRotation=Quaternion.Euler(0,-44,0);
            var dust=SandboxKit.Mat("M_PawFlour",Color.white,.08f);
            dust.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Wolf/Art/Houses/PawFlour.png"));
            dust.SetFloat("_AlphaClip",1);
            dust.SetFloat("_Cutoff",.43f);
            dust.EnableKeyword("_ALPHATEST_ON");
            dust.SetOverrideTag("RenderType","TransparentCutout");
            dust.renderQueue=2450;
            SandboxKit.Block(PrimitiveType.Quad,"Paw prints",flour,new Vector3(0,.013f,0),
                Quaternion.Euler(90,0,0),new Vector3(2.4f,1.2f,1),dust,false)
                .GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        internal static void Saddle(Transform horse)
        {
            string Hair(float r,float g,float b)=>FieldArt.Surface("KolfaxiMane",new Color(r,g,b),.25f,true,false).name;
            Place(horse,"KolfaxiHair",Vector3.zero,Hair(.109f,.078f,.063f),Hair(.207f,.143f,.11f),Hair(.334f,.231f,.143f));
            Place(horse,"KolfaxiBridle",Vector3.zero,"brown_leather_C9966E_42","brown_leather_8A5C38_21",
                "shield_iron_FCB25C_41","M_HorseHair");
            Place(horse,"KolfaxiSaddle",Vector3.zero,
                horse.name=="Escort"?"poly_wool_herringbone_315943_21":"poly_wool_herringbone_702921_19",
                "poly_wool_herringbone_BAA375_15","brown_leather_C9966E_42","brown_leather_8A5C38_21",
                "shield_iron_FCB25C_41","poly_wool_herringbone_F7E6B5_21");
        }

        internal static void Grove(Transform[] staves)
        {
            const string oak="medieval_wood_C79C75_24", bark="knotted_pine_bark_78614F_25",
                iron="shield_iron_52524F_37", brass="shield_iron_FCB25C_41";
            Place(staves[0],"ThornPost",Vector3.zero,oak,bark,iron,brass,"mossy_rock_24211F_14");
            Place(staves[1],"RoadPost",Vector3.zero,oak,"knotted_pine_bark_3D2B21_13",iron,brass,"medieval_wood_DBCCA8_26");
            Place(staves[2],"HomePost",Vector3.zero,bark,oak,iron,"shield_iron_C2CFDB_45","brown_leather_8A5C38_21",brass);
            const string path=Surfaces.Dir+"/RuneInlay.mat";
            var rune=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!rune)
            {
                rune=new Material(AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+brass+".mat"));
                AssetDatabase.CreateAsset(rune,path);
            }
            rune.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
            rune.SetColor("_EmissionColor",new Color(.36f,.16f,.037f));
            rune.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(rune);
            for(int i=0;i<staves.Length;i++)
            {
                var t=staves[i];
                t.Find("Stave").GetComponent<MeshRenderer>().enabled=false;
                // Stagger the inlay faces by a fraction of a millimetre at crossing strokes.
                int layer=0;
                void Cut(float x,float y,float u,float v)
                {
                    var dir=new Vector3(u-x,v-y,0);
                    var point=new Vector3((x+u)*.5f,1.6f+(y+v)*.5f,-.279f-.0005f*layer++);
                    SandboxKit.Block(PrimitiveType.Cube,"Rune",t,point,Quaternion.FromToRotation(Vector3.up,dir),
                        new Vector3(.052f,dir.magnitude+.024f,.016f),rune,false);
                }
                if(i<2)
                {
                    Cut(-.19f,-.57f,-.19f,.57f);
                    float top=i==0?.31f:.57f;
                    Cut(-.19f,top,.216f,top-.293f);
                    Cut(.216f,top-.293f,-.19f,top-.586f);
                    if(i==1)Cut(-.19f,-.016f,.23f,-.57f);
                }
                else
                {
                    Cut(0,.49f,-.256f,.155f);
                    Cut(0,.49f,.256f,.155f);
                    Cut(-.256f,.155f,.256f,-.515f);
                    Cut(.256f,.155f,-.256f,-.515f);
                }
            }
        }

        internal static void OfferingCoals()
        {
            var detail=new Carving();
            var basalt=FieldArt.Surface("mossy_rock",new Color(.14f,.13f,.12f),.14f);
            var iron=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_52524F_37.mat");
            var brass=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_FCB25C_41.mat");
            var coal=AssetDatabase.LoadAssetAtPath<Material>(SandboxKit.MaterialDir+"/M_Coals.mat");
            var rng=new System.Random(881);
            foreach(var light in Object.FindObjectsByType<Light>())
            {
                if(light.name!="Offering" && light.name!="Gate fire")continue;
                var p=light.transform.position;
                p.y=.527f;
                detail.Tube(basalt,p-Vector3.up*.02f,p,.46f,.46f,18);
                for(int j=0;j<24;j++)
                {
                    float a=j*Mathf.PI/12;
                    var d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var q=p+.456f*d;
                    var next=p+.456f*new Vector3(Mathf.Cos(a+Mathf.PI/12),0,Mathf.Sin(a+Mathf.PI/12));
                    detail.Beam(iron,q,next,.06f,.09f);
                    if(j%3==0)detail.Oval(brass,q+d*.031f,.015f,.015f,.015f,6);
                }
                for(int j=0;j<56;j++)
                {
                    float a=j*2.4f, r=.37f*Mathf.Sqrt(j/56f);
                    var q=p+r*new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    detail.Oval(j%4==1?coal:basalt,q,.08f,.032f+.065f*(float)rng.NextDouble(),.078f,6);
                }
            }
            detail.Save("Offering coals");
        }

        internal static void RavenHangings(Transform hall)
        {
            const string file=Surfaces.Dir+"/RavenWeave";
            var cloth=AssetDatabase.LoadAssetAtPath<Material>(file+".mat");
            if(!cloth)
            {
                cloth=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                cloth.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(file+".png");
                cloth.SetFloat("_Smoothness",.13f);
                cloth.SetFloat("_Cull",0);
                AssetDatabase.CreateAsset(cloth,file+".mat");
            }
            var mesh=AssetDatabase.LoadAssetAtPath<GameObject>(file+".obj").GetComponentInChildren<MeshFilter>().sharedMesh;
            foreach(Transform banner in hall)
            {
                if(banner.name!="Banner")continue;
                banner.GetComponent<MeshRenderer>().enabled=false;
                var t=SandboxKit.Group("RavenWeave",hall);
                t.localPosition=banner.localPosition-Vector3.right*Mathf.Sign(banner.localPosition.x)*.07f;
                t.localRotation=Quaternion.Euler(0,t.localPosition.x>0?90:-90,0);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=cloth;
            }
            foreach(int side in new[]{-1,1})
                Place(hall,"GablePost",new Vector3(side*3.5f,0,44.71f),"medieval_wood_C7AD8A_29","knotted_pine_bark_78614F_25",
                    "shield_iron_52524F_37","shield_iron_FCB25C_41","mossy_rock_24211F_14");
        }

        internal static void RaidGate(Wolf.Combat.FarmRaid raid)
        {
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_78614F_25",iron="shield_iron_52524F_37",
                brass="shield_iron_FCB25C_41";
            var root=raid.Gate.transform.parent;
            raid.Gate.GetComponent<MeshRenderer>().enabled=false;
            var frame=Place(root,"GateFrame",Vector3.zero,oak,dark,iron,brass,"medieval_wood_0F0F12_26");
            Transform Wing(int side)
            {
                var wing=SandboxKit.Group("Hinge",frame);
                wing.localPosition=new Vector3(side*2.79f,.025f,0);
                Place(wing,"GateWing",Vector3.zero,oak,dark,iron,"shield_iron_C2CFDB_45",brass).localScale=new Vector3(-side,1,1);
                var panel=wing.gameObject.AddComponent<BoxCollider>();
                panel.center=new Vector3(-side*1.39f,1.15f,0);
                panel.size=new Vector3(2.78f,2.3f,.13f);
                return wing;
            }
            raid.LeftWing=Wing(-1);
            raid.RightWing=Wing(1);
            foreach(Transform t in root)
            {
                if(t.name=="Gatepost")t.GetComponent<MeshRenderer>().enabled=false;
                if(t.name!="Fence")continue;
                float span=t.localScale.x;
                int count=Mathf.CeilToInt(span/2.53f);
                for(int i=0;i<count;i++)
                {
                    var p=t.localPosition+Vector3.right*(span*((i+.5f)/count-.5f));
                    p.y=0;
                    var bay=Place(frame,"Hurdle",p,dark,oak,"medieval_wood_C9AB7A_29",iron,"brown_leather_C4A67A_42");
                    bay.localScale=new Vector3((i%2==0?-1:1)*span/(count*2.2f),1-.02f*(i%3),1);
                }
            }
        }

        internal static void LandingCamp(Wolf.Cinematics.Monastery story)
        {
            var yard=GameObject.Find("Hull").transform.parent;
            foreach(Transform child in yard)
            {
                if(child.name is "Hull" or "Boat rail")child.GetComponent<MeshRenderer>().enabled=false;
                if(child.name=="Ship shield")child.gameObject.SetActive(false);
            }
            var boat=SandboxKit.Group("Beached Sea-Wolf",yard);
            boat.localPosition=new Vector3(-4,.79f,-32.76f);
            boat.localRotation=Quaternion.Euler(0,90,0);
            foreach(Transform child in story.Ship)
            {
                if(child.name is not ("Clinker" or "HullDeck" or "WolfStem" or "SeaShield" or "Spar" or "KeelAndRigging" or "SeaChest"))continue;
                Object.Instantiate(child,boat,false).name=child.name;
            }
            Sail(boat,false);
            var seat=SandboxKit.Group("Night watch",yard);
            story.BeachSeat=seat.gameObject;
            seat.localPosition=new Vector3(-5.11f,.014f,-30.21f);
            Place(seat,"Blanket",Vector3.zero,"poly_wool_herringbone_29458C_21","poly_wool_herringbone_F7E6B5_21",
                "poly_wool_herringbone_8C1712_21","poly_wool_herringbone_BAA375_15");
            Place(seat,"Wineskin",new Vector3(.96f,.025f,.1f),"brown_leather_C9966E_42","brown_leather_8A5C38_21",
                "brown_leather_C4A67A_42","medieval_wood_DBCCA8_26","shield_iron_FCB25C_41");
            HaldwickBuilder.Fire("Lamplight",seat,new Vector3(1.4f,.94f,1.67f),2.6f,4.3f);
        }

        internal static void OuseCargo(Transform yard)
        {
            const string oak="medieval_wood_C79C75_24",dark="medieval_wood_362E29_17",iron="shield_iron_52524F_37",
                rope="brown_leather_C4A67A_42",linen="poly_wool_herringbone_F7E6B5_21";
            var dock=SandboxKit.Group("Ouse cargo",yard);
            for(int i=0;i<6;i++)
            {
                // The north berth backs onto the city wall.
                var p=i==5?new Vector3(27.1f,0,12.8f):new Vector3(28.965f,0,-19+15*(i/2)+(i%2==0?-5.1f:5.1f));
                Transform goods=(i%3) switch {
                    0=>Place(dock,"Cargo",p,oak,dark,iron,rope,i==0?"poly_wool_herringbone_702921_19":"poly_wool_herringbone_315943_21",linen),
                    1=>Place(dock,"Catch",p,oak,dark,rope,"medieval_wood_DBCCA8_26",iron),
                    _=>Place(dock,"Sacks",p,oak,rope,"medieval_wood_DBCCA8_26","poly_wool_herringbone_BAA375_15",linen)
                };
                goods.localRotation=Quaternion.Euler(0,i%2==0?-6:176,0);
                var box=goods.gameObject.AddComponent<BoxCollider>();
                box.size=new Vector3(1.38f,.81f,.74f);
                box.center=Vector3.up*.405f;
            }
        }

        static Transform Scorched(Transform parent,Vector3 point) =>
            Place(parent,"Scorched",point,"medieval_wood_DBCCA8_26","medieval_wood_C7AD8A_29",
                "mossy_rock_96A1B0_22","thatch_roof_angled_917A59_21","shield_iron_C2CFDB_45","medieval_wood_0F0F12_26","M_Coals");

        internal static void Casks(Transform yard)
        {
            foreach(Transform barrel in yard)
            {
                if(barrel.name!="Barrel")continue;
                barrel.GetComponent<MeshRenderer>().enabled=false;
                FieldArt.Place("OakCask0",yard,barrel.localPosition,barrel.position.z*67,1.15f);
            }
        }

        internal static void Brands(Transform pivot)
        {
            var bed=SandboxKit.Group("Smouldering debris",pivot);
            Coals(bed);
            bed.localScale=new Vector3(1.5f,.73f,1.46f);
            var flame=pivot.Find("Fire");
            flame.localPosition=Vector3.up*.35f;
            var main=flame.GetComponent<ParticleSystem>().main;
            main.startSizeY=new ParticleSystem.MinMaxCurve(.79f,1.16f);
        }

        internal static void Horn()
        {
            var horn=SandboxKit.Mat("M_HornLight",new Color(1,.72f,.28f,.63f),.21f);
            horn.shader=Shader.Find("Universal Render Pipeline/Unlit");
            horn.SetFloat("_Surface",1);
            horn.SetFloat("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            horn.SetFloat("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            horn.SetFloat("_ZWrite",0);
            horn.SetFloat("_Cull",0);
            horn.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            horn.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(horn);
        }

        internal static void Patrol(Transform guard)
        {
            const string iron="shield_iron_52524F_37",bronze="shield_iron_C27A3B_38",
                leather="brown_leather_8A5C38_21",steel="shield_iron_C2CFDB_45";
            Horn();
            var pose=guard.GetComponentInChildren<Wolf.Player.UlfrPose>(true);
            pose.WatchLamp=Place(guard,"WatchLamp",new Vector3(.42f,.98f,.25f),
                iron,bronze,"poly_wool_herringbone_F7E6B5_21","M_Coals",leather,"M_HornLight");
            pose.WatchPole=Place(guard,"GuardSpear",new Vector3(-.42f,1.1f,.1f),
                "medieval_wood_C79C75_24",leather,iron,steel,bronze);
        }

        internal static void RaidGear(Wolf.Stealth.HideAndRun run)
        {
            foreach(var raider in run.Raiders)
            {
                var axe=Place(raider.transform,"Hew",new Vector3(.38f,.91f,.31f),"knotted_pine_bark_78614F_25",
                    "brown_leather_8A5C38_21","shield_iron_52524F_37","shield_iron_C2CFDB_45","shield_iron_FCB25C_41");
                axe.localScale=Vector3.one*.76f;
                raider.GetComponentInChildren<Wolf.Player.UlfrPose>(true).RaidAxe=axe;
            }
            foreach(var hazard in run.Hazards)
            {
                var pivot=hazard.Body;
                if(hazard.Kind==Wolf.Stealth.HazardKind.Fire)
                {
                    var fire=LevelDetail.Flame(Vector3.up*.06f,2.25f,2.25f,1.65f,pivot);
                    LevelDetail.FireMotion(fire);
                    var main=fire.main;
                    main.startSizeX=new ParticleSystem.MinMaxCurve(.42f,.88f);
                    main.startSizeY=new ParticleSystem.MinMaxCurve(.86f,1.52f);
                    main.startSpeed=new ParticleSystem.MinMaxCurve(.96f,1.72f);
                    LevelDetail.WatchSmoke(pivot);
                    Brands(pivot);
                    foreach(var ps in pivot.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        var settings=ps.main;
                        settings.scalingMode=ParticleSystemScalingMode.Hierarchy;
                    }
                }
                else
                {
                    Place(pivot,"Rafter",Vector3.zero,"medieval_wood_C79C75_24","medieval_wood_0F0F12_26",
                        "medieval_wood_DBCCA8_26","shield_iron_52524F_37","M_Coals");
                    var flame=SandboxKit.Group("Burning end",pivot);
                    flame.localPosition=Vector3.up*3.63f;
                    LevelDetail.FireMotion(LevelDetail.Flame(Vector3.zero,.32f,.32f,.76f,flame));
                    LevelDetail.WatchSmoke(flame);
                    hazard.Flame=flame;
                }
            }
        }

        internal static void Sack(Wolf.Cinematics.HaldwickFall stage)
        {
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_3D2B21_13",
                iron="shield_iron_52524F_37",gold="shield_iron_FCB25C_41",silver="shield_iron_C2CFDB_45",
                blue="poly_wool_herringbone_29458C_21";
            var yard=stage.HallCast.transform.parent.Find("Yard");
            Place(yard,"BurhDoor",new Vector3(0,0,-20.26f),oak,dark,iron,gold,"poly_wool_herringbone_F7E6B5_21");
            foreach(int side in new[]{-1,1})
            {
                var lamp=Place(yard,"HangingBowl",new Vector3(side*2.46f,2.14f,-20.68f),oak,iron,gold,"M_Coals");
                LevelDetail.FireMotion(LevelDetail.Flame(Vector3.zero,.25f,.25f,.41f,lamp));
                HaldwickBuilder.Fire("Porch light",lamp,new Vector3(0,.16f,-.26f),3,5);
            }
            Place(stage.HallCast.transform,"Chair",new Vector3(-.48f,.25f,18.69f),oak,iron,gold,"brown_leather_8A5C38_21",blue);
            var raid=SandboxKit.Group("Looting",stage.HallCast.transform);
            for(int i=-4;i<=4;i++)
            {
                var crest=new Vector3(i*1.7f,7.4f-Mathf.Abs(i)*.68f,-20.13f);
                LevelDetail.AshbyFire(LevelDetail.Flame(crest,1.65f,.79f,1.63f,raid));
                if(i%2==0)LevelDetail.RoofSmoke(raid,crest);
                if(i%3==0)HaldwickBuilder.Fire("Roof glow",raid,crest+new Vector3(0,.14f,-1.09f),19,10);
            }
            var fire=SandboxKit.Group("Spilled coals",raid);
            fire.localPosition=new Vector3(-32.25f,0,-49.94f);
            fire.localScale=Vector3.one*.44f;
            Coals(fire);
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*.17f,.41f,.36f,.52f,fire));
            Transform Man(string role,Vector3 at,float yaw)
            {
                var man=HaldwickBuilder.Actor(role,raid,at,yaw,1.81f,PlaceholderFigures.Raider).transform;
                foreach(var collider in man.GetComponentsInChildren<Collider>())Object.DestroyImmediate(collider);
                return man;
            }
            foreach(var (x,z,yaw) in new[]{(-5.1f,-32.1f,109),(.78f,-30.7f,-32),(-3.8f,-27.5f,-98),
                (2.31f,-25.6f,132),(-1.52f,-23.7f,28),(2.44f,-36.71f,119)})
            {
                var man=Man("Fyrdman",new Vector3(x,.139f,z),yaw);
                man.localRotation*=Quaternion.Euler(-90,0,9);
                PropModels.Shield("Dropped shield",raid,new Vector3(x+.82f,.078f,z-.94f),Quaternion.Euler(-90,yaw,0),
                    PlaceholderFigures.Haldwick,PropModels.Bone);
            }
            stage.Porter=Man("Warrior",new Vector3(0,0,-26),208).GetComponentInChildren<Wolf.Player.UlfrPose>();
            stage.Spoils=Place(stage.Porter.transform.parent,"Spoils",new Vector3(0,.83f,.44f),oak,iron,gold,silver,blue,"shield_iron_FFFF85_52");
            HaldwickBuilder.Fire("Reflected fire",raid,new Vector3(-4.3f,2.83f,-35.5f),8,9);
            HaldwickBuilder.Fire("Eave light",raid,new Vector3(2.8f,1.51f,-29),10,11);
            raid.gameObject.SetActive(false);
        }

        internal static void YardCover(Transform yard)
        {
            const string oak="medieval_wood_C79C75_24",dark="medieval_wood_362E29_17",iron="shield_iron_52524F_37",
                steel="shield_iron_C2CFDB_45",rope="brown_leather_C4A67A_42",straw="thatch_roof_angled_FFFFFF_21";
            foreach(var old in yard.GetComponentsInChildren<MeshRenderer>(true))
                if(old.name is "Haystack" or "HayCart" or "HayCart_Load" or "HayCart_Wheel" or "Crates" or "Brazier_Well" or "Brazier" or "Woodpile")
                    old.enabled=false;
            var gate=yard.Find("Gate fire");
            HaldwickBuilder.Fire("Ember light",yard,new Vector3(-32.22f,.73f,-49.95f),2.7f,4.2f);
            gate.localPosition=new Vector3(-34.34f,0,-48.42f);
            gate.localScale=new Vector3(1,1.44f,1);
            Place(yard,"Hayrick",new Vector3(12,0,-35),"thatch_roof_angled_917A59_21",straw,"thatch_roof_angled_8F755C_18",oak,rope);
            Place(yard,"HayCart",new Vector3(-12,0,-36),oak,iron,"brown_leather_8A5C38_21",straw,rope).name="Laden hay cart";
            Place(yard,"Cargo",new Vector3(-14,0,-53.4f),oak,dark,iron,rope,"poly_wool_herringbone_702921_19",
                "poly_wool_herringbone_F7E6B5_21").localScale=new Vector3(1.41f,.86f,1.22f);
            foreach(float z in new[]{-29.68f,-30.32f})
                Place(yard,"CoverOak",new Vector3(8,0,z),oak,"knotted_pine_bark_78614F_25","OakRings",rope,"knotted_pine_bark_3D2B21_13").localScale=new Vector3(.9f,1.12f,.79f);
            foreach(string name in new[]{"Brazier_Well","Brazier"})
            {
                var post=yard.Find(name);
                var bowl=Place(yard,"Brazier",post.localPosition-Vector3.up*post.localScale.y,iron,"shield_iron_C27A3B_38",steel,
                    "mossy_rock_24211F_14","mossy_rock_96A1B0_22","M_Coals");
                bowl.name=name+" basket";
                bowl.localScale=Vector3.one*(post.localScale.x/.7f);
                LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*.79f,.34f,.36f,.64f,bowl));
            }
        }

        internal static void Postern(Transform world)
        {
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_3D2B21_13",pale="medieval_wood_DBCCA8_26",
                iron="shield_iron_52524F_37",steel="shield_iron_C2CFDB_45",rope="brown_leather_C4A67A_42",
                shale="mossy_rock_57544F_24",stone="mossy_rock_96A1B0_22";
            var yard=world.Find("Yard");
            var raid=world.Find("Raid");
            // Keep the existing colliders and cover volumes for both routes.
            foreach(string name in new[]{"Postern_Bar","Ravine_N","Ravine_S","Ravine_End","Well","Well_Beam","Well_Post_E","Well_Post_W"})
                yard.Find(name).GetComponent<MeshRenderer>().enabled=false;
            foreach(string name in new[]{"Handcart","Trough","WaterButt"})
                raid.Find(name).GetComponent<MeshRenderer>().enabled=false;
            var gate=new Vector3(-35,0,-50);
            Place(yard,"Postern",gate,oak,dark,iron,"shield_iron_C27A3B_38",stone);
            Place(yard,"Ravine",gate+Vector3.left*.3f,shale,stone,"mossy_rock_24211F_14","mossy_rock_758C6A_22","mossy_rock_BABDC4_31");
            var sconce=SandboxKit.Group("Gate fire",yard);
            YardCover(yard);
            Casks(yard);
            Beacon(sconce);
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*1.72f,.23f,.23f,.59f,sconce));
            var well=Place(yard,"Well",new Vector3(0,0,-42),stone,shale,"mossy_rock_544F47_11",oak,rope,iron,iron);
            well.localScale=Vector3.one*1.16f;
            Place(raid,"OakTrough",new Vector3(1,0,-35.8f),"medieval_wood_C7AD8A_29",pale,steel,rope).localScale=new Vector3(.55f,1,.84f);
            var butt=Place(raid,"Butt",new Vector3(-8.5f,0,-50.6f),oak,pale,dark,iron,steel,"M_NightSea_Water",rope);
            butt.localRotation=Quaternion.Euler(0,23,0);
            var handcart=SandboxKit.Group("Oak cart",raid);
            handcart.localPosition=new Vector3(-21,0,-49.6f);
            handcart.localRotation=Quaternion.Euler(0,90,0);
            handcart.localScale=new Vector3(.52f,.69f,.67f);
            Place(handcart,"WainBody",Vector3.zero,oak,dark,pale,iron,rope);
            Place(handcart,"WainWheels",Vector3.up*.653f,oak,dark,pale,iron);
        }

        internal static void Heirlooms(Wolf.Cinematics.HaldwickFall stage)
        {
            const string gold="shield_iron_FCB25C_41", brass="shield_iron_C27A3B_38", steel="shield_iron_C2CFDB_45",
                iron="shield_iron_52524F_37", hide="brown_leather_8A5C38_21", red="poly_wool_herringbone_702921_19";
            var hall=stage.HallCast.transform;
            stage.Torc=Place(hall,"Torc",Vector3.zero,gold,brass,"shield_iron_FFFF85_52",red);
            stage.Sword=Place(hall,"Heir",Vector3.zero,steel,"shield_iron_FFFFFF_51",iron,
                gold,hide,"knotted_pine_bark_3D2B21_13",red,"shield_iron_526E7D_88");
            stage.Axe=Place(hall,"Hew",Vector3.zero,"knotted_pine_bark_78614F_25",hide,iron,steel,gold);
        }

        internal static void Strand(Wolf.Cinematics.HaldwickFall stage)
        {
            var coast=stage.Strand.transform;
            Place(coast,"Shore",Vector3.zero,"mossy_rock_57544F_24","mossy_rock_758C6A_22","mossy_rock_96A1B0_22","mossy_rock_24211F_14");
            var hall=Scorched(coast,new Vector3(0,4,19.4f));
            hall.localScale=new Vector3(2.18f,1.28f,1.18f);
            for(int i=-5;i<=5;i++)
            {
                var point=new Vector3(i*1.46f,7.25f+.32f*Mathf.Cos(i*4),15.63f);
                LevelDetail.AshbyFire(LevelDetail.Flame(point,1.48f,.62f,1.9f,coast));
                if(i%2==0)
                {
                    var crest=point+new Vector3(0,2.6f,2.31f);
                    LevelDetail.AshbyFire(LevelDetail.Flame(crest,2,.65f,2.5f,coast));
                    LevelDetail.RoofSmoke(coast,crest);
                }
            }
            var ship=stage.Ship;
            ShipFittings(ship,false);
            var men=new Transform[6];
            int n=0;
            foreach(Transform child in ship)
                if(child.name=="Oarsman")men[n++]=child;
            Sweeps(ship,men,out stage.Oars,out stage.Rowers);
            ship.Find("GreyJarl").localPosition=new Vector3(-.6f,.02f,1.11f);
            ship.Find("Aldric").localPosition=new Vector3(.32f,.43f,0);
        }

        internal static void Burn(Transform wall)
        {
            wall.GetComponent<MeshRenderer>().enabled=false;
            var shell=Scorched(wall,Vector3.down*.5f);
            var size=wall.localScale;
            shell.localScale=new Vector3(1/size.x,1/size.y,1/size.z);
        }

        internal static void Bindings(Transform cart)
        {
            Place(cart,"Fetters",Vector3.zero,"shield_iron_52524F_37","medieval_wood_0F0F12_26","shield_iron_C2CFDB_45").gameObject.SetActive(false);
            Place(cart,"Dressing",Vector3.zero,"poly_wool_herringbone_F7E6B5_21","poly_wool_herringbone_BAA375_15","poly_wool_herringbone_702921_19").gameObject.SetActive(false);
        }

        internal static void WellTrack(Transform yard)
        {
            var track=new Carving();
            var road=AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir+"/AshbyThaw.mat");
            track.Patch(road,new Vector3(3.5f,.003f,-75),new Vector3(3.5f,.003f,-64),
                new Vector3(8.9f,.003f,-64),new Vector3(8.9f,.003f,-75));
            var stone=FieldArt.Surface("mossy_rock",new Color(.42f,.38f,.33f),.48f);
            var chip=FieldArt.Surface("medieval_wood",new Color(.59f,.43f,.26f),.23f);
            var random=new System.Random(883);
            float Pick()=> (float)random.NextDouble();
            for(int i=0;i<280;i++)
            {
                var p=new Vector3(4.4f,.002f,-70)+Quaternion.Euler(0,360*Pick(),0)*Vector3.forward*(.96f+1.7f*Pick());
                if(Mathf.Abs(p.x-4.07f)<.21f && Mathf.Abs(p.z+71.53f)<.14f)continue;
                float r=.009f+.029f*Pick();
                if(i%5==0)track.Box(chip,p,new Vector3(r*.41f,.011f,3*r),Quaternion.Euler(4,360*Pick(),2));
                else track.Tube(stone,p,p+Vector3.up*r*.55f,r,r*.58f,5,.71f);
            }
            track.Save("Well track",yard);
        }

        internal static void Green(Transform yard)
        {
            const string oak="medieval_wood_C79C75_24",bark="knotted_pine_bark_3D2B21_13",
                pale="medieval_wood_DBCCA8_26",iron="shield_iron_52524F_37",rope="brown_leather_C4A67A_42";
            var green=SandboxKit.Group("Burnt crofts",yard);
            foreach(var (x,z,yaw,size) in new[]{
                (-12,-86,13,.94f),(-6,-79,91,.83f),(8,-81,155,1.08f),
                (-11,-58,-7,1.17f),(-6,-53,75,.83f),(11,-53,-132,1f),(5,-58,176,.88f)})
            {
                var ash=Place(green,"Cinders",new Vector3(x,0,z),"mossy_rock_57544F_24","mossy_rock_96A1B0_22",
                    "brown_mud_rocks_01_8A8778_63","medieval_wood_0F0F12_26",bark,"M_Coals");
                ash.localRotation=Quaternion.Euler(0,yaw,0);
                ash.localScale=new Vector3(size,1,size);
                if(size>.9f)LevelDetail.WatchSmoke(ash);
            }
            var cart=SandboxKit.Group("Broken wain",green);
            cart.localPosition=new Vector3(6.89f,1.13f,-67.1f);
            cart.localRotation=Quaternion.Euler(0,-9,90);
            Place(cart,"WainBody",Vector3.zero,oak,bark,pale,iron,rope);
            Place(cart,"WainWheels",Vector3.up*.653f,oak,bark,pale,iron);
            var box=cart.gameObject.AddComponent<BoxCollider>();
            box.center=new Vector3(0,1.04f,-.15f);
            box.size=new Vector3(2.18f,1.08f,2.34f);
            var horse=Place(green,"ToyHorse",new Vector3(4.07f,.012f,-71.53f),
                FieldArt.Surface("medieval_wood",new Color(.77f,.43f,.15f),.19f).name,pale,bark,
                FieldArt.Surface("medieval_wood",new Color(.63f,.16f,.08f),.22f).name,rope);
            horse.localRotation=Quaternion.Euler(0,-19,0);
        }

        internal static void Chancel(Transform yard)
        {
            var church=Place(yard,"Chancel",new Vector3(-5.55f,0,-67),
                "mossy_rock_96A1B0_22","mossy_rock_24211F_14","mossy_rock_BABDC4_31",
                "medieval_wood_0F0F12_26","knotted_pine_bark_3D2B21_13");
            church.localScale=new Vector3(-1,1,1);
            church.gameObject.AddComponent<MeshCollider>().sharedMesh=church.GetComponent<MeshFilter>().sharedMesh;
            var well=Place(yard,"Well",new Vector3(4.4f,0,-70),
                "mossy_rock_96A1B0_22","mossy_rock_57544F_24","mossy_rock_544F47_11",
                "medieval_wood_C79C75_24","brown_leather_C4A67A_42","shield_iron_52524F_37","shield_iron_52524F_37");
            var rim=well.gameObject.AddComponent<CapsuleCollider>();
            rim.radius=1;
            rim.height=2;
            rim.center=Vector3.up*.32f;
        }

        internal static void Marchers(Wolf.Combat.AshbyRidge ridge)
        {
            ridge.Yoke=Place(ridge.Monk.transform,"Yoke",Vector3.up*1.48f,"medieval_wood_C79C75_24",
                "poly_wool_herringbone_BAA375_15","brown_leather_C4A67A_42","brown_leather_8A5C38_21","poly_wool_herringbone_F7E6B5_21");
            ridge.Yoke.gameObject.SetActive(false);
            ridge.Column=SandboxKit.Group("South road",ridge.transform);
            ridge.Column.gameObject.SetActive(false);
            for(int i=0;i<18;i++)
            {
                var soldier=Object.Instantiate(ridge.Ravens.GetChild(1+i%6),ridge.Column,false);
                foreach(var collider in soldier.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(collider);
                soldier.localPosition=new Vector3((i%3-1)*1.12f+.13f*Mathf.Cos(i),0,
                    (i<9?4.6f:-7.6f)+(i<9?1:-1)*(i%9/3)*1.85f+.34f*Mathf.Sin(i*2));
                soldier.localRotation=Quaternion.identity;
                soldier.Find("Spear").localRotation=Quaternion.Euler(-8+i%5,0,0);
            }
        }

        internal static void FieldCamp(Transform yard,Wolf.Combat.AshbyRidge ridge)
        {
            Marchers(ridge);
            Outriders(ridge);
            Council(ridge);
            NightFires(ridge);
            FarBank(ridge);
            Muster(ridge);
            Spray(ridge);
            Chancel(yard);
            Green(yard);
            var cart=ridge.Cart;
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_3D2B21_13",pale="medieval_wood_DBCCA8_26",
                iron="shield_iron_52524F_37",rope="brown_leather_C4A67A_42",linen="poly_wool_herringbone_F7E6B5_21",
                red="poly_wool_herringbone_702921_19",blue="poly_wool_herringbone_1F2E52_21";
            var camp=SandboxKit.Group("Field hospital",yard);
            foreach(int side in new[]{-1,1})
            for(int i=0;i<4;i++)
            {
                var tent=Place(camp,"Pavilion",new Vector3(side*14,0,-15-6.9f*i),oak,dark,iron,
                    i%2==0?"poly_wool_herringbone_BAA375_15":side<0?blue:red,linen,rope);
                tent.localRotation=Quaternion.Euler(0,side*90,0);
            }
            for(int i=0;i<3;i++)
                Place(camp,"Pallet",new Vector3(5+1.32f*i,0,-19),pale,i==1?blue:red,linen,rope,linen);
            Place(cart,"WainBody",Vector3.zero,oak,dark,pale,iron,rope);
            ridge.Wheels=Place(cart,"WainWheels",Vector3.up*.653f,oak,dark,pale,iron);
            Bindings(cart);
            Place(cart,"Litter",Vector3.zero,"medieval_wood_C9AB7A_29",pale,dark,blue,linen);
        }

        internal static void Baths(Transform yard)
        {
            var ruins=SandboxKit.Group("Roman baths",yard);
            string[] masonry={
                FieldArt.Surface("mossy_rock",new Color(.72f,.67f,.59f),.16f).name,
                FieldArt.Surface("mossy_rock",new Color(.91f,.84f,.72f),.19f).name,
                FieldArt.Surface("mossy_rock",new Color(.78f,.38f,.24f),.13f).name,
                "mossy_rock_544F47_11","mossy_rock_758C6A_22"
            };
            var lamp=Place(ruins,"Lantern",new Vector3(0,0,46.38f),masonry[0],masonry[1],
                "shield_iron_C27A3B_38","shield_iron_52524F_37","M_Coals");
            HaldwickBuilder.Fire("Lantern glow",lamp,Vector3.up*1.105f,1.55f,3.2f);
            // Preserve the original stealth cover colliders and sight lines.
            foreach(Transform wall in yard)
            {
                var p=wall.localPosition;
                switch(wall.name)
                {
                    case "Bath wing":
                        Place(ruins,"Wing",new Vector3(p.x,0,p.z),masonry).localRotation=Quaternion.Euler(0,90,0);
                        break;
                    case "Rubble":
                        Place(ruins,"Blind",new Vector3(p.x,0,p.z),masonry).localRotation=Quaternion.Euler(0,p.x<0?180:0,0);
                        break;
                    case "Fallen portico":
                    case "Basin lip":
                        Place(ruins,wall.name=="Basin lip"?"Basin":"Portico",new Vector3(p.x,0,p.z),masonry);
                        break;
                    case "Tepidarium":
                        for(int i=0;i<4;i++)Place(ruins,"Apse",new Vector3((i-1.5f)*6.5f,0,p.z),masonry);
                        break;
                    case "Broken sill":
                        Place(ruins,"Cald",new Vector3(0,0,p.z),masonry);
                        break;
                    case "Caldarium": break;
                    default: continue;
                }
                wall.GetComponent<MeshRenderer>().enabled=false;
            }
        }

        internal static void Burgh(Transform yard,Vector3 point,int side,int index)
        {
            var row=yard.Find("Burgesses");
            if(!row)row=SandboxKit.Group("Burgesses",yard);
            // Leave a walkable lane between the doorsteps and the bathhouse wings.
            point.x=side*Mathf.Max(19.75f,Mathf.Abs(point.x));
            int style=(index+side+1)%3;
            var plaster=style switch {
                0=>new Color(.84f,.71f,.51f),1=>new Color(.76f,.59f,.44f),_=>new Color(.78f,.76f,.68f)
            };
            var house=Place(row,"Burgh",point,style==2?"medieval_wood_C7AD8A_29":"medieval_wood_C79C75_24",
                "medieval_wood_362E29_17",FieldArt.Surface("snow_02",plaster,.12f).name,
                style==1?"thatch_roof_angled_FFFFFF_21":"thatch_roof_angled_917A59_21",
                "mossy_stone_wall_B8AD9C_18","shield_iron_52524F_37");
            house.localRotation=Quaternion.Euler(0,side*90,0);
            house.localScale=new Vector3(1,style==1?.91f:style==2?1.04f:1,1);
            var walls=house.gameObject.AddComponent<BoxCollider>();
            walls.center=Vector3.up*1.85f;
            walls.size=new Vector3(4.75f,3.7f,5.8f);
            const string oak="medieval_wood_C79C75_24",dark="medieval_wood_362E29_17",iron="shield_iron_52524F_37",
                mud="brown_mud_rocks_01_8A8778_63",grey="mossy_rock_96A1B0_22",slate="mossy_rock_57544F_24";
            Place(house,"EarthFoot",new Vector3(0,0,-2.86f),mud).localScale=new Vector3(.216f,.23f,.62f);
            Place(house,"Steps",new Vector3(0,0,-4.02f),slate,grey,mud).localScale=new Vector3(index%2==0?1:-1,1,1);
            float x=index%2==0?1.49f:-1.49f;
            if(style==1)
            {
                var cloth=index<3?"poly_wool_herringbone_315943_21":index<6?"poly_wool_herringbone_702921_19":"poly_wool_herringbone_29458C_21";
                Place(house,"Loom",new Vector3(x,0,-3.42f),oak,dark,cloth,"poly_wool_herringbone_F7E6B5_21",grey);
            }
            else if(index!=4)
            {
                var water=FieldArt.Surface("shield_iron",new Color(.32f,.43f,.49f),.88f);
                Place(house,"Pail",new Vector3(x,0,-3.58f),oak,dark,iron,water.name).localRotation=Quaternion.Euler(0,x*11,0);
            }
        }

        internal static void WestCamp(Transform yard)
        {
            var camp=SandboxKit.Group("Western tents",yard);
            for(int i=0;i<12;i++)
            {
                string dye=i switch {
                    2 or 3=>"702921_19", 0 or 5 or 8=>"1F2E52_21", 6 or 10=>"315943_21", _=>"BAA375_15"
                };
                var tent=Place(camp,"Pavilion",new Vector3(-20-8*(i/6),0,-31+i%6*7.4f),
                    "medieval_wood_C79C75_24","knotted_pine_bark_3D2B21_13","shield_iron_52524F_37",
                    "poly_wool_herringbone_"+dye,"poly_wool_herringbone_F7E6B5_21","brown_leather_C4A67A_42");
                tent.localScale=new Vector3(1,i<6?1.1f:1,1.15f);
                if(i>=6)tent.localRotation=Quaternion.Euler(0,180,0);
            }
        }

        internal static void OuseMarket(Transform yard)
        {
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_78614F_25",
                iron="shield_iron_52524F_37",steel="shield_iron_C2CFDB_45",brass="shield_iron_FCB25C_41",
                blue="poly_wool_herringbone_29458C_21",red="poly_wool_herringbone_8C1712_21",
                cream="poly_wool_herringbone_F7E6B5_21",leather="brown_leather_C4A67A_42";
            var market=SandboxKit.Group("Ouse market",yard);
            for(int i=0;i<5;i++)
            {
                var dye=i switch {0=>"poly_wool_herringbone_315943_21",2=>"poly_wool_herringbone_804C1F_21",4=>"poly_wool_herringbone_702921_19",_=>blue};
                var stall=Place(market,"Awning",new Vector3(17,0,-22+i*6),oak,dark,iron,dye,cream,leather);
                stall.localRotation=Quaternion.Euler(0,-90,0);
                var board=Place(stall,"Counter",Vector3.back,dark,oak,iron,steel,red,cream,dye);
                var solid=board.gameObject.AddComponent<BoxCollider>();
                solid.center=Vector3.up*.48f;
                solid.size=new Vector3(3.42f,.96f,.87f);
                var top=new Vector3(0,.96f,0);
                const string copper="shield_iron_C27A3B_38",hide="brown_leather_8A5C38_21",black="medieval_wood_0F0F12_26";
                if(i==1 || i==3)
                    Place(board,"Jars",top+Vector3.right*1.08f,"brown_leather_C9966E_42",copper,"mossy_rock_96A1B0_22",brass,oak,red);
                if(i==3)
                {
                    Place(board,"Codices",top,hide,blue,red,"M_Vellum",leather,brass);
                    Place(board,"Quill",top-Vector3.right*.81f,brass,black,"M_Vellum","Tallow","M_Vellum","mossy_rock_BABDC4_31");
                }
                else if(i==2)
                {
                    Place(board,"Chalice",top,copper,brass,iron,steel,oak,"snow_02_FFFFFF_39");
                    Place(board,"Eels",top+Vector3.right*.92f,oak,hide,iron,"mossy_rock_96A1B0_22",black,brass);
                }
                else
                {
                    if(i==0)Place(board,"Amber",top,oak,dark,copper,brass,"M_Vellum",brass,blue);
                    if(i==4)Place(board,"Blades",top,iron,steel,oak,hide,brass,black);
                    Place(board,"BronzeBalance",top+Vector3.right*(i==1?0:1.16f),copper,brass,iron,"shield_iron_FFFFFF_51")
                        .localScale=Vector3.one*(i==1?.78f:.62f);
                    int count=i==1?3:2;
                    for(int n=0;n<count;n++)
                        Place(board,"Wineskin",top-Vector3.right*(1.35f-n*.29f),n==1?hide:leather,hide,leather,oak,brass);
                }
            }
        }

        internal static void RomanGate(Transform land)
        {
            const string pale="mossy_rock_BABDC4_31",stone="mossy_rock_96A1B0_22",
                slate="mossy_rock_57544F_24",shadow="mossy_rock_24211F_14";
            Place(land,"GateSpan",new Vector3(0,5.75f,15),pale,slate,stone,shadow,"mossy_rock_758C6A_22");
            Place(land,"Rampart",new Vector3(0,0,15),pale,stone,slate,shadow,"shield_iron_52524F_37");
        }

        internal static void Churchyard(Transform yard)
        {
            var stones=SandboxKit.Group("Churchyard",yard);
            foreach(Transform t in yard)
            {
                if(t.name is not ("Grave" or "Grave arm"))continue;
                var p=t.localPosition;
                // Leave the first pair of grave markers clear of the tent cloth and ropes.
                if(p.z<-21)p.x=Mathf.Sign(p.x)*9.55f;
                t.localPosition=p;
                t.GetComponent<MeshRenderer>().enabled=false;
                if(t.name=="Grave")
                {
                    var cross=Place(stones,"Marker",new Vector3(p.x,0,p.z),"mossy_rock_96A1B0_22",
                        "mossy_rock_544F47_11","mossy_rock_BABDC4_31","mossy_rock_758C6A_22","mossy_rock_57544F_24");
                    cross.localRotation=Quaternion.Euler(0,7*Mathf.Sin(p.x*p.z),0);
                }
            }
            foreach(int side in new[]{-1,1})
                Place(yard,"StackLashings",new Vector3(side*6,0,-20.07f),"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24","brown_leather_C4A67A_42");
        }

        internal static void Spray(Wolf.Combat.AshbyRidge ridge)
        {
            var spray=ridge.Spray=SandboxKit.Group("Ford spray",ridge.Muster).gameObject.AddComponent<ParticleSystem>();
            var main=spray.main;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.gravityModifier=1;
            main.maxParticles=640;
            main.startColor=new Color(.84f,.9f,.97f,.82f);
            main.startLifetime=new ParticleSystem.MinMaxCurve(.21f,.38f);
            main.startSize=new ParticleSystem.MinMaxCurve(.021f,.074f);
            main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
            var emission=spray.emission;
            emission.enabled=false;
            var shape=spray.shape;
            shape.enabled=false;
            var size=spray.sizeOverLifetime;
            size.enabled=true;
            size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,.12f));
            spray.GetComponent<ParticleSystemRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir+"/Drift.mat");
        }

        internal static void Muster(Wolf.Combat.AshbyRidge ridge)
        {
            const string oak="medieval_wood_C79C75_24",iron="shield_iron_52524F_37",brass="shield_iron_FCB25C_41";
            var dawn=ridge.Muster=SandboxKit.Group("Dawn at the ford",ridge.transform);
            var priest=SteadingBuilder.Person("Brother",dawn,new Vector3(-2.2f,0,6.75f),177,1.73f,PlaceholderFigures.Scop);
            Place(priest.transform,"CrossStaff",new Vector3(.3f,0,.3f),oak,"brown_leather_C9966E_42",
                brass,"shield_iron_C2CFDB_45","poly_wool_herringbone_8C1712_21","poly_wool_herringbone_1F2E52_21");
            var volley=SandboxKit.Group("Volley",dawn);
            var arrow=Place(volley,"Arrow",Vector3.zero,oak,iron,"poly_wool_herringbone_F7E6B5_21","brown_leather_8A5C38_21");
            for(int i=1;i<44;i++) Object.Instantiate(arrow,volley,false);
            volley.gameObject.SetActive(false);
            var sister=ridge.Wall.Danes.Find("Eydis/Shield");
            foreach(var renderer in sister.GetComponents<Renderer>())renderer.enabled=false;
            var serpent=Object.Instantiate(ridge.Serpent,sister,false);
            serpent.name="Serpent";
            serpent.SetLocalPositionAndRotation(Vector3.zero,Quaternion.Euler(90,0,0));
            foreach(Transform board in sister)
                if(board!=serpent)board.gameObject.SetActive(false);
            dawn.gameObject.SetActive(false);
        }

        internal static void FarBank(Wolf.Combat.AshbyRidge ridge)
        {
            var tents=SandboxKit.Group("West Saxon camp",ridge.transform);
            foreach(int side in new[]{-1,1})
            for(int i=0;i<4;i++)
            {
                var tent=Place(tents,"Pavilion",new Vector3(side*(4.81f+7*(i%2)),0,20.4f+7*(i/2)+.4f*side),
                    "medieval_wood_C79C75_24","knotted_pine_bark_3D2B21_13","shield_iron_52524F_37",
                    i%2==0?"poly_wool_herringbone_8C1712_21":"poly_wool_herringbone_BAA375_15",
                    "poly_wool_herringbone_F7E6B5_21","brown_leather_C4A67A_42");
                tent.localRotation=Quaternion.Euler(0,180+side*(9+i*3),0);
                var hearth=Object.Instantiate(ridge.Scout.transform.Find("Hrolf's fire"),ridge.NightCamp,false);
                hearth.name="Saxon watch fire";
                hearth.localPosition=new Vector3(side*(7.94f+7.65f*(i%2)),0,16.4f+7.2f*(i/2)+.54f*side);
                hearth.GetComponentInChildren<Light>(true).range=5.5f;
            }
            var bank=SandboxKit.Group("Ford watch",ridge.NightCamp);
            bank.localPosition=new Vector3(3.48f,0,7.28f);
            var guard=Object.Instantiate(ridge.Wall.Fyrd.GetChild(6),bank,false);
            guard.name="Saxon sentry";
            guard.SetLocalPositionAndRotation(Vector3.zero,Quaternion.Euler(0,181,0));
            foreach(var body in guard.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(body);
            var lamp=SandboxKit.Group("Signal torch",bank);
            lamp.localPosition=new Vector3(-1.24f,0,-.21f);
            Beacon(lamp);
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*1.72f,.22f,.22f,.64f,lamp));
            HaldwickBuilder.Fire("Torchlight",lamp,new Vector3(0,1.76f,-.12f),3.6f,4);
        }

        internal static void NightFires(Wolf.Combat.AshbyRidge ridge)
        {
            const string oak="medieval_wood_C79C75_24",bark="knotted_pine_bark_78614F_25",iron="shield_iron_52524F_37",
                brass="shield_iron_FCB25C_41",hide="brown_leather_8A5C38_21";
            var camp=ridge.NightCamp=SandboxKit.Group("Eve of the ford",ridge.transform);
            ridge.Serpent=Place(camp,"Serpent",ridge.Eydis.position+new Vector3(0,.426f,-.46f),oak,
                FieldArt.Surface("medieval_wood",new Color(.125f,.36f,.35f),.25f).name,hide,iron,brass);
            ridge.Serpent.rotation=Quaternion.Euler(9,180,0);
            Place(camp,"SeaChest",ridge.Sigtrygg.position,bark,oak,iron,"shield_iron_C2CFDB_45",hide,brass,"mossy_rock_24211F_14");
            ridge.GreyShield=PropModels.Shield("Rivet shield",camp,ridge.Sigtrygg.position+new Vector3(0,.744f,-.45f),
                Quaternion.Euler(-90,180,0),PropModels.Blood,PropModels.Bone).transform;
            ridge.Psalter=Place(camp,"Psalter",ridge.Monk.transform.position+new Vector3(-.19f,.018f,-.83f),
                hide,"M_Vellum",brass,"poly_wool_herringbone_BAA375_15","poly_wool_herringbone_8C1712_21","medieval_wood_0F0F12_26");
            camp.gameObject.SetActive(false);
        }

        internal static void Council(Wolf.Combat.AshbyRidge ridge)
        {
            var ring=ridge.Council=SandboxKit.Group("War council",ridge.transform);
            ring.position=new Vector3(0,0,-23.15f);
            Place(ring,"AshMap",Vector3.up*.028f,"mossy_rock_24211F_14","mossy_rock_BABDC4_31",
                "medieval_wood_0F0F12_26","mossy_rock_96A1B0_22","poly_wool_herringbone_8C1712_21","poly_wool_herringbone_F7E6B5_21");
            var chair=Place(ring,"Chair",Vector3.forward*1.59f,"medieval_wood_C79C75_24","shield_iron_52524F_37",
                "shield_iron_FCB25C_41","brown_leather_8A5C38_21","poly_wool_herringbone_8C1712_21");
            SteadingBuilder.Person("Arnbjorn",ring,chair.localPosition,180,1.76f,PropModels.Blood);
            void Copy(Transform source,float x,float z,float yaw)
            {
                var figure=Object.Instantiate(source,ring,false);
                figure.name=source.name;
                figure.SetLocalPositionAndRotation(new Vector3(x,0,z),Quaternion.Euler(0,yaw,0));
            }
            Copy(ridge.Scout.transform.Find("Hrolf's fire"),-1.76f,-.61f,0);
            Copy(ridge.Scout.transform.Find("Hrolf"),1.41f,.39f,-116);
            Copy(ridge.Villagers.transform.Find("Grim"),1.85f,-1.32f,-102);
            Copy(ridge.Sigtrygg,-1.61f,1.22f,138);
            for(int i=0;i<6;i++)
                Copy(ridge.Column.GetChild(i),i-2.5f,3.35f-.17f*(i-2.5f)*(i-2.5f),180+12*(i-2.5f));
            foreach(var collider in ring.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(collider);
            ring.gameObject.SetActive(false);
        }

        internal static void Outriders(Wolf.Combat.AshbyRidge ridge)
        {
            var scouts=ridge.Scout.transform;
            var fire=SandboxKit.Group("Hrolf's fire",scouts);
            fire.position=new Vector3(4.38f,0,-47.39f);
            Coals(fire);
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*.21f,.62f,.49f,.79f,fire));
            LevelDetail.WatchSmoke(fire);
            HaldwickBuilder.Fire("Firelight",fire,Vector3.up*.81f,6,5);
            for(int i=0;i<4;i++)
            {
                var guard=Object.Instantiate(ridge.Column.GetChild(i),scouts,false);
                guard.localPosition=new Vector3(1.53f+i*1.2f,0,-44.86f+.62f*Mathf.Sin(i));
                guard.LookAt(fire);
            }
        }

        static void Coals(Transform camp)
        {
            Place(camp,"WatchFire",Vector3.up*.019f,"mossy_rock_96A1B0_22","mossy_rock_544F47_11","mossy_rock_57544F_24",
                "medieval_wood_0F0F12_26","M_Coals","medieval_wood_C79C75_24","knotted_pine_bark_3D2B21_13");
        }

        internal static void Watch(Transform camp)
        {
            const string oak="medieval_wood_C79C75_24",dark="knotted_pine_bark_3D2B21_13";
            Coals(camp);
            foreach(int side in new[]{-1,1})
                Place(camp,"Pavilion",new Vector3(side*6-1,0,0),oak,dark,"shield_iron_52524F_37",
                    side<0?"poly_wool_herringbone_8C1712_21":"poly_wool_herringbone_1F2E52_21",
                    "poly_wool_herringbone_F7E6B5_21","brown_leather_C4A67A_42");
            LevelDetail.FireMotion(camp.Find("Flame").GetComponent<ParticleSystem>());
            LevelDetail.WatchSmoke(camp);
        }

        internal static void Archive(Wolf.Cinematics.Monastery story)
        {
            const string brass="shield_iron_FCB25C_41",ink="medieval_wood_0F0F12_26",ivory="M_Vellum",
                blue="poly_wool_herringbone_29458C_21",red="poly_wool_herringbone_8C1712_21";
            var desk=Place(story.transform,"Lector",new Vector3(8,0,25.2f),"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45",ink,brass);
            Place(desk,"Codices",new Vector3(.74f,.87f,.04f),"brown_leather_8A5C38_21",blue,red,ivory,"brown_leather_C4A67A_42",brass);
            Place(desk,"Quill",new Vector3(-.7f,.87f,-.2f),brass,ink,ivory,"Tallow",ivory,"mossy_rock_BABDC4_31");
            var parchment=FieldArt.Surface("Deed",Color.white,.22f,false,false);
            story.Charter=Place(desk,"Deed",new Vector3(0,.87f,-.05f),parchment.name,blue,red).gameObject;
            story.Charter.name="HaldwickCharter";
            HaldwickBuilder.Fire("Scribe candle",desk,new Vector3(-.7f,1.34f,-.2f),.82f,2.4f);
        }

        internal static void WestFront(Transform land)
        {
            var church=SandboxKit.Group("Abbey west front",land);
            const string stone="mossy_rock_BABDC4_31",grey="mossy_rock_96A1B0_22",flint="mossy_rock_57544F_24",
                black="medieval_wood_0F0F12_26",oak="medieval_wood_C79C75_24",tar="medieval_wood_362E29_17",
                brass="shield_iron_FCB25C_41",pale="medieval_wood_DBCCA8_26";
            Place(church,"Westwork",new Vector3(0,0,25.5f),stone,grey,flint,"mossy_stone_wall_CFC2AD_25","knotted_pine_bark_78614F_25",tar,brass);
            Place(church,"WestCross",new Vector3(0,6.82f,25.28f),oak,black,brass,pale);
            Place(church,"Spire",new Vector3(-4,10,29),tar,oak,"knotted_pine_bark_78614F_25",tar,"knotted_pine_bark_3D2B21_13");
            for(int i=-1;i<=1;i++)
            {
                Place(church,"Belfry",new Vector3(-4+i*1.03f,8.55f,25.5f),stone,flint,black,oak);
                Place(church,"Belfry",new Vector3(-6,8.55f,29+i*1.56f),stone,flint,black,oak).localRotation=Quaternion.Euler(0,90,0);
            }
        }

        const string Iron="shield_iron_52524F_37", Brass="shield_iron_FCB25C_41";

        static string Painted(string name)
        {
            foreach(string end in new[]{"","_Normal","_Finish"})
                if(AssetImporter.GetAtPath(FieldArt.Folder+name+end+".png") is TextureImporter t && t.maxTextureSize<4096)
                {
                    t.maxTextureSize=4096;
                    t.SaveAndReimport();
                }
            return FieldArt.Surface(name,Color.white,1f,false,false).name;
        }

        /// <summary>The Sea-Wolf's parts and what each is made of, slot by slot; null for anything that isn't hers.</summary>
        static string[] ShipPart(string part)
        {
            switch(part)
            {
                case "WolfStem": return new[]{Painted("ShipPost"),"mossy_rock_24211F_14",Brass,Painted("ShipProw")};
                case "Clinker": { var t=Painted("ShipTimber"); return new[]{Painted("ShipHull"),t,t,t,Iron,Painted("ShipPost")}; }
                case "HullDeck": { var t=Painted("ShipTimber"); return new[]{t,t,t,t,Iron,Painted("ShipRope")}; }
                case "Spar": { var t=Painted("ShipTimber"); return new[]{t,t,Iron,Painted("ShipRope"),Brass}; }
                case "Sweep": return new[]{Painted("ShipTimber"),"brown_leather_8A5C38_21",Iron};
                case "Passage": { var t=Painted("ShipSail"); return new[]{t,t,"brown_leather_8A5C38_21",Painted("ShipRope")}; }
                case "KeelAndRigging": return new[]{Painted("ShipRope"),Painted("ShipTimber")};
                default: return null;
            }
        }

        /// <summary>Today's materials for a ship part already standing in a scene. A fleet's own sail keeps its colour.</summary>
        internal static Material[] ShipMaterials(string part,Material[] now)
        {
            var fit=ShipPart(part);
            if(fit==null)return null;
            if(part=="Passage" && now.Length>0 && now[0] && (now[0].name.Contains("1F305C") || now[0].name.Contains("Blue")))
                fit[0]=fit[1]=Painted("ShipSailBlue");
            return System.Array.ConvertAll(fit,m=>AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+m+".mat") ?? throw new FileNotFoundException(m));
        }

        internal static void HullSides(Transform ship)
        {
            Place(ship,"WolfStem",new Vector3(0,1.42f,5.966f),ShipPart("WolfStem"));
            Place(ship,"Clinker",Vector3.zero,ShipPart("Clinker"));
        }

        internal static void ShipFittings(Transform ship,bool underSail)
        {
            HullSides(ship);
            Place(ship,"HullDeck",Vector3.zero,ShipPart("HullDeck"));
            Place(ship,"SeaChest",Vector3.zero,"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24",Iron,"shield_iron_C2CFDB_45","brown_leather_8A5C38_21",Brass,"mossy_rock_24211F_14");
            Place(ship,"Spar",new Vector3(0,0,-2.8f),ShipPart("Spar"));
            Sail(ship,underSail);
        }

        internal static void ShipShields(Transform ship)
        {
            string red=Painted("ShipShield"),blue=Painted("ShipShieldBlue");
            foreach(int side in new[]{-1,1})
                for(int i=-4;i<=4;i++)
                {
                    bool end=Mathf.Abs(i)==4; // the hull draws in here
                    Place(ship,"SeaShield",new Vector3(side*(end?1.62f:1.69f),.47f,i*1.12f),i%2==0?red:blue)
                        .localRotation=Quaternion.Euler(0,90*side-(end?9*side*Mathf.Sign(i):0),0);
                }
        }

        internal static void Sweeps(Transform ship,Transform[] crew,out Transform[] oars,out Wolf.Player.UlfrPose[] rowers)
        {
            oars=new Transform[crew.Length];
            rowers=new Wolf.Player.UlfrPose[crew.Length];
            for(int i=0;i<crew.Length;i++)
            {
                int side=i%2==0?-1:1;
                float z=i<2?-3.92f:i<4?3.92f:2.07f;
                crew[i].localRotation=Quaternion.Euler(0,180,0);
                crew[i].localPosition=new Vector3(side*.74f,0,z+(i<2?.36f:.47f));
                rowers[i]=crew[i].GetComponentInChildren<Wolf.Player.UlfrPose>(true);
                if(!rowers[i])throw new InvalidDataException(crew[i].name);
                var oar=oars[i]=Place(ship,"Sweep",new Vector3(side*1.59f,.66f,z),
                    ShipPart("Sweep"));
                oar.localScale=new Vector3(side,1,1);
            }
        }

        internal static void Sail(Transform ship,bool raised)
        {
            if(raised){ Place(ship,"Passage",Vector3.zero,ShipPart("Passage")); return; }
            Place(ship,"Furled",new Vector3(0,5.53f,-2.8f),
                "poly_wool_herringbone_8C1712_21","poly_wool_herringbone_F7E6B5_21","brown_leather_8A5C38_21","brown_leather_C9966E_42");
        }

        internal static void PenWalls(Wolf.World.SpringStory story)
        {
            var pen=story.Gate.parent;
            string[] timber={"medieval_wood_C79C75_24","knotted_pine_bark_78614F_25","medieval_wood_DBCCA8_26",
                "brown_leather_C9966E_42","knotted_pine_bark_3D2B21_13"};
            foreach(Transform t in pen)
                if(t.name is "Side rail" or "Front rail" or "Back rail") t.GetComponent<MeshRenderer>().enabled=false;
            Place(pen,"PenStakes",Vector3.zero,timber);
            const string grain=FieldArt.Folder+"OakRings";
            if(!AssetDatabase.LoadAssetAtPath<Material>(grain+".mat"))
            {
                var rings=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                rings.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(grain+".png");
                rings.SetFloat("_Smoothness",.23f);
                AssetDatabase.CreateAsset(rings,grain+".mat");
            }
            timber[2]="OakRings";
            foreach(var spot in story.Watch.HideSpots)
            {
                var stack=spot.transform.parent;
                foreach(Transform log in stack)
                    if(log.name=="Log")log.GetComponent<MeshRenderer>().enabled=false;
                Place(stack,"CoverOak",Vector3.zero,timber);
            }
        }

        internal static void Pen(Wolf.World.SpringStory story)
        {
            foreach(var panel in story.Gate.GetComponentsInChildren<MeshRenderer>())
                panel.enabled=false;
            Place(story.Gate,"PenGate",Vector3.zero,"medieval_wood_C79C75_24","knotted_pine_bark_3D2B21_13",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45");
            story.LiftBar=Place(story.Gate,"LiftBar",new Vector3(1.51f,1.08f,-.132f),
                "shield_iron_52524F_37","shield_iron_FCB25C_41","brown_leather_8A5C38_21");
            Place(story.Gate.parent,"PenAwning",new Vector3(0,2.57f,2),"poly_wool_herringbone_876338_18",
                "poly_wool_herringbone_7D664E_21","poly_wool_herringbone_574235_19","poly_wool_herringbone_804C1F_21",
                "brown_leather_C9966E_42");
            var keeper=new Carving();
            var iron=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_52524F_37.mat");
            keeper.Box(iron,new Vector3(1.12f,1.02f,-4.139f),.115f,.043f,.166f);
            keeper.Box(iron,new Vector3(1.12f,1.079f,-4.204f),.115f,.11f,.036f);
            keeper.Save("Latch keeper",story.Gate.parent);
        }

        static Transform Quay(Transform quay,Vector3 at)
        {
            var deck=Place(quay,"QuayDeck",at,"medieval_wood_C79C75_24","medieval_wood_C7AD8A_29",
                "medieval_wood_C9AB7A_29","knotted_pine_bark_3D2B21_13","shield_iron_52524F_37");
            var floor=deck.gameObject.AddComponent<BoxCollider>();
            floor.center=Vector3.zero;
            floor.size=new Vector3(6,.13f,2.54f);
            Place(quay,"Mooring",at+new Vector3(1.125f,.064f,-.84f),"brown_leather_C9966E_42");
            return deck;
        }

        internal static void OuseBerths(Transform yard)
        {
            var docks=SandboxKit.Group("Ouse berths",yard);
            var stones=Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
            for(int i=0;i<3;i++)
            {
                float z=-19+15*i;
                Quay(docks,new Vector3(31.385f,0,z)).localScale=new Vector3(.53f,1,.93f);
                foreach(var stone in stones)
                {
                    var p=stone.position;
                    if(p.x<30 || p.x>33 || Mathf.Abs(p.z-z)>1.7f || stone.name is not ("Stone0" or "Stone1" or "Stone2"))continue;
                    p.z+=p.z<z?-1.74f:1.74f;
                    stone.position=p;
                }
            }
        }

        internal static void Landing(Transform ring)
        {
            var quay=ring.parent;
            Quay(quay,new Vector3(49.105f,0,-34));
            Place(ring,"SilverKnot",Vector3.up*.881f,"shield_iron_FFFFFF_51","shield_iron_FCB25C_41","mossy_rock_24211F_14")
                .localRotation=Quaternion.Euler(0,94,0);

            var shore=new Carving();
            var stone=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"mossy_rock_57544F_24.mat");
            var grass=AssetDatabase.LoadAssetAtPath<Material>(Surfaces.Dir+"/SpringSedge.mat");
            var random=new System.Random(883);
            float Pick(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            foreach(int sign in new[]{-1,1})
            for(int i=0;i<76;i++)
            {
                float z=-34+sign*Pick(1.53f,6.6f);
                float x=50.4f+.18f*Mathf.Sin(z*2)+Pick(-.37f,.29f);
                float r=Pick(.047f,.24f);
                shore.Oval(stone,new Vector3(x,-.046f,z),r,r*Pick(.53f,1.03f),r*1.32f,7);
                if(i%3!=0)continue;
                for(int j=0;j<7;j++)
                {
                    var p=new Vector3(x-Pick(.36f,1.19f),-.012f,z+Pick(-.16f,.16f));
                    var w=Quaternion.Euler(0,Pick(0,180),0)*Vector3.right*Pick(.09f,.16f);
                    shore.GrassFan(grass,p,w,new Vector3(.052f,Pick(.16f,.62f),.07f));
                }
            }
            shore.Save("Shingle",quay);
        }

        internal static void SouthGate(Transform land,bool winter)
        {
            const string oak="medieval_wood_C79C75_24", bark="knotted_pine_bark_78614F_25";
            foreach(var panel in land.GetComponentsInChildren<MeshRenderer>())
            {
                if(panel.name!="Palisade" && panel.name!="Gate")continue;
                panel.enabled=false;
                var p=panel.transform.localPosition;
                p.y=0;
                if(panel.name=="Gate")
                {
                    Place(land,"GatePillar",p,oak,bark,"shield_iron_52524F_37","shield_iron_FCB25C_41","mossy_rock_24211F_14");
                    continue;
                }
                var fence=Place(land,"Stakes",p,oak,bark,"medieval_wood_DBCCA8_26","brown_leather_C9966E_42","knotted_pine_bark_3D2B21_13");
                var drift=Place(land,winter?"WindDrift":"EarthFoot",p,winter?"snow_02_FFFFFF_39":"brown_mud_rocks_01_8A8778_63");
                if(p.x<0) fence.localRotation=drift.localRotation=Quaternion.Euler(0,180,0);
            }
        }

        internal static void HallEntrance(Transform hall)
        {
            const string wood="medieval_wood_C79C75_24", bark="knotted_pine_bark_78614F_25",
                iron="shield_iron_52524F_37", brass="shield_iron_FCB25C_41";
            Place(hall,"RavenCrest",new Vector3(0,5.22f,-.27f),wood,bark,iron,brass,
                "mossy_rock_24211F_14","poly_wool_herringbone_8C1712_21");
            foreach(int side in new[]{-1,1})
            {
                // Folded against the inner wall, inside the doorway's existing navigation margin.
                var leaf=Place(hall,"HallLeaf",new Vector3(side*3.66f,2,.237f),wood,bark,iron,"shield_iron_C2CFDB_45",brass);
                if(side<0) leaf.localRotation=Quaternion.Euler(0,180,0);
                leaf.gameObject.AddComponent<BoxCollider>();
                var lamp=Place(hall,"HangingBowl",new Vector3(side*3.31f,2.36f,-.697f),wood,iron,brass,"M_Coals");
                var fire=LevelDetail.Flame(Vector3.zero,.22f,.22f,.42f,lamp);
                LevelDetail.FireMotion(fire);
                var main=fire.main;
                main.startSizeX=new ParticleSystem.MinMaxCurve(.14f,.29f);
                main.startSizeY=new ParticleSystem.MinMaxCurve(.24f,.52f);
                main.startSpeed=new ParticleSystem.MinMaxCurve(.13f,.45f);
                HaldwickBuilder.Fire("Porch fire",lamp,new Vector3(0,.24f,-.11f),4.4f,5);
            }
        }

        internal static void HallTimbers()
        {
            var hall=GameObject.Find("Longhouse").transform;
            RavenHangings(hall);
            HallEntrance(hall);
            var oak=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C79C75_24.mat");
            var iron=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_52524F_37.mat");
            var trim=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_FCB25C_41.mat");
            var fittings=new Carving();
            for(int i=0;i<7;i++)
            {
                var at=new Vector3(0,5.18f,3+6*i);
                Place(hall,"HallTruss",at,"medieval_wood_C7AD8A_29","knotted_pine_bark_78614F_25","shield_iron_52524F_37","shield_iron_FCB25C_41","mossy_rock_24211F_14");
                foreach(int side in new[]{-1,1})
                {
                    var rod=at+new Vector3(side*5.72f,-.12f,2);
                    fittings.Tube(oak,rod-Vector3.forward,rod+Vector3.forward,.044f,.044f,10);
                    foreach(int end in new[]{-1,1})
                    {
                        var cap=rod+Vector3.forward*end*.99f;
                        fittings.Oval(trim,cap,.066f,.066f,.079f,8);
                        var hook=rod+Vector3.forward*end*.74f;
                        fittings.Beam(iron,hook,hook+Vector3.right*side*.25f,.072f);
                        fittings.Beam(iron,hook,hook+new Vector3(.026f*side,-.19f,0),.066f,.085f);
                    }
                    var lamp=new Vector3(side*5,2.295f,at.z);
                    var fire=LevelDetail.Flame(lamp,.15f,.15f,.38f,hall);
                    LevelDetail.FireMotion(fire);
                    var main=fire.main;
                    main.startSizeX=new ParticleSystem.MinMaxCurve(.105f,.21f);
                    main.startSizeY=new ParticleSystem.MinMaxCurve(.22f,.43f);
                    main.startSpeed=new ParticleSystem.MinMaxCurve(.21f,.48f);
                    fittings.Tube(iron,lamp-Vector3.up*.027f,lamp+Vector3.up*.023f,.192f,.19f,12);
                    fittings.Tube(trim,lamp,lamp+Vector3.up*.01f,.194f,.194f,12);
                }
            }
            fittings.Save("Sconces and hangers",hall);
        }

        internal static void Treasury(Transform scales)
        {
            Place(scales.parent,"SpringChest",new Vector3(-3.9f,.02f,10),"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45","brown_leather_8A5C38_21","shield_iron_FCB25C_41","mossy_rock_24211F_14");
            Place(scales,"BronzeBalance",Vector3.up*.87f,FieldArt.Surface("shield_iron",new Color(.76f,.48f,.23f),.38f).name,
                "shield_iron_FCB25C_41","shield_iron_52524F_37","shield_iron_FFFFFF_51");
            var oak=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C79C75_24.mat");
            var dark=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C7AD8A_29.mat");
            var pegs=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"shield_iron_52524F_37.mat");
            var desk=new Carving();
            for(int i=-2;i<=2;i++)
                desk.Box(i%2==0?oak:dark,new Vector3(0,.818f,.176f*i),1.59f,.104f,.173f);
            desk.Beam(oak,new Vector3(-.69f,.29f,0),new Vector3(.69f,.29f,0),.078f,.123f);
            foreach(int s in new[]{-1,1})
            {
                var p=new Vector3(.57f*s,0,0);
                desk.Box(dark,p+Vector3.up*.7f,.145f,.131f,.799f);
                foreach(int end in new[]{-1,1})
                {
                    desk.Beam(oak,p+new Vector3(end*.048f,0,end*.32f),p+new Vector3(end*.048f,.69f,-end*.26f),.091f,.102f);
                    desk.Tube(pegs,p+new Vector3(.09f*end,.38f,0),p+new Vector3(.11f*end,.38f,0),.028f,.023f,8);
                    desk.Oval(pegs,p+new Vector3(0,.87f,end*.35f),.019f,.007f,.019f,8);
                }
            }
            desk.Save("Weighing trestle",scales);
        }

        internal static GameObject OathHammer(Transform hall)
        {
            return Place(hall,"OathHammer",new Vector3(0,.797f,40.19f),"medieval_wood_C79C75_24",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45","brown_leather_8A5C38_21","shield_iron_FCB25C_41").gameObject;
        }

        internal static void HighLights(Transform hall)
        {
            foreach(float x in new[]{-1.76f,1.5f})
                HaldwickBuilder.Fire("High taper",hall,new Vector3(x,1.29f,40.28f),1.65f,4.4f);
        }

        internal static void HallSupper(Transform hall)
        {
            HighLights(hall);
            const string oak="medieval_wood_C79C75_24", dark="knotted_pine_bark_78614F_25", iron="shield_iron_52524F_37",
                gold="shield_iron_FCB25C_41", red="poly_wool_herringbone_8C1712_21", black="mossy_rock_24211F_14";
            hall.Find("Seat back").GetComponent<MeshRenderer>().enabled=false;
            Place(hall,"JarlScreen",new Vector3(0,.055f,42.7f),oak,dark,iron,gold,black,red);
            Place(hall,"JarlTable",new Vector3(0,0,40),oak,dark,iron,red,gold);
            var seat=hall.Find("High seat");
            seat.GetComponent<MeshRenderer>().enabled=false;
            var stool=new Carving();
            var wood=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+oak+".mat");
            var wool=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+red+".mat");
            var trim=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+gold+".mat");
            var centre=seat.localPosition;
            stool.Box(wood,centre,.81f,.11f,.68f);
            stool.Box(wool,centre+Vector3.up*.076f,.733f,.071f,.637f);
            foreach(int s in new[]{-1,1})
            {
                var leg=centre+Vector3.right*.336f*s;
                foreach(int end in new[]{-1,1})
                {
                    var p=leg+Vector3.forward*.259f*end;
                    stool.Tube(wood,p-Vector3.up*.4f,p+Vector3.up*(end==1?.04f:.42f),.062f,.051f,8);
                    stool.Tube(trim,p-Vector3.up*.27f,p-Vector3.up*.25f,.067f,.067f,8);
                }
                stool.Beam(wood,leg+new Vector3(0,-.19f,-.26f),leg+new Vector3(0,-.19f,.26f),.068f);
            }
            stool.Box(wood,centre+new Vector3(0,.326f,-.263f),.731f,.136f,.063f);
            stool.Save("Toast seat",hall);
            foreach(var table in hall.GetComponentsInChildren<MeshRenderer>())
            {
                if(table.name!="Board" && table.name!="High table")continue;
                table.enabled=false;
                var p=table.transform.localPosition;
                if(table.name=="Board")
                {
                    Place(hall,"HallBoard",new Vector3(p.x,0,p.z),dark,oak,iron,"shield_iron_C2CFDB_45").localRotation=Quaternion.Euler(0,90,0);
                }
                string meal=table.name=="High table"?"YuleHigh":p.x<0 && p.z==21?"YulePurse":
                    (p.z%2==0)==(p.x>0)?"YuleBowl":"YuleLoaf";
                LevelDetail.SetSupper(table.transform,meal);
            }
        }

        static void Beacon(Transform parent)
        {
            Place(parent,"RoadBeacon",Vector3.zero,"medieval_wood_C79C75_24","knotted_pine_bark_78614F_25",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45","mossy_rock_24211F_14");
        }

        internal static void Torch(Transform land,float z)
        {
            var lamp=SandboxKit.Group("Grove torch",land);
            lamp.localPosition=new Vector3(-20,0,z);
            lamp.localRotation=Quaternion.Euler(0,z*37,0);
            Beacon(lamp);
            lamp.Find("RoadBeacon").localScale=new Vector3(.68f,1,.68f);
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.up*1.72f,.21f,.21f,.61f,lamp));
        }

        internal static void Roads(Wolf.World.WinterRoads roads)
        {
            Beacon(roads.Lantern);
            var flame=SandboxKit.Group("Flame",roads.Lantern);
            flame.localPosition=Vector3.up*1.72f;
            LevelDetail.FireMotion(LevelDetail.Flame(Vector3.zero,.4f,.4f,.86f,flame));
            HaldwickBuilder.Fire("Road light",flame,Vector3.up*.68f,14,17);
            flame.gameObject.SetActive(false);
            Place(roads.LostHammer,"LostHammer",Vector3.zero,"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24",
                "shield_iron_52524F_37","shield_iron_C2CFDB_45","brown_leather_8A5C38_21","shield_iron_FCB25C_41","mossy_rock_24211F_14");
            Place(roads.Pouch,"WinterPurse",new Vector3(-.34f,.84f,.48f),"brown_leather_C9966E_42",
                "brown_leather_8A5C38_21","poly_wool_herringbone_F7E6B5_21","shield_iron_FCB25C_41");
            roads.Pouch.Find("WinterPurse").localRotation=Quaternion.Euler(0,123,0);
        }

        internal static void KnifeGame(Transform knife,Transform knot,Transform aim)
        {
            const string path=Surfaces.Dir+"/KnifeAim.mat";
            var cursor=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!cursor)
            {
                cursor=new Material(Shader.Find("Wolf/Knife Aim"));
                AssetDatabase.CreateAsset(cursor,path);
            }
            aim.GetComponent<MeshRenderer>().sharedMaterial=cursor;
            aim.localScale=Vector3.one*.136f;
            var hall=knot.parent;
            var board=hall.Find("Target");
            board.GetComponent<MeshRenderer>().enabled=false;
            knot.GetComponent<MeshRenderer>().enabled=false;
            var iron=FieldArt.Surface("shield_iron",new Color(.32f,.32f,.31f),.37f).name;
            Place(hall,"KnifeBoard",board.localPosition-Vector3.up*1.25f,"medieval_wood_DBCCA8_26","medieval_wood_C7AD8A_29",
                iron,"medieval_wood_C79C75_24","knotted_pine_bark_3D2B21_13","medieval_wood_8C1712_26","poly_wool_herringbone_F7E6B5_21");
            knife.GetComponent<MeshRenderer>().enabled=false;
            knife.localScale=Vector3.one;
            Place(knife,"Seax",Vector3.zero,iron,"shield_iron_FFFFFF_51","medieval_wood_C79C75_24","brown_leather_8A5C38_21","shield_iron_FCB25C_41");
        }

        internal static void Smithy(bool winter)
        {
            LevelDetail.SmithGround();
            var forge=GameObject.Find("Forge");
            var yard=forge.transform.parent;
            forge.GetComponent<MeshRenderer>().enabled=false;
            yard.Find("Awning").GetComponent<MeshRenderer>().enabled=false;
            var iron=FieldArt.Surface("shield_iron",new Color(.32f,.32f,.31f),.37f).name;
            var coal=FieldArt.Surface("mossy_rock",new Color(.14f,.13f,.12f),.14f).name;
            Place(yard,"BloomForge",new Vector3(-21,0,8),"mossy_rock_96A1B0_22","mossy_rock_544F47_11",iron,coal,
                "M_Coals","brown_mud_rocks_01_AB9C87_32");
            Place(yard,"SmithStump",new Vector3(-20.1f,0,5),"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24",
                iron,"shield_iron_C2CFDB_45","brown_leather_8A5C38_21","shield_iron_FCB25C_41",coal);
            Place(yard,"SmithRoof",new Vector3(-21,0,6),"medieval_wood_C7AD8A_29","medieval_wood_C79C75_24",
                "mossy_rock_57544F_24",winter?"snow_02_FFFFFF_39":"brown_mud_rocks_01_8A8778_63",iron);
        }

        static void Yard(Transform trough)
        {
            var yard=trough.parent;
            // Keep the original collision and the animated water surface.
            trough.GetComponent<MeshRenderer>().enabled=false;
            var water=yard.Find("Water");
            water.localPosition=trough.localPosition+Vector3.up*.293f;
            water.localScale=new Vector3(3.79f,.025f,.759f);
            Place(yard,"OakTrough",trough.localPosition-Vector3.up*.38f,"medieval_wood_C7AD8A_29","medieval_wood_DBCCA8_26",
                "shield_iron_C2CFDB_45","brown_leather_C4A67A_42");
            foreach(int side in new[]{-1,1})
                Place(yard,"StackLashings",new Vector3(side*9,0,9),"knotted_pine_bark_78614F_25","medieval_wood_C79C75_24","brown_leather_C4A67A_42");
        }

        public static int Apply()
        {
            int added = 0;
            Material Surface(string name) => AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder + name + ".mat")
                ?? throw new FileNotFoundException(name);
            // Slot order follows the usemtl groups in each Blender export.
            var finish = new[] { Surface("medieval_wood_DBCCA8_26"), Surface("medieval_wood_C7AD8A_29"),
                Surface("mossy_rock_96A1B0_22"), Surface("thatch_roof_angled_917A59_21"), Surface("shield_iron_C2CFDB_45") };
            foreach (var wall in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
            {
                if(wall.name=="HorseTrough" && !wall.parent.Find("OakTrough"))
                {
                    Yard(wall);
                    added++;
                }
                var size = wall.localScale;
                string model = wall.name switch
                {
                    "Walls" when wall.parent && size.x >= 6 => wall.parent.name,
                    "Longhouse" when wall.Find("Gable") => "Yule",
                    "Byre" when size.x == 8 => "Barn",
                    "Byre" or "Croft" or "Storehouse" or "Longhall" or "Longhouse" when size.x >= 6 => wall.name,
                    _ => null
                };
                if (model == null || wall.Find(Label)) continue;
                var path = "Assets/_Wolf/Art/Houses/" + model + ".obj";
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (!asset) throw new FileNotFoundException(path);
                var mesh = asset.GetComponentInChildren<MeshFilter>().sharedMesh;
                if (mesh.subMeshCount != finish.Length || mesh.bounds.size.y < 3)
                    throw new InvalidDataException(path + " groups=" + mesh.subMeshCount + " bounds=" + mesh.bounds);
                var shell = new GameObject(Label);
                shell.transform.SetParent(wall, false);
                if (model != "Yule")
                {
                    shell.transform.localScale = new Vector3(1 / size.x, 1 / size.y, 1 / size.z);
                    shell.transform.localPosition = Vector3.down * .5f;
                }
                shell.AddComponent<MeshFilter>().sharedMesh = mesh;
                shell.AddComponent<MeshRenderer>().sharedMaterials = finish;
                added++;
            }
            return added;
        }

        [MenuItem("Wolf/Levels/Fit house exteriors")]
        public static void Install()
        {
            int count = 0;
            foreach (var path in Directory.GetFiles("Assets/_Wolf/Scenes/Levels/act1", "*.unity"))
            {
                var scene = EditorSceneManager.OpenScene(path.Replace('\\', '/'));
                var added = Apply();
                if (added == 0) continue;
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException(path);
                count += added;
                Debug.Log("[Houses] " + scene.name + " fitted " + added);
            }
            Debug.Log("[Houses] Installed " + count);
        }
    }
}
