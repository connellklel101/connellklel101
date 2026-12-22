using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Core;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed partial class Cyneburh
    {
        public Transform Fens,Fowler,GuideBoy,SaltEye,Ferryman,Punt,Pole,Sparks,RaidFlames;
        public Transform[] FenGear,FenTools;
        BeatObjective fenGoal;
        int[] fenMarks;
        int fenIndex,row,column;
        float glide,stroke,steer,repeatCut,chill;
        bool skating,poling;
        bool FenLocked=>fenGoal&&(skating||poling||fenGoal.BeatId=="ch11_channel");
        readonly int[] weakIce={493,556,626,788,868,957,1040};
        // Each bit is an immovable shoal. Cut two neighbouring cells with overlap from row to row.
        readonly int[] shoals={33,7,3,35};
        readonly int[] opened=new int[4];

        void SetFen()
        {
            bool active=scene.StartsWith("dlg_ch11_")||scene is "dlg_ch12_arrow" or "dlg_ch12_return" or "dlg_ch12_thaw" or "dlg_ch12_camp";
            Fens.gameObject.SetActive(active);
            if(!active)return;
            Household.gameObject.SetActive(true);
            Hound.gameObject.SetActive(false);Cup.gameObject.SetActive(false);Jug.gameObject.SetActive(false);
            Bassa.gameObject.SetActive(false);Signet.gameObject.SetActive(false);Osric.gameObject.SetActive(false);
            Leofrun.gameObject.SetActive(Has("a2_saved_leofrun"));
            Cast[6].gameObject.SetActive(Has("cenwulf_freed")||Has("cenwulf_bought"));
            Cast[7].gameObject.SetActive(Has("sq_hostages_protected"));
            Cast[8].gameObject.SetActive(Has("sq_hostages_ignored"));
            Ferryman.gameObject.SetActive(!Has("sq_hostages_ignored"));
            var state=Services.Get<StoryService>().State;
            int plan=state.Flag("a3_war_way").ToString() switch{"raid"=>0,"burh"=>1,"fen"=>2,_=>-1};
            for(int j=0;j<3;j++)FenGear[j].gameObject.SetActive(j==plan);
            bool night=scene is "dlg_ch11_raid" or "dlg_ch11_scouts" or "dlg_ch11_informer";
            if(night)Dusk();
            else
            {
                Sun.color=new Color(.92f,.88f,.82f);
                Sun.transform.rotation=Quaternion.Euler(19,-52,0);
                RenderSettings.fogColor=new Color(.61f,.69f,.73f);
            }
            Sparks.gameObject.SetActive(false);RaidFlames.gameObject.SetActive(false);
            for(int i=0;i<FenTools.Length;i++)FenTools[i].gameObject.SetActive(i>=3&&i<9);
            void Put(Transform a,float x,float z,float yaw=180)=>a.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            Put(King,619,304,216);Put(Bishop,620,304,215);Put(Monk,614,293,209);
            Put(Captain,615,301,128);Put(Leofrun,613,292,233);Put(Fowler,617,304,157);
            Put(GuideBoy,611,292,140);Put(Cast[6],614,292,248);Put(Cast[4],612,293,170);
            Put(Cast[7],611,290,74);Put(Cast[8],609,286,130);
            Put(SaltEye,610,715,228);
            Punt.gameObject.SetActive(scene=="dlg_ch11_punt");Pole.gameObject.SetActive(Punt.gameObject.activeSelf);
            switch(scene)
            {
                case "dlg_ch11_punt":
                    WarpWest(600,0);Put(Captain,600.42f,2.02f);Put(Monk,599.54f,2);
                    break;
                case "dlg_ch11_council":WarpWest(611,300,90);break;
                case "dlg_ch11_skates":WarpWest(600,309);Put(Fowler,602,311);break;
                case "dlg_ch11_foragers":WarpWest(600,706);Put(Fowler,608,712);break;
                case "dlg_ch11_eels":WarpWest(600,724);Put(Fowler,602,726);break;
                case "dlg_ch11_mere":WarpWest(600,748);Put(GuideBoy,598,750);Put(Fowler,609,1107);Put(Monk,614,1139);break;
                case "dlg_ch11_boats":WarpWest(606,1141);Put(Fowler,604,1152);break;
                case "dlg_ch11_scouts":WarpWest(586,310);Put(Fowler,590,332);Put(GuideBoy,582,332,120);Put(Cast[8],587,313);break;
                case "dlg_ch11_informer":WarpWest(614,299);Put(Fowler,610,286);break;
                case "dlg_ch11_raid":WarpWest(614,293);Put(Captain,612,298,135);break;
                case "dlg_ch11_truce":WarpWest(612,284);Put(SaltEye,616,301);break;
                case "dlg_ch11_camp":
                    if(first||m.Player.position.x<609)WarpWest(614,300);
                    break;
            }
        }

        void BeginFen(BeatObjective o)
        {
            fenGoal=o;fenIndex=0;glide=stroke=steer=repeatCut=chill=0;
            string key=travel.Input.Actions.FindAction("Gameplay/Interact").GetBindingDisplayString();
            poling=o.BeatId is "ch11_punt" or "ch11_landing" or "ch11_lode_punt";
            skating=o.BeatId is "ch11_skates" or "ch11_mere";
            if(poling||skating)
            {
                travel.SetCrouch(false);
                Punt.gameObject.SetActive(poling);Pole.gameObject.SetActive(poling);
                m.CameraTarget.ShoulderHeight=poling?2.18f:1.72f;
                o.Hint=skating?"Steer to the red stakes • Dark ice breaks":"Hold forward to push • Steer between the reeds";
                return;
            }
            if(o.BeatId=="ch11_channel")
            {
                row=0;column=2;System.Array.Clear(opened,0,4);
                o.Objective="Cut a channel for the barges";
                o.Hint="Steer left or right • "+key+"   Cut a pair • Overlap the previous cut";
                return;
            }
            fenMarks=o.BeatId switch
            {
                "ch11_traps"=>Has("fen_cut")?new[]{0,Has("fen_snare")?1:2}:new[]{1,2},
                "ch11_eels"=>new[]{3,4,5},
                "ch11_wain"=>new[]{6,7,8},
                "ch11_torches"=>new[]{9,10,11},
                _=>throw new System.ArgumentException(o.BeatId)
            };
            foreach(int k in fenMarks)FenTools[k].gameObject.SetActive(true);
            o.Hint=key+"   Interact close to the marker";
            MarkFen();
        }
        static readonly string[] fenTasks={"Cut a weakness in the ice","String the snare","Light the decoy","Set a basket at the steaming spring","Set the second basket upstream","Set the third trap","Sound the hollow ice","Break through beside the axle","Secure the rope to the tripod","Light the north end","Ignite the middle","Light the last hurdle"};
        void MarkFen()
        {
            int k=fenMarks[fenIndex];
            fenGoal.Marker=FenTools[k];
            fenGoal.Objective=$"{fenTasks[k]}   {fenIndex+1}/{fenMarks.Length}";
            fenGoal.Progress=(float)fenIndex/fenMarks.Length;
        }
        void EndFen()
        {
            fenGoal.Marker=null;fenGoal.Progress=0;
            if(poling&&fenGoal.BeatId!="ch11_punt")
            {
                Punt.gameObject.SetActive(false);Pole.gameObject.SetActive(false);
            }
            m.CameraTarget.ShoulderHeight=1.55f;
            body.LockArms(V.zero,V.zero);
            poling=skating=false;fenGoal=null;
        }

        void PolePose()
        {
            var p=m.Player.position;
            Punt.position=new V(p.x,.01f+.025f*Mathf.Sin(stroke),p.z);
            Pole.SetPositionAndRotation(p+new V(.7f,1.14f,.33f),Quaternion.Euler(29*Mathf.Sin(stroke),0,14));
            body.LockArms(Pole.TransformPoint(V.up*.34f),Pole.TransformPoint(V.down*.13f));
            if(scene=="dlg_ch11_skates")Fowler.position=p+new V(0,0,2);
            if(scene=="dlg_ch11_punt")
            {
                Captain.position=p+new V(.42f,0,2.02f);
                Monk.position=p+new V(-.46f,0,2);
            }
        }

        void FenTick()
        {
            if(!travel.Input.Live)return;
            float dt=Time.deltaTime;
            if(fenGoal.BeatId.StartsWith("ch12_")){SwanTick(dt);return;}
            if(poling||skating)
            {
                var motion=travel.Input.Move;
                float end=fenGoal.BeatId switch{"ch11_punt"=>146,"ch11_landing"=>300,"ch11_lode_punt"=>451,"ch11_skates"=>699,_=>1102};
                var p=m.Player.position;
                glide=Mathf.MoveTowards(glide,Mathf.Clamp01(motion.y)*(skating?10:6.6f),dt*(skating?6:8));
                steer=Mathf.MoveTowards(steer,motion.x*(skating?6.4f:3.4f),dt*12);
                float x=Mathf.Clamp(p.x+steer*dt,593.8f,606.2f);
                stroke+=dt*glide*.54f;
                m.Motor.Move(new V((x-p.x)/dt,0,glide),dt);
                if(skating)
                {
                    int patch=0;
                    foreach(int z in weakIce)
                        if(Mathf.Abs(z-p.z)<6 && Mathf.Abs(x-(z%2==0?603:597))<4.8f)patch=z;
                    chill=Mathf.Clamp01(chill+dt*(patch>0?1.38f:-1.8f));
                    fenGoal.Progress=chill;
                    if(patch>0)
                    {
                        fenGoal.Hint=patch%2==0?"Cracking • Steer left!":"Cracking • Steer right!";
                        if(chill>=1)
                        {
                            WarpWest(600,patch-18);chill=glide=steer=0;
                            Services.Events.Raise(new ObjectiveNote("Thin ice • Back on the safe edge"));
                        }
                    }
                    else fenGoal.Hint="Follow the red stakes • Avoid fractured blue ice";
                    if(fenGoal.BeatId=="ch11_mere")GuideBoy.SetPositionAndRotation(new V(605,0,p.z+7),Quaternion.identity);
                }
                fenGoal.Objective=(skating?"Skate":"Pole")+"   •   "+Mathf.Max(0,Mathf.CeilToInt(end-p.z))+" m";
                if(p.z>=end)
                {
                    if(fenGoal.BeatId=="ch11_lode_punt")Fowler.position=new V(602,0,453);
                    if(fenGoal.BeatId=="ch11_skates"){WarpWest(607,699,90);Fowler.position=new V(612,0,707);}
                    m.FinishObjective(this);
                }
                return;
            }
            if(fenGoal.BeatId=="ch11_channel"){CutChannel(dt);return;}
            if(!travel.Input.InteractPressed||V.Distance(m.Player.position,fenGoal.Marker.position)>2.75f)return;
            int id=fenMarks[fenIndex];
            if(id<3||id>=9)FenTools[id].gameObject.SetActive(false);
            if(id>=9)Sparks.gameObject.SetActive(true);
            if(++fenIndex==fenMarks.Length){m.FinishObjective(this);return;}
            MarkFen();
        }

        void CutChannel(float dt)
        {
            repeatCut-=dt;
            float dx=travel.Input.Move.x;
            if(Mathf.Abs(dx)<.35f)repeatCut=0;
            else if(repeatCut<=0){column=Mathf.Clamp(column+(dx>0?1:-1),0,4);repeatCut=.24f;}
            if(!travel.Input.InteractPressed)return;
            int cut=3<<column;
            if((cut&shoals[row])!=0){fenGoal.Objective="Stone beneath the ice • Move the cut";return;}
            if(row>0&&(opened[row-1]&cut)==0)
            {
                row=0;fenGoal.Progress=0;System.Array.Clear(opened,0,4);
                fenGoal.Objective="Disconnected cut • Replan from the landing";return;
            }
            opened[row++]=cut;
            fenGoal.Progress=row*.25f;
            fenGoal.Objective="Channel cut   "+row+"/4";
            if(row==4)m.FinishObjective(this);
        }
        void DrawChannel()
        {
            float s=Mathf.Min(Screen.height*.105f,Screen.width*.12f);
            var old=GUI.color;
            var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=(int)(s*.38f)};
            GUI.color=new Color(.04f,.09f,.12f,.95f);
            GUI.DrawTexture(new Rect(Screen.width*.5f-3.18f*s,Screen.height*.5f-2.2f*s,6.36f*s,4.4f*s),Texture2D.whiteTexture);
            for(int y=0;y<4;y++)for(int x=0;x<6;x++)
            {
                var cell=new Rect(Screen.width*.5f+(x-3)*s,Screen.height*.5f+(1-y)*s,s-3,s-3);
                bool blocked=(shoals[y]&(1<<x))!=0,selected=y==row&&x>=column&&x<=column+1;
                GUI.color=selected?new Color(.95f,.69f,.28f):blocked?new Color(.28f,.22f,.19f):(opened[y]&(1<<x))!=0?new Color(.06f,.4f,.5f):new Color(.66f,.82f,.88f);
                GUI.DrawTexture(cell,Texture2D.whiteTexture);
                GUI.color=selected?Color.black:Color.white;
                GUI.Label(cell,blocked?"×":selected?"O":"",style);
            }
            GUI.color=old;
        }

        void FenShot(string id,int i,float t)
        {
            if(id=="cs_ch11_reeds")
            {
                var p=m.Player.position;
                if(i==0)Frame(p+new V(7,5,-7+t*3),p+V.up);
                else if(i==1)Frame(p+new V(-5,1.3f,6-t),p+V.up);
                else if(i==2)Frame(new V(600,2,51+6*t),new V(600,1,70));
                else if(i==5)Frame(p+new V(0,4,-6+t*2),p+new V(0,1,9));
                else Portrait(i==3?Monk:Captain,1.5f);
            }
            else if(id=="cs_ch11_hartsey")
            {
                if(i==0)Frame(new V(603,7,295+t*4),new V(614,1,301));
                else if(i==1)Frame(new V(610,2.7f,295+t),new V(611,1,300));
                else if(i==2)Frame(new V(618,2.8f,300+t),new V(618,1.4f,304));
                else Portrait(i==3?King:Fowler,2.05f-.41f*t);
            }
            else if(id=="cs_ch11_willow")
            {
                if(i==0)Frame(new V(605,3+6*t,1102),new V(611,4,1109));
                else if(i==1)Frame(new V(608,10,1108+4*t),new V(602,1,1127));
                else Frame(new V(604,2.2f,1126+t),new V(607,.9f,1130));
            }
            else if(id=="cs_ch11_hurdle_fire")
            {
                if(V.Distance(m.Player.position,new V(586,0,329))>.27f)WarpWest(586,329);
                Sparks.gameObject.SetActive(i>=2);
                if(i==0)Frame(new V(590,4.2f,331+t),new V(586,1,338));
                else if(i==2)Frame(new V(581,2,336+3*t),new V(586,1,338));
                else if(i==4)Frame(new V(587,6+t,330),new V(586,1,340));
                else Portrait(i==1?GuideBoy:Fowler,1.9f);
            }
            else if(id=="cs_ch11_informer")
            {
                if(V.Distance(m.Player.position,new V(612,0,283))>.27f)WarpWest(612,283);
                var suspect=Has("sq_hostages_ignored")?Cast[8]:Ferryman;
                if(i==0)Frame(new V(614,4,281+t),new V(609,1,286));
                else if(i==1)Frame(suspect.position+new V(1.3f,.63f,-1),suspect.position+V.up*.7f);
                else Portrait(i==2?Fowler:i==4?m.Player:suspect,2.12f-t*.35f);
            }
            else
            {
                RaidFlames.gameObject.SetActive(i>=1);
                if(i==0)Frame(new V(614,9,301+2*t),new V(612,1,296));
                else if(i==1)Frame(new V(614,6.8f,290+t),new V(612,1.4f,296));
                else if(i==2)Frame(new V(614,3.6f,289+t),new V(615,1,296));
                else if(i==3)Portrait(Captain,2-t*.21f);
                else Frame(new V(613,5,290),new V(614,1,302));
            }
        }
    }
}
