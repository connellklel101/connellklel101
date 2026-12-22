using UnityEngine;
using Wolf.Player;
using Wolf.Core;
using Wolf.Combat;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed partial class Cyneburh
    {
        public Transform West,Mount,Seat,Escort,Pillion,Priest,Burner,Sister,Crow,Hild,Beacon,Rain,Sentry;
        public Transform[] Hooves,EscortLegs,Wolves,Prisoners,Fleet;
        public MeshRenderer Parrett;
        public Transform Gate;
        Mesh ridingSkin,escortSkin;
        BeatObjective errand;
        bool riding,returning,ford,meadow,coached;
        int round,wins,attempts;
        float clock,pace,stride,threshold;
        Transform companion;
        UlfrPose rider;
        string[] controls;
        bool InBattle=>m.Current && (m.Current.BeatId.StartsWith("enc_ch12_") || m.Current.BeatId.StartsWith("enc_ch11_") || m.Current.BeatId.StartsWith("enc_ch10_") || m.Current.BeatId.StartsWith("enc_ch08_") || m.Current.BeatId.StartsWith("enc_ch09_")) && m.Current.BeatId!="enc_ch08_lane";
        void WarpWest(float x,float z,float yaw=0)
        {
            m.Warp(new V(x,.055f,z),Quaternion.Euler(0,yaw,0));
            m.CameraTarget.GetComponentInParent<PlayerCamera>().SnapBehind();
        }
        void SetWest()
        {
            bool side=scene.StartsWith("dlg_sq_"),main=scene.StartsWith("dlg_ch08_");
            bool forest=scene is "dlg_sq_selwood" or "dlg_sq_priest" or "dlg_sq_escort";
            bool west=forest||scene=="dlg_sq_race"||main&&scene!="dlg_ch08_test"&&scene!="dlg_ch08_steps";
            bool wasWest=West.gameObject.activeSelf;
            West.gameObject.SetActive(west);
            Rain.gameObject.SetActive(scene=="dlg_ch08_steps");
            Sentry.gameObject.SetActive(scene=="dlg_sq_bower");
            if(!main&&!side)
            {
                if(wasWest||scene=="dlg_ch07_roam" && (m.Player.position.z< -145||m.Player.position.x>40))WarpWest(0,5);
                return;
            }
            void Put(Transform a,float x,float z,float yaw=180)=>a.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            void Town(float x,float z)
            {
                if(first||wasWest||m.Player.position.x>40)WarpWest(x,z);
            }
            Household.gameObject.SetActive(!west);
            Hound.gameObject.SetActive(false);
            Cup.gameObject.SetActive(false);
            Jug.gameObject.SetActive(false);
            Signet.gameObject.SetActive(false);
            Bassa.gameObject.SetActive(false);
            Mount.gameObject.SetActive(false);
            Escort.gameObject.SetActive(false);
            Beacon.gameObject.SetActive(scene=="dlg_sq_race");
            bool race=scene=="dlg_sq_race";
            foreach(var ship in Fleet)ship.gameObject.SetActive(!race);
            Sister.gameObject.SetActive(!race);
            Crow.gameObject.SetActive(!race);
            Hild.gameObject.SetActive(!Has("a2_hild_dead"));
            foreach(var wolf in Wolves)wolf.gameObject.SetActive(scene=="dlg_sq_selwood");
            foreach(var prisoner in Prisoners)prisoner.gameObject.SetActive(true);
            Gate.localRotation=Quaternion.identity;
            for(int i=0;i<Fleet.Length;i++)Fleet[i].position=new V(i==2?250:206+i*14,.89f,1109+i%2*2);
            West.Find("Reeve").gameObject.SetActive(scene=="dlg_ch08_ride");
            West.Find("Harvester").gameObject.SetActive(scene=="dlg_ch08_ride");
            Put(King,0,25);Put(Captain,-11,6,145);Put(Monk,-18,-8,157);
            Put(Osric,4,17,-100);Put(Leofrun,-23,-22,139);Put(Cast[3],3,-20);
            Put(Sister,220,1103);Put(Crow,228,1104,238);Put(Priest,262,82,175);
            Put(Steward,-15,-78,0);
            if(scene=="dlg_sq_bower")
            {
                Sun.color=new Color(.29f,.39f,.68f);
                RenderSettings.fogColor=new Color(.041f,.064f,.13f);
                WarpWest(-21,-67,180);Put(Leofrun,-18,-86,0);
            }
            else if(scene=="dlg_sq_birthday")
            {
                Sun.color=new Color(1,.57f,.33f);
                Sun.transform.rotation=Quaternion.Euler(12,-63,0);
                RenderSettings.fogColor=new Color(.74f,.44f,.31f);
                Put(Leofrun,21,-40,-46);Town(-11,-25);
            }
            else if(scene is "dlg_sq_brooch" or "dlg_ch08_test" or "dlg_sq_tafl")
            {
                WarpWest(0,18);Put(Leofrun,3,22,-110);Put(Captain,-2,20,95);
            }
            else if(scene is "dlg_sq_horn" or "dlg_sq_wrestle")
            {
                WarpWest(0,scene=="dlg_sq_horn"?18:-2);
                Put(Captain,0,scene=="dlg_sq_horn"?19.3f:2);
                Put(Cast[3],3,1,-90);
            }
            else if(scene=="dlg_sq_race")WarpWest(220,0);
            else if(forest)
            {
                float z=scene=="dlg_sq_selwood"?1:scene=="dlg_sq_priest"?68:Has("sq_hermit_threatened")?21:73;
                WarpWest(260,z,scene=="dlg_sq_escort"?180:0);
                Put(Monk,258,z+1,89);
                if(scene=="dlg_sq_escort")Put(Priest,262,z+2);
            }
            else if(scene=="dlg_ch08_ride")WarpWest(220,0);
            else if(scene=="dlg_ch08_causeway")WarpWest(220,500);
            else if(scene=="dlg_ch08_ditch"){WarpWest(220,994);Put(Captain,216,994,0);}
            else if(scene=="dlg_ch08_farm"){WarpWest(220,1026);Put(Captain,216,1024,0);}
            else if(scene=="dlg_ch08_lane"){WarpWest(220,1039);Put(Captain,215,1048,160);}
            else if(scene=="dlg_ch08_return"){WarpWest(220,976,180);Put(Captain,222,974,-61);}
            else if(scene=="dlg_ch08_steps")
            {
                WarpWest(0,10);Put(King,0,14);Put(Osric,3,11,-120);Put(Captain,-2,10,20);
                if(Has("a2_eydis_captured")){West.gameObject.SetActive(true);Put(Sister,1.6f,9,0);}
                RenderSettings.fogColor=new Color(.31f,.36f,.43f);
                Sun.color=new Color(.59f,.65f,.76f);
            }
            else if(main)
            {
                WarpWest(220,1098);Put(Captain,216,1097,45);
                if(scene=="dlg_ch08_look")
                {
                    Sister.gameObject.SetActive(Has("a2_eydis_captured"));
                }
                if(scene is "dlg_ch08_wire" or "dlg_ch08_look")
                {
                    Crow.gameObject.SetActive(false);
                    if(Has("a2_eydis_freed"))
                    {
                        Fleet[1].position=new V(234,.93f,1111);
                        if(scene=="dlg_ch08_wire")Sister.position=Fleet[1].position+new V(-4,0,-.68f);
                    }
                    if(Has("a2_eydis_bargain"))
                    {
                        Gate.localRotation=Quaternion.Euler(0,-96,0);
                        foreach(var prisoner in Prisoners)prisoner.gameObject.SetActive(false);
                    }
                }
            }
            else Town(0,5);
        }

        void StartErrand(BeatObjective o)
        {
            errand=o;
            clock=stride=pace=0;
            round=wins=attempts=0;
            coached=Has("sq_coached");
            controls=new[]{"{Interact}","{Block}","{Kick}","{Attack}"};
            if(o.BeatId.StartsWith("sq_board")){StartBoard();return;}
            if(o.BeatId is "ch09_guard" or "ch09_theft"){o.Marker=Chest;return;}
            if(o.BeatId=="sq_window"){o.Marker=Leofrun;return;}
            if(o.BeatId=="sq_wolves"){WarpWest(260,56);o.Marker=Wolves[0];return;}
            if(o.BeatId is "sq_wrestle" or "sq_horn")
            {
                WarpWest(0,o.BeatId=="sq_horn"?18:1);
                threshold=coached?3.1f:2.1f;
                return;
            }
            riding=true;returning=o.BeatId=="ch08_home";ford=meadow=false;
            if(!ridingSkin)
            {
                var mesh=Horse.GetComponent<MeshFilter>().sharedMesh;
                var mats=Horse.GetComponent<MeshRenderer>().sharedMaterials;
                ridingSkin=Yule.BindHorse(Mount,Hooves,mesh,mats);
                escortSkin=Yule.BindHorse(Escort,EscortLegs,mesh,mats);
            }
            companion=returning&&Has("a2_eydis_captured")?Sister:Captain;
            rider=companion.GetComponentInChildren<UlfrPose>();
            Mount.gameObject.SetActive(true);Escort.gameObject.SetActive(true);
            if(companion==Captain)Captain.GetComponent<CharacterController>().enabled=false;
            m.CameraTarget.ShoulderHeight=2.37f;
            body.enabled=false;
            o.Hint="Move forward to canter • Steer left and right";
        }
        // Four legs from two poses: gathered under the belly, then stretched over the ground.
        static void Prowl(Transform wolf,bool running,float snap,float dt)
        {
            var skin=wolf.GetComponentInChildren<SkinnedMeshRenderer>();
            float beat=Mathf.Sin(Time.time*13+wolf.GetSiblingIndex());
            void Key(string pose,float share)
            {
                int k=skin.sharedMesh.GetBlendShapeIndex(pose);
                skin.SetBlendShapeWeight(k,Mathf.MoveTowards(skin.GetBlendShapeWeight(k),100*share,900*dt));
            }
            Key("Gather",running?Mathf.Max(0,beat):0);
            Key("Reach",running?Mathf.Max(0,-beat):0);
            Key("Lower",running?.25f:.8f);
            Key("Snap",snap);
            Key("Inhale",.5f+.5f*Mathf.Sin(Time.time*3.1f+wolf.GetSiblingIndex()));
            skin.transform.localPosition=Vector3.down*(running?.15f*Mathf.Abs(beat):0);
        }

        void StopErrand()
        {
            if(!errand)return;
            if(errand.BeatId=="sq_horn")Cup.gameObject.SetActive(false);
            if(errand.BeatId=="sq_wrestle")
            {
                body.LockArms(V.zero,V.zero);
                Captain.GetComponentInChildren<UlfrPose>().LockArms(V.zero,V.zero);
            }
            if(riding)
            {
                Mount.gameObject.SetActive(false);Escort.gameObject.SetActive(false);
                companion.position=m.Player.position+V.right*2.3f;
                rider.transform.localPosition=V.zero;
                if(companion==Captain)Captain.GetComponent<CharacterController>().enabled=true;
                body.transform.localPosition=V.zero;body.enabled=true;
                m.CameraTarget.ShoulderHeight=1.55f;
                riding=false;
            }
            if(arms)arms.enabled=true;
            arms=null;
            board=null;
            errand.Progress=0;errand.Marker=null;errand.Hint=null;
            errand=null;
        }
        void ErrandTick()
        {
            if(!travel.Input.Live)return;
            float dt=Time.deltaTime;
            clock+=dt;
            if(board!=null){BoardTick();return;}
            if(riding){RideRoad(dt);return;}
            var pos=m.Player.position;
            if(errand.BeatId is "ch09_guard" or "ch09_theft"){Vigil(pos,dt);return;}
            if(errand.BeatId=="sq_window")
            {
                float x=-20+Mathf.Sin(clock*1.12f)*4;
                Sentry.position=new V(x,0,-76);
                Sentry.rotation=Quaternion.Euler(0,Mathf.Cos(clock*1.12f)>0?90:-90,0);
                var dir=pos-Sentry.position;
                bool seen=dir.magnitude<1.65f||V.Dot(dir.normalized,Sentry.forward)>.48f && dir.magnitude<(travel.Crouched?3:6);
                errand.Progress=Mathf.Clamp01(errand.Progress+dt*(seen?1.4f:-.58f));
                errand.Objective=seen?"Spotted • Fall back":"Slip past the guard to the third candle";
                errand.Hint=controls[0]+"   Signal beneath the third window • Crouch to stay low";
                if(errand.Progress>=1){WarpWest(-21,-67,180);errand.Progress=0;}
                else if(dir.z< -7 && V.Distance(pos,Leofrun.position)<2.8f&&travel.Input.InteractPressed)m.FinishObjective(this);
                return;
            }
            if(errand.BeatId=="sq_wolves")
            {
                var wolf=Wolves[round];
                var dir=pos-wolf.position;dir.y=0;
                wolf.rotation=Quaternion.LookRotation(dir.sqrMagnitude>.01f?dir:V.forward);
                if(dir.magnitude>2.1f)
                {
                    wolf.position+=dir.normalized*dt*4.1f;
                    clock=0;
                }
                else if(clock>1.55f)
                {
                    WarpWest(260,56);wolf.position=new V(260,0,65);clock=0;
                    Services.Events.Raise(new ObjectiveNote("A bite drives you back. Hold your guard before striking."));
                }
                else if(travel.Input.BlockHeld&&travel.Input.AttackPressed)
                {
                    wolf.gameObject.SetActive(false);round++;clock=0;
                    if(round==4){m.FinishObjective(this);return;}
                    errand.Marker=Wolves[round];
                }
                foreach(var beast in Wolves)
                    if(beast.gameObject.activeSelf)Prowl(beast,beast==wolf&&dir.magnitude>2.1f,beast==wolf?Mathf.InverseLerp(1.1f,1.5f,clock):0,dt);
                errand.Objective=$"Guard the spring  {round}/4   •   Hold {controls[1]}";
                errand.Hint=dir.magnitude<=2.1f?"Counter now   "+controls[3]:"Wait until the wolf is in reach";
                return;
            }
            bool horn=errand.BeatId=="sq_horn";
            int key=horn?0:round+1;
            string cue=horn?"Drink":round==0?"Catch his wrist":round==1?"Trip his foot":"Throw";
            bool open=clock>=threshold;
            errand.Objective=$"{(horn?"Horn and Hold":"Wrestling")}   {wins} / 2    •   {(open?"NOW":"Ready")}   {cue}   {controls[key]}";
            errand.Hint="Win two of three rounds. Wait for the call.";
            errand.Progress=Mathf.Clamp01(clock/threshold);
            bool press=key switch {0=>travel.Input.InteractPressed,1=>travel.Input.BlockPressed,2=>travel.Input.KickPressed,_=>travel.Input.AttackPressed};
            if(clock>threshold+(coached?2.4f:1.14f)||press&&clock>.38f)
            {
                if(open&&press)wins++;
                round++;clock=0;
                Services.Events.Raise(new ObjectiveNote(open&&press?"Your point":"Beornoth’s point"));
                if(wins==2||round-wins==2)m.FinishObjective(this,wins==2?"win":"lose");
            }
        }

        void RideRoad(float dt)
        {
            var input=travel.Input.Move;
            bool race=errand.BeatId=="sq_race";
            float dir=returning?-1:1;
            var p=m.Player.position;
            pace=Mathf.MoveTowards(pace,Mathf.Clamp01(input.y)*(race?13:10),dt*9);
            stride+=pace*dt*1.6f;
            float x=Mathf.Clamp(p.x+dir*input.x*dt*5,216.7f,223.3f);
            m.Motor.Move(new V((x-p.x)/dt,0,dir*pace),dt);
            if(race)
            {
                if(!returning&&p.z>340&&p.z<367&&x<219)ford=true;
                if(returning&&p.z<717&&p.z>685&&x>221)meadow=true;
                float limit=coached?244:193;
                float time=clock+(returning&&!ford?9:0)+(meadow?12:0);
                errand.Objective=$"Race to {(returning?"the gate":"the beacon")}   •   {Mathf.Max(0,limit-time):0}s";
                errand.Hint=!returning&&p.z<367?"Keep left at the white ford stones":returning&&p.z>685?"Keep right of the boggy meadow":"Hold forward to gallop";
                errand.Progress=Mathf.Clamp01(time/limit);
                if(p.z>=1140&&!returning){returning=true;WarpWest(x,1140,180);return;}
                if(returning&&p.z<=3)m.FinishObjective(this,time<=limit?"win":"lose");
                return;
            }
            float target=returning?5:errand.BeatId=="ch08_road"?500:986;
            errand.Objective=(returning?"Ride home":target==500?"Reach the barley field":"Ride towards the smoke")+$"   •   {Mathf.Max(0,dir*(target-p.z)):0} m";
            int part=(int)(Mathf.Abs(p.z-(returning?976:target==500?0:500))/128);
            if(part>attempts)
            {
                attempts=part;
                Services.Events.Raise(new ObjectiveNote(returning?Has("a2_eydis_captured")?"Grani’s reins pull taut behind you.":"Beornoth • We should make the gate before nightfall.":target==500?"Beornoth • Watch the fields. No birds over the corn.":"Beornoth • That smoke is coming from the cattle pens."));
            }
            if(dir*(p.z-target)>=0)m.FinishObjective(this);
        }

        void MountedPose()
        {
            var rot=m.Player.rotation;
            Mount.SetPositionAndRotation(m.Player.position,rot);
            Escort.SetPositionAndRotation(m.Player.position+rot*new V(2.25f,0,errand.BeatId=="sq_race"?Mathf.Clamp((clock*12.1f-(returning?2280-m.Player.position.z:m.Player.position.z)),-7,7):-1.5f),rot);
            Yule.Stride(Hooves,stride,Mathf.Clamp01(pace),true);
            Yule.Stride(EscortLegs,stride+.73f,Mathf.Clamp01(pace),true);
            body.transform.position=Seat.position+V.up*(.04f*Mathf.Cos(stride*2));
            body.Ride(Mount,0);
            companion.SetPositionAndRotation(Escort.position,rot);
            rider.transform.position=Pillion.position+V.up*(.04f*Mathf.Cos(stride*2+1.46f));
            rider.Ride(Escort,0);
        }

        // Two endgame positions. Move the king like a rook, with a pursuer answering each move.
        char[] board;
        int king,cursor,moves;
        float repeat;
        bool clicked;
        PlayerCombat arms;
        void StartBoard()
        {
            // a click on the board must not swing an axe
            arms=m.Player.GetComponent<PlayerCombat>();
            if(arms&&arms.enabled)arms.enabled=false;else arms=null;
            clicked=false;
            board=new string('.',81).ToCharArray();
            bool second=errand.BeatId=="sq_board_two";
            foreach(int n in second?new[]{2,6,14,27,35,45,53,58,74,78}:new[]{12,14,28,34,46,52,66,68})board[n]='X';
            cursor=king=second&&!Has("hub_tafl_hint_3")?40:31;
            moves=second?7:5;
            repeat=0;
            errand.Objective="Tafl • Escape to a corner";
            errand.Hint="The king slides any distance in a straight line. One hunter answers each move.";
        }
        static bool Corner(int n)=>n==0||n==8||n==72||n==80;
        bool ClearLine(int a,int b)
        {
            if(a==b||a/9!=b/9 && a%9!=b%9)return false;
            int step=(b>a?1:-1)*(a/9==b/9?1:9);
            for(int n=a+step;;n+=step)
            {
                if(board[n]!='.'||n==king)return false;
                if(n==b)return true;
            }
        }
        void BoardTick()
        {
            repeat-=Time.deltaTime;
            var stick=travel.Input.Move;
            if(stick.sqrMagnitude<.2f)repeat=0;
            else if(repeat<=0)
            {
                int x=cursor%9,y=cursor/9;
                if(Mathf.Abs(stick.x)>Mathf.Abs(stick.y))x+=stick.x>0?1:-1;
                else y+=stick.y>0?-1:1;
                cursor=Mathf.Clamp(y,0,8)*9+Mathf.Clamp(x,0,8);
                repeat=.19f;
            }
            bool slide=clicked||travel.Input.InteractPressed;
            clicked=false;
            if(!slide||!ClearLine(king,cursor))return;
            king=cursor;
            if(Corner(king)){m.FinishObjective(this);return;}
            int best=-1,from=-1,to=-1;
            for(int i=0;i<81;i++)if(board[i]=='X')
                for(int j=0;j<81;j++)
                {
                    if(Mathf.Abs(i%9-j%9)+Mathf.Abs(i/9-j/9)!=1||Corner(j)||!ClearLine(i,j))continue;
                    int dist=Mathf.Abs(king%9-j%9)+Mathf.Abs(king/9-j/9);
                    int score=20-dist;
                    foreach(int k in new[]{0,8,72,80})
                        if(ClearLine(king,k)&&ClearLine(king,j)&&ClearLine(j,k))score+=32;
                    if(score>best){best=score;from=i;to=j;}
                }
            if(from>=0){board[from]='.';board[to]='X';}
            if(--moves>0)for(int i=0;i<81;i++)if(ClearLine(king,i))return;
            m.FinishObjective(this,"lose");
        }

        // What the HUD draws of the board, and where its mouse comes in.
        public bool BoardOpen=>board!=null&&travel.Input.Live;
        public int BoardKing=>king;
        public int BoardCursor=>cursor;
        public int BoardMoves=>moves;
        public bool Hunter(int cell)=>board[cell]=='X';
        public bool CanSlide(int cell)=>ClearLine(king,cell);
        public void PointAt(int cell){if(BoardOpen)cursor=cell;}
        public void SlideTo(int cell){if(BoardOpen){cursor=cell;clicked=true;}}

        // The channel through the fen ice: rows run away from the landing, a cut takes two cells side by side.
        public const int ChannelRows=4,ChannelColumns=6;
        public bool ChannelOpen=>fenGoal&&fenGoal.BeatId=="ch11_channel"&&travel.Input.Live;
        public bool Shoal(int x,int y)=>(shoals[y]&(1<<x))!=0;
        public bool Opened(int x,int y)=>(opened[y]&(1<<x))!=0;
        public bool Cutting(int x,int y)=>y==row&&x>=column&&x<=column+1;

        void ErrandShot(string id,int i,float t)
        {
            if(id=="cs_sq_hand")
            {
                if(i==0)Frame(new V(3,2,-1),new V(0,1.32f,1));
                else Portrait(i==1?m.Player:Captain,1.65f-t*.25f);
                return;
            }
            if(id=="cs_sq_birthday"||id=="cs_sq_brooch")
            {
                bool bank=id=="cs_sq_birthday";
                V mark=bank?new V(19,.04f,-38):new V(1,.04f,21);
                if(V.Distance(m.Player.position,mark)>.22f)WarpWest(mark.x,mark.z,bank?137:90);
                V p=Leofrun.position;
                if(i==0)Frame(p+new V(2.55f,1.95f,2.5f),p+V.up*1.25f);
                else Portrait(i==1?Leofrun:bank?Leofrun:m.Player,i==1?2.1f-.71f*t:1.42f);
                return;
            }
            if(id=="cs_sq_spring"||id=="cs_sq_flight")
            {
                bool sober=id=="cs_sq_spring";
                Priest.position=sober?new V(255,.03f,72):new V(261,.03f,22);
                Priest.rotation=Quaternion.Euler(0,154,0);
                if(i==0)Frame(Priest.position+new V(3.5f,2.4f,-3.2f+t),Priest.position+V.up);
                else Portrait(Priest,2-.61f*t);
                return;
            }
            if(id=="cs_ch08_return")
            {
                if(i==0)Frame(new V(0,8.7f-t*1.5f,-152+t*3),new V(0,1.4f,-130));
                else if(i==1)Frame(new V(-3,2.1f,7.5f+t),new V(0,1.3f,10));
                else Portrait(i==3?Osric:King,i==4?1.71f:2.3f);
                return;
            }
            V centre=new V(220,.03f,1103);
            if(id=="cs_ch08_eydis_turns")
            {
                Sister.rotation=Quaternion.Euler(0,i<3?0:i==3?Mathf.SmoothStep(0,180,t):180,0);
                if(i==0)Frame(new V(215,4.7f,1094+2*t),new V(222,1.8f,1106));
                else if(i==1)Portrait(Captain,2.37f);
                else if(i==2||i==3)Frame(new V(221.14f,1.7f,1100+t*.63f),centre+V.up*1.4f);
                else if(i==6)Frame(new V(214,2.66f,1101),new V(220,1.38f,1101));
                else Portrait(i==4?Sister:m.Player);
                return;
            }
            if(id=="cs_ch08_river_ravens")
            {
                if(i==0){Sister.position=centre+V.forward*t;Frame(new V(221.87f,1.44f,1101+t),Sister.position+V.up*1.1f);}
                else if(i==2)Frame(new V(246,3,1100+t),new V(250,1.9f,1109));
                else if(i==4)Frame(new V(215.7f,2,1101),new V(220,1.4f,1101));
                else Portrait(i==1?Captain:Crow,1.76f);
                return;
            }
            // Restore the same marks after either a played fight or a skip.
            Sister.gameObject.SetActive(true);
            Crow.gameObject.SetActive(false);
            if(V.Distance(m.Player.position,new V(220,0,1098))>.21f)WarpWest(220,1098);
            Sister.rotation=Quaternion.Euler(0,180,0);
            if(id=="cs_ch08_capture")
            {
                Sister.position=centre;
                if(i>=1)Sister.GetComponentInChildren<UlfrPose>().Kneel(0,15,true);
                if(i==0)Frame(new V(222.64f,.96f,1100),centre+V.up*.85f);
                else if(i==3)
                {
                    Fleet[2].position=new V(250+7*t,.89f,1109);
                    Frame(new V(247,2.65f,1101),Fleet[2].position+V.up);
                }
                else if(i==5)Frame(new V(222.6f,1.5f,1101),centre+V.up*.97f);
                else Portrait(Sister,1.92f-.39f*t);
                return;
            }
            if(id=="cs_ch08_freed")
            {
                Fleet[1].position=new V(220+(i+t)*2.8f,.93f,1111);
                Sister.position=Fleet[1].position+new V(-4,0,-.68f);
                Sister.GetComponentInChildren<UlfrPose>().Carry();
                if(i==0||i==4)Frame(Fleet[1].position+new V(-7,2.46f,-8),Fleet[1].position+V.up);
                else if(i==1)Frame(Fleet[1].position+new V(0,1.8f,-5),Fleet[1].position+V.up);
                else Portrait(Sister,1.83f);
                return;
            }
            Sister.position=centre;
            Gate.localRotation=Quaternion.Euler(0,i==0?-96*t:-96,0);
            for(int j=0;j<Prisoners.Length;j++)
                Prisoners[j].position=new V(209+j%4,0,1097+j/4*1.6f-7*Mathf.Clamp01(i+t-1));
            if(i==0)Portrait(Sister);
            else if(i==1)Frame(new V(215,2.7f,1092-5*t),new V(210,1.3f,1097-7*t));
            else if(i==2)Frame(new V(206,3.55f,1101),new V(206,1.56f,1109));
            else Portrait(i==3?Captain:Sister);
        }
    }
}
