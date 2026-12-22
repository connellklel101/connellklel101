using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.Session;
using Wolf.World;
using Wolf.Combat;

namespace Wolf.UI
{
    public sealed partial class PauseMenu
    {
        VisualElement _book;
        ScrollView _pages;
        Button _journal,_back;
        bool _reading;
        int _page;
        static readonly string[] Pages={"Quests","Dialogue","Bonds","Travel","Replay","Tools"};

        /// <summary>A button named "journal-label"; it shows <paramref name="shown"/> when that reads better.</summary>
        Button Add(VisualElement parent,string label,Action choose,string style="wolf-button",string shown=null)
        {
            var b=new Button{text=shown??label};
            b.AddToClassList(style);
            b.name="journal-"+label;
            MenuKit.Wire(b,choose);
            parent.Add(b);
            return b;
        }
        static T Styled<T>(VisualElement parent,T e,params string[] styles) where T:VisualElement
        {
            foreach(var s in styles)e.AddToClassList(s);
            parent.Add(e);
            return e;
        }
        static Label Say(VisualElement parent,string text,params string[] styles)=>Styled(parent,new Label(text){enableRichText=false},styles);

        void SetupBook()
        {
            if(_book!=null && _book.parent==_root)return;
            _journal=Add(_column,"Journal  &  travel",()=>Book(0),"wolf-item");
            _column.Insert(_column.IndexOf(_resume)+1,_journal);
            _book=Styled(_root,new VisualElement(),"wolf-panel","pm-book");
            var tabs=Styled(_book,new VisualElement(),"pm-tabs");
            var prev=Styled(tabs,new Label(),"wolf-tab-key");
            for(int i=0;i<Pages.Length;i++)
            {
                int page=i;
                Add(tabs,Pages[i],()=>Book(page),"wolf-tab");
            }
            var next=Styled(tabs,new Label(),"wolf-tab-key");
            prev.RegisterCallback<ClickEvent>(_=>TurnPage(-1));
            next.RegisterCallback<ClickEvent>(_=>TurnPage(1));
            void Keys()
            {
                if(Controls==null)return;
                bool pad=Glyphs.UsingPad;
                Glyphs.Put(prev,Glyphs.Of(Controls.FindAction("Menu/TabPrev"),pad),pad);
                Glyphs.Put(next,Glyphs.Of(Controls.FindAction("Menu/TabNext"),pad),pad);
            }
            Keys();
            tabs.schedule.Execute(Keys).Every(300);
            _pages=new ScrollView{focusable=true};
            _book.Add(_pages);
            _back=Add(_book,"Back to pause",BackToPause);
            _back.AddToClassList("pm-book__back");
            MenuKit.Show(_book,false);
        }
        void TurnPage(int by)
        {
            MenuKit.Sound(UiSound.Tab);
            Book((_page+by+Pages.Length)%Pages.Length);
        }
        void BackToPause()
        {
            _reading=false;
            MenuKit.Show(_book,false);
            MenuKit.Show(_menu,true);
            MenuKit.Enter(_menu, _column);
            MenuKit.FocusSoon(_journal);
        }
        void Book(int page)
        {
            _reading=true;
            _page=page;
            MenuKit.Show(_menu,false);
            MenuKit.Show(_book,true);
            MenuKit.Enter(_pages);
            _pages.Clear();
            _pages.style.minHeight=0;
            _pages.scrollOffset=Vector2.zero;
            var buttons=_book.Query<Button>().ToList();
            for(int i=0;i<Pages.Length;i++)buttons[i].EnableInClassList("wolf-tab--active",i==page);
            void Head(string text)=>Say(_pages,text,"wolf-heading");
            void Line(string text)=>Say(_pages,text,"pm-line","pm-line--dim");
            VisualElement Grid(bool wide)
            {
                var grid=Styled(_pages,new VisualElement(),"pm-grid");
                grid.EnableInClassList("pm-grid--wide",wide);
                return grid;
            }
            void Task(string text,bool done)
            {
                var row=Styled(_pages,new VisualElement(),"pm-task");
                row.EnableInClassList("pm-task--done",done);
                Styled(row,new VisualElement(),"pm-task__mark");
                Glyphs.Write(Say(row,"","pm-task__text"),text,Controls,Glyphs.UsingPad);
            }
            var story=Services.Get<StoryService>().State;
            var m=FindAnyObjectByType<MissionDirector>();
            var beat=m?m.Current:null;
            switch(page)
            {
                case 0:
                    Head("Current objective");
                    if(beat)Task(beat.Objective,false);
                    else Line("No active objective");
                    foreach(var pair in story.Quests.OrderBy(p=>p.Value.Status!="active"))
                        Task(string.IsNullOrEmpty(pair.Value.Text)?pair.Key.Replace('_',' '):pair.Value.Text,pair.Value.Status!="active");
                    Head("Completed objectives");
                    if(story.Completed.Count==0)Line("Newly completed objectives will appear here.");
                    foreach(var text in story.Completed.AsEnumerable().Reverse())Task(text,true);
                    break;
                case 1:
                    Head("Recent dialogue, newest first");
                    if(story.Transcript.Count==0)Line("Spoken lines and your answers will appear here.");
                    foreach(var line in story.Transcript.AsEnumerable().Reverse())
                    {
                        var row=Styled(_pages,new VisualElement(),"pm-said");
                        int cut=line.IndexOf("  •  ",StringComparison.Ordinal);
                        Say(row,cut<0?"":line.Substring(0,cut),"pm-said__who","wolf-cinzel");
                        Say(row,cut<0?line:line.Substring(cut+5),"pm-said__what");
                    }
                    break;
                case 2:
                    Head("Companions");
                    foreach(var pair in story.Bonds)
                    {
                        string id=pair.Key.Split('.').Last();
                        int max=id=="cenwulf"?3:5;
                        var row=Styled(_pages,new VisualElement(),"wolf-card","pm-bond");
                        Say(row,char.ToUpperInvariant(id[0])+id.Substring(1),"pm-bond__name","wolf-cinzel");
                        Say(row,pair.Key.StartsWith("trust.")?"Trust":"Bond","pm-bond__kind");
                        var pips=Styled(row,new VisualElement(),"pm-bond__pips");
                        for(int i=0;i<max;i++)Styled(pips,new VisualElement(),"pm-pip").EnableInClassList("pm-pip--off",i>=pair.Value);
                        Say(row,pair.Value+" / "+max,"pm-bond__count");
                    }
                    break;
                case 3:
                    var hud=FindAnyObjectByType<HudScreen>();
                    if(beat && hud && HudScreen.Places(beat.BeatId).Any())
                    {
                        Head("Local waypoints");
                        var near=Grid(false);
                        foreach(var place in HudScreen.Places(beat.BeatId))
                            Add(near,place.title,()=>{hud.Track(place.point);Close();});
                        Add(near,"Clear waypoint",()=>{hud.Track(null);Close();});
                    }
                    Head("Discovered settlements");
                    Line("Visit another season in free roam. Story progress pauses until you return to your own settlement.");
                    bool travel=beat && SessionFlow.IsHub(beat.BeatId) && !SessionFlow.Replaying &&
                        Services.Get<GameModeService>().Depth==2;
                    if(!travel)Line("Travel is available in settlement free roam outside replay.");
                    var hubs=Grid(true);
                    foreach(var hub in SessionFlow.Hubs)
                    {
                        if(!story.Discovered.Contains(hub.id))continue;
                        if(beat && beat.BeatId==hub.id){Add(hubs,"Here   /   "+hub.title,()=>{},shown:"You are here: "+hub.title).SetEnabled(false);continue;}
                        bool home=story.ReturnTo?.HomeHub==hub.id;
                        Add(hubs,(home?"Return   /   ":"Visit   /   ")+hub.title,()=>
                        {
                            SessionFlow.Visit(hub.id);
                            Leaving();
                        },shown:(home?"Return to ":"")+hub.title).SetEnabled(travel);
                    }
                    break;
                case 4:
                    Head("Chapter replay");
                    Line("Chapter starts are recorded as you reach them. Replay leaves your saves untouched. Quit to title and choose Continue to return to your last save.");
                    var chapters=Grid(true);
                    for(int n=0;n<Chapters.Count;n++)
                    {
                        string id=n==0?"pro":"ch"+n.ToString("00"),slot=SessionFlow.ArchivePrefix+id;
                        if(!Services.Get<SaveService>().Exists(slot))continue;
                        Add(chapters,Chapters.Name(n),()=>_confirm.Ask("Start replay? Unsaved progress will be lost.","Replay","Stay",()=>LoadSlot(slot)),shown:Chapters.Full(id));
                    }
                    break;
                case 5:
                    Head("Controls");
                    var list=Styled(_pages,new VisualElement(),"pm-keylist");
                    bool pad=Glyphs.UsingPad;
                    void Key(string action,string what)
                    {
                        string binding=Glyphs.Of(Controls.FindAction(action),pad);
                        if(binding.Length==0)return;
                        var row=Styled(list,new VisualElement(),"pm-keylist__row");
                        Glyphs.Put(Styled(Styled(row,new VisualElement(),"pm-keylist__key"),new Label()),binding,pad);
                        Say(row,what,"pm-keylist__what");
                    }
                    Key("Gameplay/Journal","Journal");
                    Key("Gameplay/Map","Map");
                    Key("Gameplay/Follow","Follow");
                    Key("Gameplay/LockOn","Lock on");
                    Key("Gameplay/SwitchTarget","Switch target");
                    Key("Gameplay/Photo","Photo mode");
                    Key("Gameplay/QuickSave","Quicksave");
                    Key("Gameplay/QuickLoad","Quickload");
                    Key("Dialogue/Skip","Hold to skip");
                    Line("Follow walks beside the nearest companion. Move to take control again.");
                    var tools=Grid(false);
                    Add(tools,"Photo mode",StartPhoto).SetEnabled(Camera.main!=null);
                    Add(tools,"Quicksave",()=>{BackToPause();SaveTo("quick");}).SetEnabled(AllowQuick && SessionFlow.CanSave);
                    Add(tools,"Quickload",AskLoad).SetEnabled(AllowQuick && Services.Get<SaveService>().Exists("quick"));
                    break;
            }
            MenuKit.FocusSoon(buttons[page]);
        }
        bool AllowQuick=>!SessionFlow.Replaying && !SessionFlow.Visiting && SessionFlow.RunDifficulty()!=Difficulty.Valhalla;
        void AskLoad()=>_confirm.Ask("Load the quicksave? Unsaved progress will be lost.","Load","Stay",()=>LoadSlot("quick"));
        void LoadSlot(string slot)
        {
            try{SessionFlow.Load(slot);Leaving();}
            catch(Exception ex){if(_reading)BackToPause();Fail("Could not load this save.",ex);}
        }
        bool Shortcut()
        {
            bool Press(string a)=>Controls.FindAction("Gameplay/"+a)?.WasPressedThisFrame()==true;
            if(Press("Journal")){Open();Book(0);return true;}
            if(Press("Photo") && Camera.main){Open();StartPhoto();return true;}
            if(!Press("QuickSave") && !Press("QuickLoad"))return false;
            void Note(string s)=>Services.Events.Raise(new ObjectiveNote(s));
            if(!AllowQuick || !SessionFlow.CanSave){Note("Quick saves are unavailable here.");return true;}
            if(Press("QuickSave"))
            {
                try{SessionFlow.SaveManual("quick");Note(SessionFlow.IsHub(FindAnyObjectByType<MissionDirector>()?.Current?.BeatId)?"Quicksaved":"Quicksaved • Resumes at the start of this sequence");}
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException){Note("Could not write the quicksave.");}
            }
            else if(Services.Get<SaveService>().Exists("quick")){Open();AskLoad();}
            else Note("No quicksave yet.");
            return true;
        }
    }
}
