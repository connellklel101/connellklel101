using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
        readonly Color gold=new(.98f,.76f,.38f),teal=new(.5f,.94f,.86f);
        GUIStyle guideText;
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
        void UpdateGuide(bool playing,Camera cam,Interactable focus,Vector3? target)
        {
            if(!Services.TryGet(out SettingsService settings))return;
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
                Services.Get<GameModeService>().Current!=GameMode.Explore ||
                (_travel && _travel.SprintShare<.99f) || (_fighter && _fighter.Health<CombatTables.MaxHealth) ||
                (_objectiveTrack!=null && Director && Director.Current && Director.Current.Progress>0);
            if(active || !opts.FadeHud)brightUntil=Time.time+4;
            float alpha=Mathf.Lerp(.3f,1,Mathf.Clamp01(brightUntil-Time.time+1));
            if(_objectiveBox!=null)_objectiveBox.style.opacity=alpha;
            if(_vitals!=null)_vitals.style.opacity=alpha*opts.HudOpacity*.01f;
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
            if(opts.Minimap)Survey(at);
        }

        Vector3 Point(int i)=>centre+new Vector3(i%N-N/2,0,i/N-N/2)*Step;
        // Local walkable ground. For a distant goal, route to the closest reachable edge of this patch.
        void Survey(Vector3 at)
        {
            centre=at;
            if(!terrain)terrain=new Texture2D(N,N,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            System.Array.Fill(parent,-1);
            System.Array.Fill(cells,new Color32(22,26,28,255));
            int tail=1,best=Middle;
            float closest=float.PositiveInfinity;
            queue[0]=Middle;parent[Middle]=Middle;
            for(int head=0;head<tail;head++)
            {
                int i=queue[head];
                var p=Point(i);
                cells[i]=new Color32(55,71,68,255);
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
        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint || opts==null || !Services.TryGet(out GameModeService modes))return;
            var old=GUI.color;
            var matrix=GUI.matrix;
            float scale=Mathf.Clamp(Screen.height/1080f,.65f,2.5f);
            float w=Screen.width/scale,h=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            try
            {
                if(modes.Current==GameMode.Cutscene)
                {
                    if(opts.Letterbox){Box(0,0,w,52,Color.black);Box(0,h-52,w,52,Color.black);}
                    return;
                }
                if(!guideLive || modes.Current==GameMode.Menu || !Director || !Director.Player || !Camera.main)return;
                var cam=Camera.main;
                Vector3 player=Director.Player.position;
                float yaw=cam.transform.eulerAngles.y;
                guideText??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=18,fontStyle=FontStyle.Bold};
                if(opts.ShowCompass)
                {
                    Box(w/2-184,20,368,34,new Color(.04f,.06f,.07f,.69f));
                    for(int j=0;j<8;j++)
                    {
                        float d=Mathf.DeltaAngle(yaw,45*j);
                        if(Mathf.Abs(d)<78)Text(w/2+d*2,37,directions[j],Color.white);
                    }
                    if(destination.HasValue)Box(w/2+Mathf.Clamp(Angle(destination.Value),-87,87)*2-4,46,8,8,gold);
                    Box(w/2-1,18,2,8,gold);
                    if(Director.Current)
                    {
                        float closest=70;
                        string name=null;
                        foreach(var place in Places(Director.Current.BeatId))
                        {
                            float angle=Mathf.Abs(Angle(place.point));
                            if(angle>=closest || Vector3.Distance(place.point,player)>85)continue;
                            closest=angle;name=place.title;
                        }
                        if(name!=null){GUI.color=teal;GUI.Label(new Rect(w/2-125,55,250,24),name,guideText);}
                    }
                }
                float Angle(Vector3 point)=>Mathf.DeltaAngle(yaw,Mathf.Atan2(point.x-player.x,point.z-player.z)*Mathf.Rad2Deg);
                if(opts.Minimap && terrain)
                {
                    float size=opts.MapSize;
                    var mid=new Vector2(w-size*.5f-30,112+size*.5f);
                    float pix=size/(N*Step);
                    Vector2 Local(Vector3 p)=>mid+Vector2.ClampMagnitude(new Vector2(p.x-player.x,player.z-p.z)*pix,size*.47f);
                    float opacity=opts.MapOpacity*.01f;
                    Box(mid.x-size/2-2,mid.y-size/2-2,size+4,size+4,new Color(.11f,.12f,.11f,opacity*.25f));
                    GUI.color=new Color(1,1,1,opacity);
                    GUI.DrawTexture(new Rect(mid.x-size/2,mid.y-size/2,size,size),terrain);
                    Text(mid.x,mid.y-size/2-14,"N",gold);
                    if(destination.HasValue)
                    {
                        Vector2 prev=mid;
                        for(int i=route.Count-1;i>=0;i--){var next=Local(route[i]);Line(prev,next,gold,2);prev=next;}
                        Dot(Local(destination.Value),gold,10);
                    }
                    if(Director.Current)
                        foreach(var place in Places(Director.Current.BeatId))
                            if((place.point-player).sqrMagnitude<500)Dot(Local(place.point),Color.white,5);
                    foreach(var it in objects)if(it)Dot(Local(it.transform.position),teal,6);
                    if(Services.TryGet(out CombatRoster roster))
                        foreach(var enemy in roster.All)
                            if(enemy && enemy.Team==Team.Enemy && !enemy.IsDead && (enemy.transform.position-player).sqrMagnitude<490 && modes.Current==GameMode.Combat)
                                Dot(Local(enemy.transform.position),Color.red,7);
                    float a=yaw*Mathf.Deg2Rad;
                    Line(mid,mid+new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*15,Color.white,3);
                    Dot(mid,Color.white,8);
                }
                if(opts.Highlights)
                    foreach(var it in objects)
                    {
                        if(!it || !Interaction || it==Interaction.Focus || (it.PromptPoint-player).sqrMagnitude>81)continue;
                        if(Physics.Linecast(cam.transform.position,it.PromptPoint,out var hit,~0,QueryTriggerInteraction.Ignore) &&
                            !hit.transform.IsChildOf(it.transform) && !hit.transform.IsChildOf(Director.Player))continue;
                        var q=cam.WorldToScreenPoint(it.PromptPoint);
                        if(q.z>0)Text(q.x/scale,h-q.y/scale,"+",teal);
                    }
                if(targeting && targeting.Hard && targeting.Hard.LockPoint)
                {
                    var q=cam.WorldToScreenPoint(targeting.Hard.LockPoint.position);
                    if(q.z>0)Text(q.x/scale,h-q.y/scale,"[  ]",gold);
                }
                if(opts.DamageDirection && struckUntil>Time.time)
                {
                    float a=Angle(source)*Mathf.Deg2Rad;
                    Vector2 end=new Vector2(w/2,h/2)+new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*145;
                    var edge=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*20;
                    var basePoint=end-new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*14;
                    Color blood=new(1,.17f,.1f,Mathf.Clamp01((struckUntil-Time.time)*2));
                    Line(basePoint+edge,end,blood,6);Line(basePoint-edge,end,blood,6);
                }
            }
            finally{GUI.color=old;GUI.matrix=matrix;}
        }
        readonly string[] directions={"N","NE","E","SE","S","SW","W","NW"};
        void Text(float x,float y,string s,Color c)
        {
            GUI.color=Color.black;GUI.Label(new Rect(x-27,y-13,56,30),s,guideText);
            GUI.color=c;GUI.Label(new Rect(x-28,y-15,56,30),s,guideText);
        }
        static void Dot(Vector2 p,Color c,float r)=>Box(p.x-r/2,p.y-r/2,r,r,c);
        static void Box(float x,float y,float w,float h,Color c)
        {
            GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        }
        static void Line(Vector2 a,Vector2 b,Color c,float width)
        {
            var m=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);
            Box(a.x,a.y-width*.5f,(b-a).magnitude,width,c);GUI.matrix=m;
        }
    }
}
