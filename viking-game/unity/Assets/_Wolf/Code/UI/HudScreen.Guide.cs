using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wolf.AI;
using Wolf.Core;
using Wolf.Combat;
using Wolf.Settings;
using Wolf.World;

namespace Wolf.UI
{
    public sealed partial class HudScreen
    {
        Combatant listening;
        LockOnService targeting;
        float struckUntil,brightUntil,refreshAt;
        Vector3 source,centre;
        Vector3? destination,pin;
        bool guideLive;
        GameSettings.GameplaySection opts;
        readonly List<Vector3> route=new();
        readonly List<Interactable> objects=new();
        const int N=31,Middle=N*N/2;
        const float Step=1.5f;
        readonly int[] parent=new int[N*N],queue=new int[N*N];
        Texture2D terrain;
        readonly Color32[] cells=new Color32[N*N];
        const float Degree=2.7f,Reach=N*Step/1.12f; // panel pixels a degree of turn; metres across the little map
        static readonly string[] Directions={"N","NE","E","SE","S","SW","W","NW"};
        // shortcut: names for the duels Act 1 has; give EnemyArchetype a Title when Act 2 adds more.
        static readonly Dictionary<string,string> Bosses=new(){{"bjarki","Bjarki"},{"grim","Grim"},{"eydis","Eydis"},{"frank","The Frank"},{"waldric","Waldric"}};
        VisualElement _compass,_goal,_map,_ground,_terrain,_dots,_player,_hurt,_lock,_foe,_foeHealth,_foeGhost,_foeGuard,_boss,_bossHealth,_bossGhost,_bossGuard,_highlights;
        Label _place,_bossName;
        readonly VisualElement[] _bars=new VisualElement[2],_marks=new VisualElement[24];
        readonly List<VisualElement> _dotPool=new(),_studs=new();
        int _used;
        float _shownYaw=float.NaN;
        Combatant _shownFoe,_bossFoe;
        EnemyBrain _foeBrain,_bossBrain;
        public static IEnumerable<(string title,Vector3 point)> Places(string beat)
        {
            if(beat=="ch04_roam")
            {
                yield return ("Camp",new Vector3(0,0,-18));
                yield return ("Market",new Vector3(20,0,-4));
                yield return ("North ship",new Vector3(27,0,10));
            }
            if(beat is "ch06_roam" or "ch07_roam")
            {
                yield return ("King’s hall",new Vector3(0,0,15));
                yield return ("Stables",new Vector3(1,0,-22));
                yield return ("Minster",new Vector3(23,0,3));
                yield return ("Infirmary",new Vector3(-18,0,-22));
                yield return ("City gate",new Vector3(0,0,-85));
            }
            if(beat=="ch10_bank")
            {
                yield return ("Wounded",new Vector3(395,0,102));
                yield return ("Jetty",new Vector3(399,0,112));
            }
            if(beat is "ch11_roam" or "ch12_roam")
            {
                yield return ("Council",new Vector3(618,0,303));
                yield return ("Peat fire",new Vector3(612,0,291));
                yield return ("Landing",new Vector3(613,0,312));
            }
        }
        public void Track(Vector3? point){pin=point;refreshAt=0;brightUntil=Time.time+5;}
        void OnBlow(Combatant attacker,HitResult result)
        {
            if(!attacker || result.Damage<=0)return;
            source=attacker.transform.position;
            struckUntil=Time.time+1.4f;
        }
        void UpdateGuide(bool playing,Camera cam,Interactable focus,Vector3? target,Wolf.Stealth.StealthDirector watch)
        {
            if(!Services.TryGet(out SettingsService settings) || !Services.TryGet(out GameModeService modesNow))return;
            opts=settings.Current.Gameplay;
            guideLive=playing && cam && Director && Director.Player;
            if(listening!=_fighter)
            {
                if(listening)listening.Hit-=OnBlow;
                listening=_fighter;
                targeting=listening?listening.GetComponent<LockOnService>():null;
                if(listening)listening.Hit+=OnBlow;
            }
            bool active=!playing || focus || _noteLeft>0 || _savedLeft>0 || Time.time<struckUntil ||
                modesNow.Current!=GameMode.Explore ||
                (_travel && _travel.SprintShare<.99f) || (_fighter && _fighter.Health<CombatTables.MaxHealth) ||
                (_objectiveTrack!=null && Director && Director.Current && Director.Current.Progress>0);
            if(active || !opts.FadeHud)brightUntil=Time.time+4;
            float alpha=Mathf.Lerp(.3f,1,Mathf.Clamp01(brightUntil-Time.time+1));
            if(_objectiveBox!=null)_objectiveBox.style.opacity=alpha;
            if(_vitals!=null)_vitals.style.opacity=alpha*opts.HudOpacity*.01f;
            _compass.style.opacity=alpha;
            Guide(modesNow,cam);
            UpdateBoards(modesNow);
            Teach(settings,modesNow,watch);
            // a player who can't hear an attack from behind or the side is shown where it comes from
            if(guideLive && settings.Current.Audio.VisualCues && _striker)
            {
                float round=Bearing(cam,Director.Player.position,_striker.transform.position);
                if(Mathf.Abs(round)>60)PointTo(_arrow[0],round,new Color(1f,.42f,.32f));
            }
            _map.style.opacity=alpha*opts.MapOpacity*.01f;
            if(!guideLive)return;
            var at=Director.Player.position;
            if(pin.HasValue && ((pin.Value-at).sqrMagnitude<5 || !Director.Current || !Wolf.Session.SessionFlow.IsHub(Director.Current.BeatId)))pin=null;
            destination=pin??target;
            if(Time.time<refreshAt && (centre-at).sqrMagnitude<9)return;
            refreshAt=Time.time+.65f;
            objects.Clear();
            if(Interaction && Services.TryGet(out StoryService story))
                foreach(var it in Interaction.Nearby)
                    if(it && it.isActiveAndEnabled && it.Usable(story.State) && (it.transform.position-at).sqrMagnitude<625)objects.Add(it);
            if(opts.Minimap || opts.Signposting==Signposting.Guided)Survey(at);
        }

        Vector3 Point(int i)=>centre+new Vector3(i%N-N/2,0,i/N-N/2)*Step;
        // Local walkable ground. For a distant goal, route to the closest reachable edge of this patch.
        void Survey(Vector3 at)
        {
            centre=at;
            if(!terrain){terrain=new Texture2D(N,N,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};_terrain.style.backgroundImage=terrain;}
            System.Array.Fill(parent,-1);
            System.Array.Fill(cells,new Color32(38,33,27,255));
            int tail=1,best=Middle;
            float closest=float.PositiveInfinity;
            queue[0]=Middle;parent[Middle]=Middle;
            for(int head=0;head<tail;head++)
            {
                int i=queue[head];
                var p=Point(i);
                cells[i]=new Color32(132,114,84,255);
                if(destination.HasValue)
                {
                    float d=(destination.Value-p).sqrMagnitude;
                    if(d<closest){best=i;closest=d;}
                }
                if(i%N>0)Try(i,i-1);
                if(i%N<N-1)Try(i,i+1);
                if(i>=N)Try(i,i-N);
                if(i<N*N-N)Try(i,i+N);
            }
            void Try(int from,int i)
            {
                if(parent[i]!=-1)return;
                var p=Point(i);
                if(!Physics.Raycast(p+Vector3.up*1.1f,Vector3.down,out var surface,2.4f,~0,QueryTriggerInteraction.Ignore) ||
                    surface.normal.y<.65f || Physics.CheckCapsule(surface.point+Vector3.up*.43f,surface.point+Vector3.up*1.47f,.31f,~0,QueryTriggerInteraction.Ignore))
                {parent[i]=-2;return;}
                if(from!=Middle && Physics.Linecast(Point(from)+Vector3.up,p+Vector3.up,~0,QueryTriggerInteraction.Ignore))return;
                parent[i]=from;queue[tail++]=i;
            }
            route.Clear();
            for(int i=best;i!=Middle;i=parent[i])route.Add(Point(i));
            terrain.SetPixels32(cells);terrain.Apply(false);
        }
        void OnDestroy(){if(terrain)Destroy(terrain);}

        void SetupGuide()
        {
            _compass=_root.Q("compass");_goal=_root.Q("compass-goal");_place=_root.Q<Label>("compass-place");
            _map=_root.Q("map");_ground=_root.Q("map-ground");_terrain=_root.Q("map-terrain");_dots=_root.Q("map-dots");_player=_root.Q("map-player");
            _hurt=_root.Q("hurt");_lock=_root.Q("lock");_highlights=_root.Q("highlights");
            _foe=_root.Q("foe");_foeHealth=_root.Q("foe-health");_foeGhost=_root.Q("foe-ghost");_foeGuard=_root.Q("foe-guard");
            _boss=_root.Q("boss");_bossHealth=_root.Q("boss-health");_bossGhost=_root.Q("boss-ghost");_bossGuard=_root.Q("boss-guard");_bossName=_root.Q<Label>("boss-name");
            _bars[0]=_root.Q("bar-top");_bars[1]=_root.Q("bar-bottom");
            var strip=_root.Q("compass-strip");
            // the HUD may be switched off and on again over the same tree
            foreach(var old in _marks)old?.RemoveFromHierarchy();
            _dots.Clear();_highlights.Clear();
            for(int i=0;i<_marks.Length;i++)
            {
                // a letter every 45 degrees, a tick at each 15 between
                VisualElement mark=i%3==0?new Label(Directions[i/3]):new VisualElement();
                mark.pickingMode=PickingMode.Ignore;
                mark.AddToClassList(i%3==0?"hud-compass__letter":"hud-compass__tick");
                if(i%6==0)mark.AddToClassList("hud-compass__letter--main");
                strip.Insert(0,mark);
                _marks[i]=mark;
            }
            _root.Q("trail").Clear();
            _dotPool.Clear();_studs.Clear();_steps.Clear();
            _shownYaw=float.NaN;
            if(terrain)_terrain.style.backgroundImage=terrain;
        }

        static void Move(VisualElement e,float x,float y)=>e.style.translate=new Translate(x,y);

        /// <summary>The next spare element of a pool, wearing just this class.</summary>
        static VisualElement Spare(List<VisualElement> pool,VisualElement parent,ref int used,string kind,string style)
        {
            if(used==pool.Count)
            {
                var made=new VisualElement{pickingMode=PickingMode.Ignore};
                made.AddToClassList(kind);
                parent.Add(made);
                pool.Add(made);
            }
            var e=pool[used++];
            if(!ReferenceEquals(e.userData,style))
            {
                if(e.userData is string old)e.RemoveFromClassList(old);
                if(style!=null)e.AddToClassList(style);
                e.userData=style;
            }
            Show(e,true);
            return e;
        }
        void Dot(Vector3 from,Vector3 at,float pix,float edge,string style)
        {
            var p=Vector2.ClampMagnitude(new Vector2(at.x-from.x,from.z-at.z)*pix,edge);
            Move(Spare(_dotPool,_dots,ref _used,"hud-dot",style),p.x,p.y);
        }

        void Guide(GameModeService modes,Camera cam)
        {
            bool film=modes.Current==GameMode.Cutscene && opts.Letterbox;
            foreach(var bar in _bars)bar.EnableInClassList("hud-letterbox--on",film);
            bool on=guideLive && modes.Current!=GameMode.Menu;
            Vector3 at=on?Director.Player.position:default;
            float yaw=on?cam.transform.eulerAngles.y:0;
            float Angle(Vector3 point)=>Mathf.DeltaAngle(yaw,Mathf.Atan2(point.x-at.x,point.z-at.z)*Mathf.Rad2Deg);

            bool compass=on && opts.ShowCompass;
            Show(_compass,compass);
            if(compass)
            {
                if(!(Mathf.Abs(_shownYaw-yaw)<.03f))
                {
                    _shownYaw=yaw;
                    for(int i=0;i<_marks.Length;i++)
                    {
                        float d=Mathf.DeltaAngle(yaw,15*i);
                        Move(_marks[i],Mathf.Clamp(d,-105,105)*Degree,0); // past the ends: clipped by the strip
                        _marks[i].style.opacity=Mathf.Clamp01((90-Mathf.Abs(d))/30);
                    }
                }
                Show(_goal,destination.HasValue);
                if(destination.HasValue)Move(_goal,Mathf.Clamp(Angle(destination.Value),-86,86)*Degree,0);
                string name=null;
                if(Director.Current)
                {
                    float closest=70;
                    foreach(var place in PlacesHere())
                    {
                        float angle=Mathf.Abs(Angle(place.point));
                        if(angle>=closest || (place.point-at).sqrMagnitude>85*85)continue;
                        closest=angle;name=place.title;
                    }
                }
                Show(_place,name!=null);
                if(name!=null)Set(_place,name);
            }

            bool map=on && opts.Minimap && terrain;
            Show(_map,map);
            if(map)Map(modes,at,yaw);
            Marks(on,cam,at);
            Trail(on && opts.Signposting==Signposting.Guided && destination.HasValue,cam);
            Foe(on,cam);

            float struck=struckUntil-Time.time;
            bool hurt=on && opts.DamageDirection && struck>0;
            Show(_hurt,hurt);
            if(hurt)
            {
                float a=Angle(source)*Mathf.Deg2Rad;
                var mid=_root.layout.size*.5f;
                float out_=mid.y*.42f;
                Move(_hurt,mid.x+Mathf.Sin(a)*out_,mid.y-Mathf.Cos(a)*out_);
                _hurt.style.rotate=new Rotate(a*Mathf.Rad2Deg);
                _hurt.style.opacity=Mathf.Clamp01(struck*1.6f);
            }
        }

        // The beat's places, worked out once for each beat.
        readonly List<(string title,Vector3 point)> _here=new();
        string _hereBeat;
        List<(string title,Vector3 point)> PlacesHere()
        {
            string beat=Director.Current?Director.Current.BeatId:"";
            if(beat!=_hereBeat){_hereBeat=beat;_here.Clear();_here.AddRange(Places(beat));}
            return _here;
        }

        void Map(GameModeService modes,Vector3 at,float yaw)
        {
            float size=opts.MapSize,pix=size/Reach,edge=size*.46f;
            if(_ground.style.width.value.value!=size)
            {
                _ground.style.width=_ground.style.height=size;
                _map.style.width=_map.style.height=size/.845f; // the ring's inner edge, ui_art.py
            }
            Move(_terrain,(centre.x-at.x)*pix,(at.z-centre.z)*pix);
            // north is up, as on the compass rose; the texture's rows run south to north
            _terrain.style.scale=new Scale(new Vector2(1.12f,1.12f));
            _player.style.rotate=new Rotate(yaw);
            _used=0;
            if(destination.HasValue)
            {
                if(opts.Signposting!=Signposting.Minimal)foreach(var step in route)Dot(at,step,pix,edge,"hud-dot--path");
                Dot(at,destination.Value,pix,edge,"hud-dot--goal");
            }
            foreach(var place in PlacesHere())
                if((place.point-at).sqrMagnitude<500)Dot(at,place.point,pix,edge,"hud-dot--place");
            foreach(var it in objects)if(it)Dot(at,it.transform.position,pix,edge,"hud-dot--thing");
            if(modes.Current==GameMode.Combat && Services.TryGet(out CombatRoster roster))
                foreach(var enemy in roster.All)
                    if(enemy && enemy.Team==Team.Enemy && !enemy.IsDead && (enemy.transform.position-at).sqrMagnitude<490)
                        Dot(at,enemy.transform.position,pix,edge,"hud-dot--foe");
            for(int i=_used;i<_dotPool.Count;i++)Show(_dotPool[i],false);
        }

        /// <summary>A stud over each usable thing near by that the player can see.</summary>
        void Marks(bool on,Camera cam,Vector3 at)
        {
            int used=0;
            if(on && opts.Highlights)
                foreach(var it in objects)
                {
                    if(!it || !Interaction || it==Interaction.Focus || (it.PromptPoint-at).sqrMagnitude>81)continue;
                    if(Physics.Linecast(cam.transform.position,it.PromptPoint,out var hit,~0,QueryTriggerInteraction.Ignore) &&
                        !hit.transform.IsChildOf(it.transform) && !hit.transform.IsChildOf(Director.Player))continue;
                    if(OnScreen(cam,it.PromptPoint,out var p))Move(Spare(_studs,_highlights,ref used,"hud-highlight",null),p.x,p.y);
                }
            for(int i=used;i<_studs.Count;i++)Show(_studs[i],false);
        }

        readonly List<VisualElement> _steps=new();
        /// <summary>Guided signposting: a stud every few steps along the way, out to some fifteen metres.</summary>
        void Trail(bool on,Camera cam)
        {
            int used=0;
            // the route runs from the far end back to the player. shortcut: level ground is assumed, raycast each step if a hill hides them
            if(on)for(int i=route.Count-2;i>=0 && used<6;i-=2)
            {
                var step=route[i]+Vector3.up*.12f;
                if(!OnScreen(cam,step,out var p) || Physics.Linecast(cam.transform.position,step+Vector3.up*.3f,~0,QueryTriggerInteraction.Ignore))continue;
                Move(Spare(_steps,_root.Q("trail"),ref used,"hud-step",null),p.x,p.y);
            }
            for(int i=used;i<_steps.Count;i++)Show(_steps[i],false);
        }

        bool OnScreen(Camera cam,Vector3 world,out Vector2 p)
        {
            var v=cam.WorldToViewportPoint(world);
            p=new Vector2(v.x*_root.layout.width,(1-v.y)*_root.layout.height);
            return v.z>0 && v.x is >0 and <1 && v.y is >0 and <1;
        }

        /// <summary>The foe in front: a bar over its head, or across the top for a named one, and the ring when locked on.</summary>
        void Foe(bool on,Camera cam)
        {
            var target=on && targeting?targeting.Target:null;
            if(target && target.IsDead)target=null;
            bool locked=target && target==targeting.Hard && target.LockPoint && OnScreen(cam,target.LockPoint.position,out var at) && Placed(_lock,at);
            Show(_lock,locked);

            // A named foe keeps its bar through the whole fight, faced or not.
            Combatant boss=null;
            if(on && _fighter && Services.TryGet(out CombatRoster roster) && Services.Get<GameModeService>().Current==GameMode.Combat)
            {
                if(_bossFoe && !_bossFoe.IsDead && _bossFoe.isActiveAndEnabled && _fighter.IsHostileTo(_bossFoe))boss=_bossFoe;
                else if(Time.time>=_bossAt)
                {
                    _bossAt=Time.time+.5f;
                    foreach(var c in roster.All)
                        if(c && !c.IsDead && _fighter.IsHostileTo(c) && c.TryGetComponent(out EnemyBrain brain) && brain.Archetype && Bosses.TryGetValue(brain.Archetype.Id,out string title))
                        {
                            boss=_bossFoe=c;_bossBrain=brain;
                            Set(_bossName,title);
                            break;
                        }
                }
            }
            Show(_boss,boss && !DialogueScreen.DateShowing);
            if(boss)Bars(boss,_bossBrain,_bossHealth,_bossGhost,_bossGuard);

            bool bar=target && target!=boss && target.LockPoint && OnScreen(cam,target.LockPoint.position+Vector3.up*.75f,out var head) && Placed(_foe,head);
            Show(_foe,bar);
            if(!bar)return;
            if(target!=_shownFoe)
            {
                _shownFoe=target;
                target.TryGetComponent(out _foeBrain);
            }
            Bars(target,_foeBrain,_foeHealth,_foeGhost,_foeGuard);
        }
        float _bossAt;
        static bool Placed(VisualElement e,Vector2 at){Move(e,at.x,at.y);return true;}
        static void Bars(Combatant who,EnemyBrain brain,VisualElement health,VisualElement ghost,VisualElement guard)
        {
            float most=brain && brain.Archetype?brain.Archetype.Health:CombatTables.MaxHealth;
            Fill(health,who.Health,most);
            Fill(ghost,who.Health,most);
            Fill(guard,who.ShieldUp?who.ShieldIntegrity:who.Stamina.Share,who.ShieldUp?who.ShieldMax:1);
        }
    }
}
