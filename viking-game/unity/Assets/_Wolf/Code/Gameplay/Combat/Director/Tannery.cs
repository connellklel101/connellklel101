using UnityEngine;
using Wolf.Combat;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed class Tannery : MonoBehaviour,IObjectivePlay
    {
        public Combatant Bearer;
        public CombatDirector Knives;
        BeatObjective welcomeGoal;
        float retry,threat;
        int startHealth;
        MissionDirector m;
        SwordLesson lesson;
        public void Begin(BeatObjective objective)
        {
            m=GetComponent<MissionDirector>();
            lesson=GetComponent<SwordLesson>();
            welcomeGoal=objective;
            StartKnives();
        }
        public void End()
        {
            lesson.ArmForBattle(false);
            Knives.Player.GetComponent<LockOnService>().Drop();
            Bearer.enabled=false;
            foreach(var foe in Knives.Enemies)if(foe)Destroy(foe.gameObject);
            Knives.Player.Revive(1);
            welcomeGoal.Progress=0;
            welcomeGoal.Marker=null;
            welcomeGoal=null;
        }
        void StartKnives()
        {
            retry=0;threat=9;
            m.Warp(new V(-23,.06f,-120),Quaternion.Euler(0,180,0));
            m.CameraTarget.GetComponentInParent<PlayerCamera>().SnapBehind();
            lesson.ArmForBattle(true);
            Knives.Player.Revive(1);
            Bearer.enabled=true;
            Bearer.Revive(Knives.Player.Difficulty==Difficulty.Valhalla?.4f:.6f);
            startHealth=Bearer.Health;
            Knives.Begin(Knives.Encounter);
        }

        void Update()
        {
            if(!welcomeGoal||Time.deltaTime<=0)return;
            if(!Knives.IsRunning)
            {
                if(Knives.Result=="win"){m.FinishObjective(this,Bearer.IsDead?"lost":"win");return;}
                welcomeGoal.Objective="Regroup at the tannery";
                retry+=Time.deltaTime;
                if(retry>1.8f)
                {
                    foreach(var foe in Knives.Enemies)if(foe)Destroy(foe.gameObject);
                    StartKnives();
                }
                return;
            }
            threat-=Time.deltaTime;
            bool targeted=false;
            foreach(var foe in Knives.Enemies)
                if(foe&&!foe.Out&&foe.Target==Bearer){targeted=true;break;}
            foreach(var enemy in Knives.Enemies)
            {
                if(!enemy||enemy.Out)continue;
                if(Bearer.IsDead){if(enemy.Target==Bearer)enemy.Alert(Knives.Player);targeted=false;continue;}
                if(enemy.Target==Bearer)
                {
                    if(V.Distance(enemy.transform.position,m.Player.position)<1.9f){enemy.Alert(Knives.Player);targeted=false;}
                    else targeted=true;
                }
                else if(threat<=0&&!targeted && V.Distance(enemy.transform.position,m.Player.position)>2)
                {
                    enemy.Alert(Bearer);threat=12;targeted=true;
                }
            }
            welcomeGoal.Marker=targeted?Bearer.transform:null;
            welcomeGoal.Objective=Bearer.IsDead?"Bassa has fallen • Defeat the remaining men":targeted?"Bassa is exposed • Intercept his attacker":"Hold the tannery • Protect Bassa";
            welcomeGoal.Progress=Bearer.Health/(float)startHealth;
        }

    }
}
