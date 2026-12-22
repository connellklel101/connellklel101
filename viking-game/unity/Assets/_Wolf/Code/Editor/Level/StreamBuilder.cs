using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.Combat;
using Wolf.Player;
using Wolf.Session;
using Wolf.Shell;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;
using static Wolf.EditorTools.SandboxKit;

namespace Wolf.EditorTools
{
    public static class StreamBuilder
    {
        [MenuItem("Wolf/Levels/Build the Mercian stream (875)")]
        public static void BuildBatch()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new SandboxKit();
            var panel = StorySandboxBuilder.PanelSettingsAsset();
            var runner = StorySandboxBuilder.StoryRig(panel, StorySandboxBuilder.ImportCutscenes(), null);
            runner.GetComponent<DirectPlayStart>().Sequence = "dlg_pro_montage_875";
            var mission = new GameObject("Ford").AddComponent<MissionDirector>();
            mission.Runner = runner;
            mission.LeaveOn = new[] { "dlg_pro_farmstead" };
            mission.LeaveTo = SessionFlow.FarmLevel;
            mission.EncounterKinds = new[] { "shieldwall" };
            var wall = mission.gameObject.AddComponent<ShieldWall>();
            wall.Mission = mission;
            wall.View = MainCamera(new Vector3(.18f,2.48f,-1.95f), Quaternion.Euler(19,0,0)).transform;
            wall.Danes = Group("Sigtrygg's household");
            wall.Fyrd = Group("Mercian fyrd");
            wall.Fyrd.position = Vector3.forward * 1.58f;
            for (int i = -3; i <= 4; i++)
            {
                Rank(wall, i, true);
                Rank(wall, i, false);
            }
            var objective = mission.gameObject.AddComponent<BeatObjective>();
            objective.BeatId = "enc_pro_wall_training";
            objective.Play = wall;
            mission.Objectives = new[] { objective };
            HaldwickBuilder.Hud(kit, panel, mission, null);
            River(wall);
            string path = "Assets/_Wolf/Scenes/Levels/act1/" + SessionFlow.WallLevel + ".unity";
            LevelDetail.Finish("Stream");
            if (!EditorSceneManager.SaveScene(scene, path)) throw new System.Exception("Could not save " + path);
            HaldwickBuilder.AddToBuild(path);
            AssetDatabase.SaveAssets();
            Debug.Log("[Level] built " + path);
        }

        internal static void Rank(ShieldWall wall, int slot, bool dane)
        {
            bool player = dane && slot == 0;
            string name = wall.Ridge && dane && slot==-2 ? "Eydis" : player ? "Ulfr" : wall.Drill ? "Fyrdman" : !dane ? "Fyrd" : slot == -1 ? "Sigtrygg" : slot == 1 ? "Asgeir" : "Dane";
            var body = SteadingBuilder.Person(name, dane && slot>0 && wall.Ridge ? wall.Ridge.Ravens : dane ? wall.Danes : wall.Fyrd,
                new Vector3(slot*.84f,0,0), dane ? 0 : 180, player ? 1.69f : 1.78f + slot%3*.045f,
                player ? F.Haldwick : dane ? F.Watch : PropModels.Blood);
            var t = body.transform;
            if(name=="Eydis") t.GetComponentInChildren<UlfrPose>().InRanks=true;
            var shield = PropModels.Shield("Shield", t, new Vector3(-.12f,1.07f,.4f), Quaternion.identity,
                player ? PropModels.Bone : dane ? F.Haldwick : PropModels.Blood, player ? F.Haldwick : PropModels.Bone);
            var spear = Group("Spear", t);
            spear.localPosition = new Vector3(.31f,.99f,.21f);
            spear.localRotation = Quaternion.Euler(14 + slot*2,0,0);
            Pole(spear,true,1.435f,-.71f);
            if (!player) return;
            if(!wall.Ridge && !wall.Drill) wall.Mission.Player = t;
            wall.Shield = shield.transform;
            wall.Spear = spear;
            if(wall.Ridge || wall.Drill) return;
            wall.Input = body.AddComponent<PlayerInputReader>();
            wall.Input.Actions = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(ControlsPath);
        }

        static void River(ShieldWall wall)
        {
            Sun().transform.rotation = Quaternion.Euler(38,-38,0);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = .017f;
            RenderSettings.fogColor = new Color(.64f,.74f,.79f);
            var root = Group("Mercian stream");
            var grass = Mat("M_SpringGrass", new Color(.36f,.46f,.22f), .1f);
            var water = Mat("M_Ford", new Color(.16f,.35f,.4f), .68f);
            wall.Water=Block(PrimitiveType.Cube,"Stream",root,Vector3.zero,new Vector3(180,.21f,30),water,false).GetComponent<MeshRenderer>();
            foreach (int side in new[]{-1,1})
                Block(PrimitiveType.Cube,"Bank",root,new Vector3(0,-.4f,side*39),new Vector3(180,2,62),grass,false);
            for (int i=-14; i<=14; i++)
            {
                float x = i*2.7f, z = 14 + Mathf.Cos(i*7)*4;
                Block(PrimitiveType.Cylinder,"Alder",root,new Vector3(x,2,z),new Vector3(.43f,2,.43f),F.Wood,false);
                Block(PrimitiveType.Sphere,"Leaves",root,new Vector3(x,5+Mathf.Sin(i),z),new Vector3(5,5,4),grass,false);
                Block(PrimitiveType.Sphere,"Stone",root,new Vector3(i*.74f,.1f,7+Mathf.Sin(i*4)),new Vector3(.7f,.4f,.8f),PropModels.Iron,false);
            }
        }

        internal static Renderer Pole(Transform parent,bool spear,float tip,float butt)
        {
            var wood=FieldArt.Surface("medieval_wood",new Color(.79f,.67f,.48f),.29f);
            var wrap=FieldArt.Surface("brown_leather",new Color(.54f,.36f,.22f),.21f);
            var metal=PropModels.Iron;
            var shaft=new Carving();
            Vector3 At(float h)=>Vector3.up*h;
            float end=spear?tip-.21f:tip;
            shaft.Tube(wood,At(butt),At(end),.021f,.017f,16);
            shaft.Tube(metal,At(butt-.02f),At(butt+.055f),.017f,.023f,12);
            for(int k=0;k<12;k++)
                shaft.Tube(wrap,At(.016f*k-.097f),At(.016f*k-.080f),.023f,.021f,12);
            shaft.Tube(metal,At(end-.105f),At(end+.022f),.024f,.016f,16);
            for(int k=0;k<3;k++)
                shaft.Tube(F.Gold,At(end-.094f+k*.012f),At(end-.089f+k*.012f),.024f,.024f,16);
            if(spear)
            {
                var edge=Mat("M_SpearEdge",new Color(.56f,.6f,.65f),.65f);
                edge.SetFloat("_Metallic",.72f);
                shaft.Tube(edge,At(end),At(end+.055f),.017f,.043f,4,.29f);
                shaft.Tube(edge,At(end+.055f),At(tip),.043f,.001f,4,.29f);
                shaft.Tube(metal,At(end),At(tip-.019f),.012f,.001f,8);
            }
            string name=spear?(butt<-.5f?"WallSpear":"GuardSpear"):"AxeHaft";
            shaft.Save(name,parent);
            return parent.Find(name).GetComponent<Renderer>();
        }
    }
}
