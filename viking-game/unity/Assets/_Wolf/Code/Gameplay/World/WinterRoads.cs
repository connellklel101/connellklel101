using UnityEngine;
using UnityEngine.InputSystem;
using Wolf.Core;
using Wolf.Story;

namespace Wolf.World
{
    // Optional tasks share the winter checkpoint. The only exit is an explicit second interaction.
    public sealed class WinterRoads : MonoBehaviour, IObjectivePlay
    {
        public Yule Yule;
        public Transform SpringLanding, Departure;
        bool Spring=>SpringLanding!=null;
        public Transform LostHammer, Lantern, Pouch, Scout;
        BeatObjective _beat;
        Transform _marker;
        Transform[] _places;
        StoryService _story;
        GameModeService _modes;
        int _selected, _near, _focus;
        Vector3 _pin;
        Vector3? _preview;
        Texture2D _atlas;
        bool _browsing;
        bool _open, _confirm;
        float _oldTime;
        int _closed;
        readonly string[] _names={"Sigtrygg  /  Chapter 2","Eydis at the forge","The missing hammer","Watch on the road","The dark beacon","A sealed purse","The oath stone","Jorvik  /  Chapter 4"};
        readonly string[] _tasks={"Depart for St. Cuthred’s","Speak to Eydis","Recover the hammer","Speak to the watchman","Light the south beacon","Take the purse","Leave silver for the dead","Sail to the Spear-Thing"};
        readonly Color _gold=new Color(.96f,.74f,.37f), _blue=new Color(.51f,.82f,.81f);

        public bool Browsing=>_open;
        public void Begin(BeatObjective objective)
        {
            _beat=objective;
            _atlas=Resources.Load<Texture2D>(Spring?"SpringAtlas":"WinterAtlas");
            _story=Services.Get<StoryService>();
            _modes=Services.Get<GameModeService>();
            _marker=new GameObject("Winter waypoint").transform;
            _marker.SetParent(transform);
            _places=new[]{Yule.Jarl,Yule.Eydis,LostHammer,Scout,Lantern,Pouch,Yule.Staves[2],Departure};
            if(Spring)
            {
                _places[0]=Has("ring_found")?Yule.Jarl:SpringLanding;
                _names[0]=Has("ring_found")?"Sigtrygg’s hall":"A glint on the quay";
                _tasks[0]=Has("ring_found")?"Return the silver ring":"Search the landing";
                _selected=7;
            }
            Yule.Sun.intensity=1.35f;
            RenderSettings.fogColor=new Color(.65f,.72f,.79f);
            RenderSettings.ambientLight=new Color(.48f,.51f,.59f);
            Yule.Horse.position=new Vector3(3,0,-8);
            Yule.Horse.gameObject.SetActive(true);
            Scout.gameObject.SetActive(true);
            Lantern.gameObject.SetActive(true);
            Refresh();
            Services.Events.Raise(new ObjectiveNote(Spring?"Chapter 3 complete. Spring at the steading. Open your map to explore.":"Winter at the steading. Open the map to choose a task or mark your own route."));
        }

        bool Has(string flag)=>_story.State.Flag("winter_"+flag).Truthy;
        int Target(int slot)=>slot switch {
            1 when Has("smith") && !Has("hammer") && !Has("forge_done")=>2,
            3 when Has("watch") && !Has("beacon_done")=>4,
            5 when Has("purse") && !Has("gift_done")=>6,
            _=>slot };
        bool Done(int slot)=>slot switch {0=>Spring && Has("ring_done"),1 or 2=>Has("forge_done"),3 or 4=>Has("beacon_done"),5 or 6=>Has("gift_done"),_=>false};
        string TaskName(int i)=>i==1 && Has("hammer")?"Return the hammer":_tasks[i];

        void Refresh()
        {
            if(Spring) SpringLanding.gameObject.SetActive(!Has("ring_found"));
            LostHammer.gameObject.SetActive(Has("smith") && !Has("hammer"));
            Pouch.gameObject.SetActive(!Has("purse"));
            Lantern.Find("Flame").gameObject.SetActive(Has("beacon_done"));
        }

        void Use(int i)
        {
            if(Spring && i==0)
            {
                bool found=Has("ring_found");
                if(found)
                    _story.Apply(Effects.Parse("set winter_ring_done; silver +4; kin +1; quest spring_ring done \"Returned the sailor’s ring to his family.\""));
                else
                    _story.Apply(Effects.Parse("set winter_ring_found; quest spring_ring active \"Bring the silver ring to Sigtrygg.\""));
                _places[0]=Yule.Jarl;
                _names[0]="Sigtrygg’s hall";
                _tasks[0]="Return the silver ring";
                _selected=found?-1:0;
                SpringLanding.gameObject.SetActive(false);
                Services.Events.Raise(new ObjectiveNote(found?"‘His daughter will be glad of it.’   Silver +4   Kin +1":"A sailor’s ring with a broken knot. Sigtrygg might know the mark."));
                Services.Events.Raise(new CheckpointReached("ch03_cp_spring"));
                return;
            }
            if(i==0 || i==7)
            {
                if(!_confirm) { _confirm=true; return; }
                Yule.Mission.FinishObjective(this);
                return;
            }
            string flag, note, reward="";
            int next;
            switch(i)
            {
                case 1 when Has("hammer"):
                    flag="forge_done"; next=-1; reward="; kin +2; quest winter_forge done \"Eydis has her hammer again.\"";
                    note="Eydis tests the balance, then grins. ‘There’s my right hand.’   Kin +2"; break;
                case 1:
                    flag="smith"; next=2; reward="; quest winter_forge active \"Find the hammer near the duelling ground.\"";
                    note=Spring?"Look by the chopping block east of the pen.":"Eydis left her hammer by the duelling ground. Look for a chopping block."; break;
                case 2:
                    flag="hammer"; next=1; note="Eydis’s hammer. Take it back to the forge."; break;
                case 3:
                    flag="watch"; next=4; reward="; quest winter_watch active \"Light the beacon south of the gate.\"";
                    note=Spring?"‘The river mist has swallowed the road. Light the south beacon.’":"‘A family is still out in the snow. Light the south beacon so they can find the gate.’"; break;
                case 4:
                    flag="beacon_done"; next=-1; reward="; kin +2; quest winter_watch done \"The south road is lit.\"";
                    note="A horn answers from the trees. The travellers have seen the light.   Kin +2"; break;
                case 5:
                    flag="purse"; next=6; reward="; quest winter_gift active \"Carry the offering north to the grove.\"";
                    note="Three coins and a scrap of wool. ‘For those who never came home.’ Take them to the grove."; break;
                default:
                    flag="gift_done"; next=-1; reward="; name +2; quest winter_gift done \"Silver left at the oath stone.\"";
                    note="Three coins rest beneath the home rune.   Name +2"; break;
            }
            _story.Apply(Effects.Parse("set winter_"+flag+reward));
            _selected=next;
            Refresh();
            Services.Events.Raise(new CheckpointReached(Spring?"ch03_cp_spring":"ch01_cp_winter"));
            Services.Events.Raise(new ObjectiveNote(note));
        }

        Vector3 Player=>Yule.Input.transform.position;
        Vector3 Destination=>_selected==-2?_pin:_places[_selected].position;
        static float Dist(Vector3 a,Vector3 b)=>Vector2.Distance(new Vector2(a.x,a.z),new Vector2(b.x,b.z));
        static readonly SteadingRoute WinterPaths=new(false), SpringPaths=new(true);
        static SteadingRoute Routes(bool spring)=>spring?SpringPaths:WinterPaths;
        public static Vector3 Guide(Vector3 p,Vector3 end,bool spring=false)=>Routes(spring).Next(p,end,out _);

        static float Scale=>Mathf.Min(Screen.width/1100f,Screen.height/780f);
        static Vector2 Offset=>new Vector2(Screen.width-1100*Scale,Screen.height-780*Scale)*.5f;
        static Vector2 Map(Vector3 at)=>new Vector2(298+at.x*2,420-at.z*2);
        static Rect PinArea(bool spring)=>new Rect(94,28,spring?303:408,706);
        public static Vector3 PinAt(Vector2 p,bool spring)
        {
            var area=PinArea(spring);
            return new Vector3((Mathf.Clamp(p.x,area.xMin,area.xMax)-298)/2,0,
                (420-Mathf.Clamp(p.y,area.yMin,area.yMax))/2);
        }
        int Tasks=>Spring?5:4;
        Rect Row(int i)=>new Rect(578,184+i*(Spring?84:96),468,Spring?78:83);
        int RowTarget(int i)=>Target(i==0?0:i*2-1);
        Vector2 Badge(int id)
        {
            var at=Map(_places[id].position);
            // The ring and the departure point are less than six map pixels apart.
            if(id==7) at.x+=15;
            if(Spring && id==0 && _places[0]==SpringLanding) at.x-=15;
            if(id==0 && _places[0]==Yule.Jarl) at.x+=25;
            if(id==5) at.x-=18;
            if(id==3) at.x-=21;
            return at;
        }
        void Choose(int id)
        {
            if(id==-2) _pin=Routes(Spring).Clear(_pin);
            _selected=id;
            _confirm=false;
            Close();
        }
        void Close()
        {
            if(!_open) return;
            _open=false;
            _preview=null;
            _closed=Time.frameCount;
            Time.timeScale=_oldTime;
            if(_modes.Current==GameMode.Menu) _modes.Pop(GameMode.Menu);
        }
        void OnDisable()=>Close();
        public void End()
        {
            Close();
            if(_marker) Destroy(_marker.gameObject);
            _beat=null;
        }

        static Vector2 MapPointer(Vector2 p)=> (new Vector2(p.x,Screen.height-p.y)-Offset)/Scale;

        int TaskAt(Vector2 p)
        {
            for(int i=0;i<Tasks;i++)
            {
                int id=RowTarget(i);
                if(!Done(id) && (Row(i).Contains(p) || Vector2.Distance(p,Badge(id))<12)) return i;
            }
            return Row(Tasks).Contains(p)?Tasks:-1;
        }

        public void HoverMap(Vector2 p)
        {
            if(!_open) return;
            int row=TaskAt(MapPointer(p));
            if(row<0) return;
            _preview=null;
            _browsing=true;
            _focus=row;
        }

        public void ClickMap(Vector2 p)
        {
            if(!_open) return;
            p=MapPointer(p);
            int row=TaskAt(p);
            if(row>=0)
            {
                _focus=row;
                Choose(row==Tasks?-1:RowTarget(row));
                return;
            }
            if(PinArea(Spring).Contains(p))
            {
                _pin=PinAt(p,Spring);
                Choose(-2);
            }
        }

        void LateUpdate()
        {
            if(_beat==null) return;
            var menu=Yule.Input.Actions.FindActionMap("Menu");
            var pad=Gamepad.current;
            var mapAction=Yule.Input.Actions.FindAction("Gameplay/Map");
            bool map=mapAction.WasPressedThisFrame() || (_open && System.Linq.Enumerable.Any(mapAction.controls,c=>c is UnityEngine.InputSystem.Controls.ButtonControl b && b.wasPressedThisFrame));
            if(_open)
            {
                if(map || menu["Cancel"].WasPressedThisFrame()) {Close(); return;}
                bool up=menu["MapUp"].WasPressedThisFrame();
                bool down=menu["MapDown"].WasPressedThisFrame();
                var move=menu["Navigate"].ReadValue<Vector2>();
                if(pad!=null && pad.rightStick.ReadValue().sqrMagnitude>.1f)move=pad.rightStick.ReadValue();
                if(up || down)
                {
                    _preview=null;
                    _browsing=true;
                    do _focus=(_focus+(up?Tasks:1))%(Tasks+1);
                    while(_focus<Tasks && Done(RowTarget(_focus)));
                }
                else if(!menu["MapUp"].IsPressed() && !menu["MapDown"].IsPressed() && move.sqrMagnitude>.04f)
                {
                    var p=Map(_preview ?? (_selected==-2?_pin:Player));
                    move.y=-move.y;
                    _preview=PinAt(p+Vector2.ClampMagnitude(move,1)*220*Mathf.Min(.05f,Time.unscaledDeltaTime),Spring);
                }
                else if(Mouse.current is Mouse mouse && mouse.delta.ReadValue().sqrMagnitude>0)
                    HoverMap(mouse.position.ReadValue());
                if(menu["Submit"].WasPressedThisFrame())
                {
                    if(_preview.HasValue) { _pin=_preview.Value; Choose(-2); }
                    else if(_focus==Tasks || !Done(RowTarget(_focus))) Choose(_focus==Tasks?-1:RowTarget(_focus));
                    return;
                }
                if(Mouse.current?.leftButton.wasPressedThisFrame==true) ClickMap(Mouse.current.position.ReadValue());
                return;
            }
            if(_modes.Current!=GameMode.Explore || Time.frameCount==_closed) return;
            if(map)
            {
                for(int i=0;i<Tasks;i++)
                    if(RowTarget(i)==_selected) _focus=i;
                _browsing=false;
                if(_focus<Tasks && Done(RowTarget(_focus))) _focus=Tasks;
                _oldTime=Time.timeScale;
                menu.Enable();
                _modes.Push(GameMode.Menu);
                Time.timeScale=0;
                _open=true;
                return;
            }
            if(Mathf.Abs(Player.x)>103 || Player.z>197 || Player.z< -157 || Player.y< -2)
                Yule.Mission.Warp(new Vector3(Mathf.Clamp(Player.x,-99,99),.1f,Mathf.Clamp(Player.z,-153,193)),Yule.Input.transform.rotation);
            _near=-1;
            for(int i=0;i<Tasks;i++)
            {
                int id=RowTarget(i);
                if(id!=7 && !Done(id) && Dist(Player,_places[id].position)<2.45f) { _near=id;break; }
            }
            // At the quay the ring and the chapter exit overlap. Respect a tracked
            // ring until the player steps out of its pickup radius.
            if(Spring && Dist(Player,Departure.position)<1.6f && !(_near==0 && _selected==0)) _near=7;
            if(_near!=(Spring?7:0)) _confirm=false;
            if(!Wolf.Session.SessionFlow.Visiting && _near>=0 && Yule.Input.InteractPressed) { Use(_near); return; }
            string hint=mapAction.GetBindingDisplayString();
            string text="Free roam    /    "+hint+"  Map";
            if(Wolf.Session.SessionFlow.Visiting)text="Visiting • Journal to return";
            _beat.Marker=null;
            if(_selected!=-1)
            {
                Vector3 goal=Destination;
                _marker.position=Routes(Spring).Next(Player,goal,out float metres)+Vector3.up*1.35f;
                // A pin just across a wall can still be a long walk away.
                if(_selected==-2 && metres<2.5f)
                {
                    Services.Events.Raise(new ObjectiveNote("You reached your waypoint."));
                    _selected=-1;
                }
                else
                {
                    _beat.Marker=_marker;
                    text+="\n"+(_selected<0?"Waypoint":_names[_selected])+"   "+Mathf.RoundToInt(metres)+" m";
                }
            }
            if(_near>=0 && !Wolf.Session.SessionFlow.Visiting)
                text+="\nInteract   "+(_confirm?"Confirm departure • walk away to stay":TaskName(_near));
            _beat.Objective=text;
        }

        static void Fill(Rect r,Color c)
        {
            GUI.color=c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        static void Line(Vector2 a,Vector2 b,float width,Color c)
        {
            var old=GUI.matrix;
            // Rotate in map space, then apply the same scale and letterbox as the pins.
            float angle=Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg;
            GUI.matrix=old*Matrix4x4.TRS(a,Quaternion.Euler(0,0,angle),Vector3.one);
            Fill(new Rect(0,-width*.5f,Vector2.Distance(a,b),width),c);
            GUI.matrix=old;
        }

        int WalkDistance(Vector3 to)
        {
            Routes(Spring).Next(Player,to,out float metres);
            return Mathf.RoundToInt(metres);
        }

        void OnGUI()
        {
            if(_beat==null || Event.current.type!=EventType.Repaint) return;
            if(!_open)
            {
                if(_modes.Current!=GameMode.Explore || !_beat.Marker || !Camera.main) return;
                var d=_marker.position-Player;
                var look=Camera.main.transform.forward;
                float angle=Vector3.SignedAngle(new Vector3(look.x,0,look.z),new Vector3(d.x,0,d.z),Vector3.up);
                var centre=new Vector2(Screen.width*.5f,Screen.height*.085f);
                float radius=26*Scale;
                Fill(new Rect(centre.x-radius,centre.y-radius,radius*2,radius*2),new Color(.05f,.08f,.08f,.84f));
                Vector2 axis=new Vector2(Mathf.Sin(angle*Mathf.Deg2Rad),-Mathf.Cos(angle*Mathf.Deg2Rad))*radius*.68f;
                var tip=centre+axis;
                Line(centre-axis*.75f,tip,3*Scale,_gold);
                foreach(int sign in new[]{-1,1})
                    Line(tip,centre+axis*.35f+sign*new Vector2(-axis.y,axis.x)*.55f,3*Scale,_gold);
                return;
            }
            Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.022f,.035f,.05f,.97f));
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(Offset,Quaternion.identity,Vector3.one*Scale);
            var style=new GUIStyle(GUI.skin.label);
            void Text(float x,float y,string label,int size,Color color)
            {
                style.fontSize=size;
                style.normal.textColor=color;
                GUI.Label(new Rect(x,y,510,size+12),label,style);
            }
            Color ink=new Color(.075f,.14f,.15f);
            GUI.DrawTexture(new Rect(88,20,420,720),_atlas,ScaleMode.StretchToFill);
            Text(120,28,"N",18,ink);
            Text(287,94,"Grove",16,ink);
            Text(315,333,"Hall",16,ink);
            Text(181,389,"Forge",16,ink);
            Text(357,427,Spring?"Pen":"Duel",14,ink);
            if(Spring) Text(396,506,"Quay",15,ink);
            Text(307,646,"South road",15,ink);
            Text(109,694,"0            50 m",14,ink);
            Fill(new Rect(110,718,100,3),ink);
            Text(578,48,Spring?"SPRING    /    883":"WINTER    /    882",17,_gold);
            Text(576,80,"Sigtrygg’s steading",36,Color.white);
            int shown=_browsing ? (_focus<Tasks?RowTarget(_focus):-1) : _selected;
            Text(578,140,_preview.HasValue
                ?"Waypoint preview    /    "+WalkDistance(_preview.Value)+" m    /    Enter or A to set"
                :_browsing && shown==-1?"Clear the route with Enter or A. Quest progress is kept."
                :_browsing && shown!=_selected?"Route preview    /    Enter or A to track this task"
                :shown==-2?"Waypoint    /    "+WalkDistance(_pin)+" m    /    Click the map to move it"
                :"Choose a task or click the map to set a waypoint.",18,_blue);
            if(_preview.HasValue || shown!=-1)
            {
                var goal=_preview.HasValue?Routes(Spring).Clear(_preview.Value):shown==-2?_pin:_places[shown].position;
                var at=Player;
                for(int leg=0;leg<16 && Dist(at,goal)>.01f;leg++)
                {
                    var next=Guide(at,goal,Spring);
                    Line(Map(at),Map(next),5,new Color(.96f,.86f,.65f,.87f));
                    Line(Map(at),Map(next),2.5f,new Color(.54f,.18f,.085f));
                    at=next;
                }
                Vector2 c=Map(goal);
                Fill(new Rect(c.x-6,c.y-6,12,12),ink);
                Fill(new Rect(c.x-4,c.y-4,8,8),new Color(.94f,.29f,.12f));
            }
            for(int i=0;i<=Tasks;i++)
            {
                Rect r=Row(i);
                Fill(r,!_preview.HasValue && i==_focus?new Color(.17f,.24f,.24f):new Color(.085f,.115f,.13f));
                if(i==Tasks) { Text(602,r.y+23,"Clear waypoint",20,Color.white); continue; }
                int id=RowTarget(i);
                if(!Done(id))
                {
                    var p=Badge(id);
                    var at=Map(_places[id].position);
                    if(at!=p) Line(at,p,2,ink);
                    if(shown==id && !_preview.HasValue)
                    {
                        Fill(new Rect(p.x-12,p.y-12,24,24),_gold);
                        Fill(new Rect(r.x,r.y,4,r.height),_gold);
                    }
                    Fill(new Rect(p.x-10,p.y-10,20,20),ink);
                    Text(p.x-6,p.y-13,(i+1).ToString(),16,_gold);
                }
                Text(598,r.y+8,(i+1)+"    "+_names[id],21,id==(Spring?7:0)?_gold:Color.white);
                Text(638,r.y+41,Done(id)?"Completed":TaskName(id)+"    "+WalkDistance(_places[id].position)+" m",16,_blue);
            }
            Vector2 you=Map(Player);
            Fill(new Rect(you.x-6,you.y-6,12,12),ink);
            Fill(new Rect(you.x-4,you.y-4,8,8),_blue);
            Vector3 f=Yule.Input.transform.forward;
            Line(you,you+new Vector2(f.x,-f.z)*17,3,_blue);
            if(_preview.HasValue)
            {
                var cursor=Map(_preview.Value);
                foreach(var axis in new[]{Vector2.up,Vector2.down,Vector2.left,Vector2.right})
                {
                    Line(cursor+axis*7,cursor+axis*16,6,ink);
                    Line(cursor+axis*7,cursor+axis*16,3,_gold);
                }
            }
            Text(578,696,"WASD or right stick • move pin     /     Up or down • tasks",16,_blue);
            Text(578,724,"Blue • Ulfr     /     M or View • close     /     Enter or A • set",16,_blue);
            GUI.matrix=old;
        }
    }
}
