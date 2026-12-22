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
        Button Add(VisualElement parent,string label,Action choose)
        {
            var b=new Button{text=label};
            b.AddToClassList("wolf-button");
            b.AddToClassList("pm-item");
            b.name="journal-"+label;
            MenuKit.Wire(b,choose);
            parent.Add(b);
            return b;
        }
        void SetupBook()
        {
            if(_book!=null && _book.parent==_root)return;
            _journal=Add(_menu,"Journal  &  travel",()=>Book(0));
            _menu.Insert(_menu.IndexOf(_resume)+1,_journal);
            _book=new VisualElement();
            _book.AddToClassList("wolf-panel");
            _book.AddToClassList("pm-book");
            _book.style.width=Length.Percent(76);
            _book.style.maxWidth=1240;
            _book.style.height=Length.Percent(83);
            _book.style.paddingTop=_book.style.paddingLeft=_book.style.paddingRight=_book.style.paddingBottom=20;
            _root.Add(_book);
            var tabs=new VisualElement();
            tabs.style.flexDirection=FlexDirection.Row;
            tabs.style.flexWrap=Wrap.Wrap;
            _book.Add(tabs);
            int index=0;
            foreach(var label in new[]{"Quests","Dialogue","Bonds","Travel","Replay","Tools"})
            {
                int i=index++;
                var tab=Add(tabs,label,()=>Book(i));
                tab.style.flexGrow=1;tab.style.marginRight=5;
            }
            _pages=new ScrollView();
            _pages.style.flexGrow=1;
            _pages.style.flexBasis=0;
            _pages.focusable=true;
            _book.Add(_pages);
            _back=Add(_book,"Back to pause",BackToPause);
            MenuKit.Show(_book,false);
        }
        void BackToPause()
        {
            _reading=false;
            MenuKit.Show(_book,false);
            MenuKit.Show(_menu,true);
            MenuKit.Enter(_menu, _menu);
            MenuKit.FocusSoon(_journal);
        }
        void Book(int page)
        {
            _reading=true;
            MenuKit.Show(_menu,false);
            MenuKit.Show(_book,true);
            MenuKit.Enter(_pages);
            _pages.Clear();
            _pages.style.minHeight=0;
            _pages.scrollOffset=Vector2.zero;
            void Line(string text,bool gold=false)
            {
                var l=new Label(text){enableRichText=false};
                l.style.whiteSpace=WhiteSpace.Normal;
                l.style.color=gold?new Color(.96f,.76f,.43f):new Color(.91f,.89f,.82f);
                l.style.fontSize=gold?26:21;l.style.marginBottom=10;
                _pages.Add(l);
            }
            var story=Services.Get<StoryService>().State;
            var m=FindAnyObjectByType<MissionDirector>();
            var beat=m?m.Current:null;
            switch(page)
            {
                case 0:
                    Line("Current objective",true);
                    Line(beat?beat.Objective:"No active objective");
                    foreach(var pair in story.Quests.OrderBy(p=>p.Value.Status!="active"))
                        Line(pair.Value.Status.ToUpperInvariant()+"   "+(string.IsNullOrEmpty(pair.Value.Text)?pair.Key.Replace('_',' '):pair.Value.Text));
                    Line("Completed objectives",true);
                    if(story.Completed.Count==0)Line("Newly completed objectives will appear here.");
                    foreach(var text in story.Completed.AsEnumerable().Reverse())Line(text);
                    break;
                case 1:
                    Line("Recent dialogue   /   newest first",true);
                    if(story.Transcript.Count==0)Line("Spoken lines and your answers will appear here.");
                    foreach(var line in story.Transcript.AsEnumerable().Reverse())Line(line);
                    break;
                case 2:
                    Line("Companions",true);
                    foreach(var pair in story.Bonds)
                    {
                        string id=pair.Key.Split('.').Last();
                        int max=id=="cenwulf"?3:5;
                        Line(char.ToUpperInvariant(id[0])+id.Substring(1)+"     "+(pair.Key.StartsWith("trust.")?"Trust":"Bond")+"    "+pair.Value+" / "+max);
                    }
                    break;
                case 3:
                    var hud=FindAnyObjectByType<HudScreen>();
                    if(beat && hud && HudScreen.Places(beat.BeatId).Any())
                    {
                        Line("Local waypoints",true);
                        foreach(var place in HudScreen.Places(beat.BeatId))
                            Add(_pages,place.title,()=>{hud.Track(place.point);Close();});
                        Add(_pages,"Clear waypoint",()=>{hud.Track(null);Close();});
                    }
                    Line("Discovered settlements",true);
                    Line("Visit another season in free roam. Story progress pauses until you return to your own settlement.");
                    bool travel=beat && SessionFlow.IsHub(beat.BeatId) && !SessionFlow.Replaying &&
                        Services.Get<GameModeService>().Depth==2;
                    if(!travel)Line("Travel is available in settlement free roam outside replay.");
                    foreach(var hub in SessionFlow.Hubs)
                    {
                        if(!story.Discovered.Contains(hub.id))continue;
                        if(beat && beat.BeatId==hub.id){Line("Here   /   "+hub.title);continue;}
                        Add(_pages,(story.ReturnTo?.HomeHub==hub.id?"Return   /   ":"Visit   /   ")+hub.title,()=>
                        {
                            SessionFlow.Visit(hub.id);
                            Leaving();
                        }).SetEnabled(travel);
                    }
                    break;
                case 4:
                    Line("Chapter replay",true);
                    Line("Chapter starts are recorded as you reach them. Replay leaves your saves untouched. Quit to title and choose Continue to return to your last save.");
                    for(int n=0;n<=11;n++)
                    {
                        string slot=SessionFlow.ArchivePrefix+(n==0?"pro":"ch"+n.ToString("00"));
                        if(!Services.Get<SaveService>().Exists(slot))continue;
                        Add(_pages,n==0?"Prologue":"Chapter "+n,()=>_confirm.Ask("Start replay? Unsaved progress will be lost.","Replay","Stay",()=>LoadSlot(slot)));
                    }
                    break;
                case 5:
                    string Bind(string action)=>Controls.FindAction(action)?.GetBindingDisplayString()??"";
                    Line("Controls",true);
                    foreach(var a in new[]{"Journal","Follow","LockOn","SwitchTarget","QuickSave","QuickLoad","Photo","Map"})
                        Line((a=="LockOn"?"Lock on":a=="SwitchTarget"?"Switch target":a)+"     "+Bind("Gameplay/"+a));
                    Line("Hold to skip     "+Bind("Dialogue/Skip"));
                    Line("Follow walks beside the nearest companion. Move to take control again.");
                    Add(_pages,"Photo mode",StartPhoto).SetEnabled(Camera.main!=null);
                    Add(_pages,"Quicksave",()=>{BackToPause();SaveTo("quick");}).SetEnabled(AllowQuick && SessionFlow.CanSave);
                    Add(_pages,"Quickload",AskLoad).SetEnabled(AllowQuick && Services.Get<SaveService>().Exists("quick"));
                    break;
            }
            MenuKit.FocusSoon(_book.Query<Button>().ToList()[page]);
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
