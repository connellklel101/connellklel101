using UnityEngine;
using Wolf.Core;
using Wolf.Combat;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed class SomersetRaid : MonoBehaviour,IObjectivePlay
    {
        public EncounterDef[] Bands;
        public CombatDirector Fight;
        public Cyneburh Court;
        MissionDirector m;
        BeatObjective current;
        float strike,attack,reset;
        bool pen,duel,ally,ditch,trial;
        int lives;
        EncounterDef siegeFight;
        public void Begin(BeatObjective o)
        {
            m=GetComponent<MissionDirector>();current=o;
            pen=o.BeatId=="enc_ch08_pen";duel=o.BeatId=="enc_ch08_eydis_duel";
            ally=pen||o.BeatId=="enc_ch08_jetty";
            ditch=o.BeatId=="enc_ch08_ditch";
            BeginFight();
        }
        void BeginFight()
        {
            var id=current.BeatId;
            bool farm=id is "enc_ch08_farm" or "enc_ch09_byre";
            trial=id is "enc_ch09_waldric" or "enc_ch09_frank";
            if(trial)
            {
                Court.Waldric.gameObject.SetActive(false);
                GetComponent<SwordLesson>().Gate.SetActive(true);
            }
            if(id=="enc_ch08_farm"&&Services.Get<StoryService>().State.Flag("a2_farm_bluff").Truthy)id="enc_ch08_bluff";
            bool siege=id.StartsWith("enc_ch10_");
            var encounter=System.Array.Find(Bands,x=>x.Id==id);
            bool fen=id.StartsWith("enc_ch11_");
            if(siege||fen)
            {
                if(siegeFight)Destroy(siegeFight);
                encounter=siegeFight=Instantiate(encounter);
                var wave=encounter.Waves[0];
                var state=Services.Get<StoryService>().State;
                bool Has(string key)=>state.Flag(key).Truthy;
                int change=0;
                if(id.EndsWith("_first"))change=Has("sq_hostages_protected")?-2:Has("sq_hostages_ignored")?2:0;
                if(id.EndsWith("_final"))
                {
                    if(state.Faction(Wolf.Story.Faction.Army)<=-10)change++;
                    if(id.Contains("_k_")&&!Has("a2_skuli_dead"))change++;
                    if(Has("sq_wager_won")||id.Contains("_k_")&&Has("a2_waldric_spared"))change--;
                }
                if(id=="enc_ch11_ice"&&Has("fen_cut"))change--;
                if(id=="enc_ch11_stores"&&Has("fen_snare"))change--;
                if(fen&&Has("fen_decoy")&&id=="enc_ch11_ice")wave.Enemies[1]=wave.Enemies[0];
                int count=wave.Enemies.Length;
                System.Array.Resize(ref wave.Enemies,count+change);
                for(int j=count;j<wave.Enemies.Length;j++)wave.Enemies[j]=wave.Enemies[0];
            }
            m.Warp(siege||fen?GameObject.Find(encounter.Waves[0].SpawnPoints[0]).transform.position-V.forward*9:trial?new V(0,.055f,-3):new V(220,.055f,ditch?994:farm?1026:1094),Quaternion.identity);
            m.CameraTarget.GetComponentInParent<PlayerCamera>().SnapBehind();
            GetComponent<SwordLesson>().ArmForBattle(true);
            Fight.Player.Revive(1);
            Court.Sister.gameObject.SetActive(!duel);
            Court.Crow.gameObject.SetActive(!ally);
            Court.Hild.gameObject.SetActive(!farm);
            foreach(var p in Court.Prisoners)p.gameObject.SetActive(true);
            lives=8;attack=5;strike=2;reset=0;
            Fight.Begin(encounter);
            if(fen)
            {
                current.Objective=id=="enc_ch11_hurdles"?"Clear Gull Reach":id=="enc_ch11_raid"?"Hold the Hartsey landing":"Defend the eel stores";
                return;
            }
            if(siege)
            {
                current.Objective=id.EndsWith("_final")?"Break the last guard":"Fight through the burning street";
                return;
            }
            current.Objective=trial?(id=="enc_ch09_frank"?"Waldric • Evade the unshielded rush":"Waldric • Break the shield guard"):
                id=="enc_ch09_mill"?"Save the miller’s grain":pen?"Defend the pen":duel?"Disarm Eydis • Draw first blood":ally?"Stand with Eydis against Skuli":ditch?"Clear the cart barricade":"Drive the looters from the farm";
        }
        public void End()
        {
            if(trial)
            {
                GetComponent<SwordLesson>().Gate.SetActive(false);
                Court.Waldric.gameObject.SetActive(true);
            }
            if(siegeFight)Destroy(siegeFight);
            Fight.Player.GetComponent<LockOnService>().Drop();
            GetComponent<SwordLesson>().ArmForBattle(false);
            Fight.Player.Revive(1);
            foreach(var e in Fight.Enemies)if(e)Destroy(e.gameObject);
            if(duel||ally)Court.Sister.gameObject.SetActive(true);
            if(current.BeatId=="enc_ch08_farm")Court.Hild.gameObject.SetActive(true);
            current.Hint=null;current.Marker=null;current.Progress=0;current=null;
        }
        void Update()
        {
            if(!current||Time.deltaTime<=0)return;
            if(!Fight.IsRunning)
            {
                if(Fight.Result=="win"){m.FinishObjective(this,pen&&lives<6?"lost":"win");return;}
                current.Hint="Reforming at the last checkpoint";
                if((reset+=Time.deltaTime)>2)
                {
                    foreach(var e in Fight.Enemies)if(e)Destroy(e.gameObject);
                    BeginFight();
                }
                return;
            }
            float dt=Time.deltaTime;
            attack-=dt;strike-=dt;
            if(ditch)
            {
                var archer=Fight.Enemies[Fight.Enemies.Count-1];
                if(!archer||archer.Out){current.Hint=null;return;}
                current.Hint=attack<1.5f?"Arrow incoming • Guard or dodge":"Watch the rear bowman";
                if(attack<=0)
                {
                    if(V.Distance(m.Player.position,archer.transform.position)>3)
                        Fight.Player.TakeHit(new AttackSnapshot{Weapon=WeaponKind.Unarmed,Zone=HitZone.Body,DamageScale=.62f},archer.Self);
                    attack=6;
                }
            }
            if(!ally)return;
            Wolf.AI.EnemyBrain near=null;
            float range=float.MaxValue;
            var sister=Court.Sister;
            foreach(var e in Fight.Enemies)
            {
                if(!e||e.Out)continue;
                float dist=V.Distance(sister.position,e.transform.position);
                if(dist<range){near=e;range=dist;}
            }
            if(!near)return;
            V dir=near.transform.position-sister.position;dir.y=0;
            if(dir.sqrMagnitude>.01f)sister.rotation=Quaternion.LookRotation(dir);
            if(range>1.57f)sister.position+=dir.normalized*dt*3.35f;
            else if(strike<=0)
            {
                near.Self.TakeHit(new AttackSnapshot{Weapon=WeaponKind.BeardedAxe,Zone=HitZone.Body,DamageScale=.71f},null);
                strike=2.7f;
            }
            if(!pen||lives==0)return;
            current.Progress=lives/8f;
            current.Marker=Court.Prisoners[lives-1];
            current.Hint=$"Captives {lives}/8 • Keep six alive • {Mathf.CeilToInt(attack)}s to the next attack";
            if(attack<=0)
            {
                if(V.Distance(m.Player.position,new V(212,0,1097))>5)
                    Court.Prisoners[--lives].gameObject.SetActive(false);
                else Services.Events.Raise(new ObjectiveNote("You held the gate."));
                attack=8;
            }
        }
    }
}
