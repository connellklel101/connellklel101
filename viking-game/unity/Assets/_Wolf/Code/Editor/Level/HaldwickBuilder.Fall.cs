using Unity.Cinemachine;
using UnityEngine;
using Wolf.Cinematics;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;

namespace Wolf.EditorTools
{
    public static partial class HaldwickBuilder
    {
        internal static GameObject Actor(string name, Transform parent, Vector3 at, float yaw, float height, Material coat)
            => F.Person(name, parent, at, yaw, height, coat);

        static void Fall(Transform world, Transform people, Camera camera, MissionDirector mission)
        {
            var stage = mission.gameObject.AddComponent<HaldwickFall>();
            stage.Runner = mission.Runner;
            stage.Brain = camera.GetComponent<CinemachineBrain>();
            stage.Feast = people.gameObject;
            stage.PlayerVisual = mission.Player.Find("Visual").gameObject;
            var hall = SandboxKit.Group("LastStand", world);
            stage.HallCast = hall.gameObject;
            var father = Actor("Father", hall, Vector3.zero, 240, 1.85f, F.Haldwick);
            stage.Father = father.transform;
            var hrolf = Actor("Hrolf", hall, Vector3.zero, -20, 2.05f, F.Raider);
            stage.Hrolf = hrolf.transform;
            HouseFinish.Heirlooms(stage);
            var jarl = Actor("Sigtrygg", hall, new Vector3(1.22f,0,14.62f), -31, 1.93f, F.Watch);
            stage.Jarl = jarl.transform;
            Fire("Firelight", hall, new Vector3(1.8f,2.1f,16.1f), 9, 10);
            HallFire(stage);
            HouseFinish.Sack(stage);
            stage.HallCast.SetActive(false);

            // A separate stretch of coast below the playable ground, facing the burning burh.
            var coast = SandboxKit.Group("Strand", world);
            coast.localPosition = new Vector3(0,-4,-89);
            stage.Strand = coast.gameObject;
            SandboxKit.Block(PrimitiveType.Cube,"Sea",coast,new Vector3(0,-.2f,0),Quaternion.identity,new Vector3(220,.4f,180),
                SandboxKit.Mat("M_NightSea", new Color(.06f,.13f,.21f), .32f),false);
            Fire("ShoreGlow", coast, new Vector3(0,6,13), 25, 22);
            var ship = stage.Ship = SandboxKit.Group("Longship", coast);
            for(int i=0;i<6;i++)
                Actor("Oarsman",ship,Vector3.zero,180,1.68f,F.Raider);
            Actor("Aldric", ship, new Vector3(.32f,.6f,1), 0, 1.02f, F.Haldwick);
            Actor("GreyJarl", ship, new Vector3(-.54f,.23f,1.1f), 30, 1.86f, F.Watch);
            stage.Sea=coast.Find("Sea").GetComponent<MeshRenderer>();
            HouseFinish.Strand(stage);
            Fire("Lantern", ship, new Vector3(.1f,2,-.45f), 4, 7);
            stage.Strand.SetActive(false);
        }

        internal static void HallFire(HaldwickFall stage)
        {
            var hall=stage.HallCast.transform;
            for(int i=0;i<8;i++)
            {
                int side=i%2==0?-1:1;
                var at=new Vector3(side*4.55f,.39f,8.6f+i/2*1.58f);
                LevelDetail.FireMotion(LevelDetail.Flame(at,.53f,1.45f,1.12f,hall));
                var beam=new Vector3(side*3.8f,2.1f+i%4*.53f,i<4?9:15);
                LevelDetail.FireMotion(LevelDetail.Flame(beam,.61f,1.45f,.96f,hall));
                var smoke=SandboxKit.Group("Smouldering beam",hall);
                smoke.localPosition=beam;
                LevelDetail.WatchSmoke(smoke);
            }
            for(int i=-3;i<=3;i++)
                LevelDetail.AshbyFire(LevelDetail.Flame(new Vector3(i*1.31f,1.1f+.23f*(i%3),19.38f),1.37f,.3f,1.6f,hall));
            foreach(int side in new[]{-1,1})
                Fire("Beam glow",hall,new Vector3(2.7f*side,2.2f,side<0?9:13),7,8);
        }
    }
}
