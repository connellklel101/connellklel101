using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Wolf.Story;
using Wolf.World;

namespace Wolf.Tests
{
    public sealed class WinterMapTests
    {
        [TestCase(0,42,49.9f,-34)]
        [TestCase(47,-34,0,42)]
        [TestCase(-3,10,36,-21)]
        [TestCase(36,-21,-3,10)]
        [TestCase(2.6f,-112,36,-21)]
        [TestCase(-4,22,-18,157)]
        [TestCase(-18,157,47,-34)]
        [TestCase(49.9f,-34,-18,157)]
        [TestCase(0,150,0,42)]
        [TestCase(0,42,0,150)]
        [TestCase(-18,10,20,10)]
        [TestCase(15,35,-15,35)]
        [TestCase(-45,-20,45,-22)]
        [TestCase(49,-20,-25,-21)]
        [TestCase(30,4,30,-40)]
        [TestCase(1,10,-1,37)]
        [TestCase(-18,157,0,42)]
        public void SpringRouteClearsHallGateAndPen(float x,float z,float toX,float toZ)
        {
            var at=new UnityEngine.Vector3(x,0,z);
            var goal=new UnityEngine.Vector3(toX,0,toZ);
            for(int leg=0;leg<16 && at!=goal;leg++)
            {
                var next=WinterRoads.Guide(at,goal,true);
                for(int i=1;i<=200;i++)
                {
                    var p=UnityEngine.Vector3.Lerp(at,next,i/200f);
                    Assert.IsFalse(p.z>13.7f && p.z<34.3f && System.Math.Abs(p.x)<1.1f,"Hearth "+p);
                    Assert.IsFalse(p.z>39 && p.z<41 && System.Math.Abs(p.x)<3.4f,"High table "+p);
                    Assert.IsFalse(p.z>0 && p.z<45 && System.Math.Abs(System.Math.Abs(p.x)-6)<.45f,"Hall "+p);
                    Assert.IsFalse(System.Math.Abs(p.z-45)<.5f && System.Math.Abs(p.x)<6.5f,"Gable "+p);
                    Assert.IsFalse(System.Math.Abs(p.z+14)<.6f && System.Math.Abs(p.x)>3.3f && System.Math.Abs(p.x)<28.5f,"Palisade "+p);
                    Assert.IsFalse(p.x>24.5f && p.x<35.5f && p.z>-26.5f && p.z<-17.5f,"Pen "+p);
                }
                at=next;
            }
            Assert.AreEqual(goal,at);
        }

        [TestCase(0,9,30,-22)]
        [TestCase(30,-22,-18,157)]
        [TestCase(48,-19,30,-22)]
        [TestCase(30,-22,32,-32)]
        public void SpringPinsUseOpenPenDoor(float x,float z,float toX,float toZ)
        {
            var at=new UnityEngine.Vector3(x,0,z);
            var goal=new UnityEngine.Vector3(toX,0,toZ);
            bool crossed=false;
            for(int leg=0;leg<16 && at!=goal;leg++)
            {
                var next=WinterRoads.Guide(at,goal,true);
                if((at.z+26)*(next.z+26)<0)
                {
                    var p=UnityEngine.Vector3.Lerp(at,next,(-26-at.z)/(next.z-at.z));
                    if(p.x>25 && p.x<35)
                    {
                        Assert.That(p.x,Is.InRange(29.45f,30.55f));
                        crossed=true;
                    }
                }
                at=next;
            }
            Assert.IsTrue(crossed);
            Assert.AreEqual(goal,at);
        }

        [TestCase(298,420,false,0,0)]
        [TestCase(338,370,true,20,25)]
        [TestCase(-20,0,true,-102,196)]
        [TestCase(600,900,false,102,-157)]
        [TestCase(600,900,true,49.5f,-157)] // spring stops at the quay
        public void PinsFollowMapScaleAndStayOnLand(float x,float y,bool spring,float east,float north)
        {
            var pin=WinterRoads.PinAt(new UnityEngine.Vector2(x,y),spring);
            Assert.AreEqual(new UnityEngine.Vector3(east,0,north),pin);
        }
    }

    public sealed class InteractionRulesTests
    {
        [Test]
        public void NearerAndMoreAheadScoresHigher()
        {
            Assert.Greater(InteractionRules.Score(1f, 1f, 2.2f), InteractionRules.Score(2f, 1f, 2.2f));
            Assert.Greater(InteractionRules.Score(1.5f, 1f, 2.2f), InteractionRules.Score(1.5f, 0.6f, 2.2f));
        }

        [TestCase(2.3f, 1f)]  // out of reach
        [TestCase(1.5f, 0.2f)] // outside the cone
        [TestCase(1.5f, -1f)]  // behind
        public void OutOfReachOrConeIsNothing(float distance, float dot) => Assert.Less(InteractionRules.Score(distance, dot, 2.2f), 0f);

        [Test]
        public void RightBesideCountsWhicheverWayYouFace() => Assert.GreaterOrEqual(InteractionRules.Score(0.4f, -1f, 2.2f), 0f);

        [Test]
        public void PickTakesTheBestAndIgnoresMisses()
        {
            Assert.AreEqual(2, InteractionRules.Pick(new[] { 0.2f, -1f, 0.7f, 0.5f }, 4));
            Assert.AreEqual(-1, InteractionRules.Pick(new[] { -1f, -1f }, 2));
            Assert.AreEqual(0, InteractionRules.Pick(new[] { 0.2f, 0.9f }, 1)); // only the first count are looked at
        }
    }

    public sealed class CheckpointRuleTests
    {
        static SagaReport Validate(string text) => SagaValidator.Validate(new SagaProgram(new[] { SagaParser.Parse(text, "t.saga") }));

        [Test]
        public void ACheckpointMayFollowOnlyStaging()
        {
            Assert.IsTrue(Validate("=== s\n[amb: fire]\ncheckpoint s_cp\nplayer: A. #ln:a\nreturn\n").Ok);
            var bad = Validate("=== s\nplayer: A. #ln:a\ncheckpoint s_cp\nreturn\n");
            Assert.IsFalse(bad.Ok);
            StringAssert.Contains("checkpoint s_cp must come before", bad.Errors.Single().Message);
        }

        [Test]
        public void ACheckpointJustBeforeAGotoResumesThere()
        {
            var p = new SagaProgram(new[] { SagaParser.Parse("=== s\nplayer: A. #ln:a\ncheckpoint s_cp\ngoto t\n=== t\nplayer: B. #ln:b\nreturn\n", "t.saga") });
            Assert.IsTrue(SagaValidator.Validate(p).Ok);
            var s = p.Find("s");
            Assert.AreEqual("t", SagaValidator.ResumeOf(s, s.Body.OfType<CommandStatement>().Single(c => c.Word == "checkpoint")));
        }

        [Test]
        public void NoSceneWaitsForSilentThoughts()
        {
            var thoughts=new System.Collections.Generic.HashSet<string>();
            foreach(var file in Directory.GetFiles("Assets/_Wolf/Content/Saga","*.saga",SearchOption.AllDirectories))
                foreach(Match m in Regex.Matches(
                    File.ReadAllText(file),@"(?m)^\s*think:.*#ln:(\w+)"))thoughts.Add(m.Groups[1].Value);
            Assert.IsNotEmpty(thoughts);
            foreach(var file in Directory.GetFiles("Assets/_Wolf/Code/Gameplay","*.cs",SearchOption.AllDirectories))
                foreach(Match m in Regex.Matches(
                    File.ReadAllText(file),"\"(\\w+_\\d{4})\""))
                    Assert.IsFalse(thoughts.Contains(m.Groups[1].Value),file+" waits for "+m.Groups[1].Value+", which is never shown");
        }

        [Test]
        public void TheActOneScriptsAreValid()
        {
            const string dir = "Assets/_Wolf/Content/Saga/act1/";
            var p = new SagaProgram(Directory.GetFiles(dir, "*.saga").Select(f => SagaParser.Parse(File.ReadAllText(f), f)));
            p.AddExternal(File.ReadAllText(dir + "external.txt"));
            var report = SagaValidator.Validate(p);
            Assert.IsTrue(report.Ok, string.Join("\n", report.Errors));
        }
    }

    /// <summary>L_haldwick_867 plays every beat and walk-encounter of the Prologue it holds, and stands the player
    /// somewhere for every checkpoint there (read from the scene's YAML: no scene load).</summary>
    public sealed class HaldwickLevelTests
    {
        const string Scene = "Assets/_Wolf/Scenes/Levels/act1/L_haldwick_867.unity";
        const string Saga = "Assets/_Wolf/Content/Saga/act1/prologue.saga";
        static readonly string[] HeldSequences =
            { "dlg_pro_hall", "dlg_pro_night", "dlg_pro_postern", "dlg_pro_attack", "dlg_pro_table" };

        static string SceneText()
        {
            Assert.IsTrue(File.Exists(Scene), Scene + " is missing: run Wolf/Levels/Build Haldwick 867");
            return File.ReadAllText(Scene);
        }

        [Test]
        public void EachPlayablePrologueSceneHasItsObjectives()
        {
            var saga = File.ReadAllText(Saga);
            int training = saga.IndexOf("=== dlg_pro_montage_871", System.StringComparison.Ordinal);
            int raid = saga.IndexOf("=== dlg_pro_montage_875", System.StringComparison.Ordinal);
            Assert.Greater(training, 0);
            Assert.Greater(raid, training);
            CheckObjectives(SceneText(), saga.Substring(0, training), 5);
            CheckObjectives(File.ReadAllText("Assets/_Wolf/Scenes/Levels/act1/L_steading_871.unity"),
                saga.Substring(training, raid - training), 2);
            CheckObjectives(File.ReadAllText("Assets/_Wolf/Scenes/Levels/act1/L_stream_875.unity"),
                saga.Substring(raid, saga.IndexOf("=== dlg_pro_farmstead", System.StringComparison.Ordinal) - raid), 1);
            int farm = saga.IndexOf("=== dlg_pro_farmstead", System.StringComparison.Ordinal);
            int ship = saga.IndexOf("=== dlg_pro_landing", System.StringComparison.Ordinal);
            CheckObjectives(File.ReadAllText("Assets/_Wolf/Scenes/Levels/act1/L_first_raid_farmstead.unity"),
                saga.Substring(farm, ship - farm), 4);
            CheckObjectives(File.ReadAllText("Assets/_Wolf/Scenes/Levels/act1/L_longship_875.unity"),
                saga.Substring(ship), 1);
        }

        [TestCase("ch02","L_st_cuthred",7)]
        [TestCase("ch03","L_spring_883",10)]
        [TestCase("ch04","L_jorvik_883",12)]
        [TestCase("ch05","L_ashby_883",11)]
        [TestCase("ch06","L_cyneburh_883",14)]
        [TestCase("ch07","L_cyneburh_883",14)]
        [TestCase("ch12","L_cyneburh_883",10)]
        [TestCase("ch11","L_cyneburh_883",33)]
        [TestCase("ch10","L_cyneburh_883",35)]
        [TestCase("ch09","L_cyneburh_883",24)]
        [TestCase("ch08","L_cyneburh_883",31)]
        public void ChapterHasAllPlayableObjectives(string chapter,string level,int minimum)
        {
            CheckObjectives(File.ReadAllText("Assets/_Wolf/Scenes/Levels/act1/"+level+".unity"),
                File.ReadAllText("Assets/_Wolf/Content/Saga/act1/"+chapter+".saga"),minimum);
        }

        // The four answers to Sigtrygg, with the binding cut or left, and what each must leave behind.
        [TestCase(0,0,"a3_sigtrygg_forgiven",35,0,true)]
        [TestCase(1,0,"a3_sigtrygg_rejected",0,0,true)]
        [TestCase(2,0,"a3_sigtrygg_killed",-60,-10,false)]
        [TestCase(2,1,"a3_sigtrygg_killed",-55,-10,false)]
        [TestCase(3,0,"a3_sigtrygg_unbound",-35,5,true)]
        [TestCase(3,1,"a3_sigtrygg_captive",-35,10,true)]
        public void TruceOutcomes(int answer,int second,string outcome,int kin,int crown,bool horse)
        {
            var state=new StoryState();
            foreach(var key in new[]{"a2_baptized_false","a2_lied_to_wynstan","a2_knows_gate_leak","pro_told_sigtrygg_gate","name_said","ch4_fought_grim"})
                state.Flags[key]=Value.True;
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch12.saga"),"ch12.saga");
            Assert.IsEmpty(file.Errors,string.Join("\n",file.Errors));
            var runner=new SagaRunner(new SagaProgram(new[]{file}),state);
            runner.Start("dlg_ch12_arrow");
            bool fought=false,sheathed=false;
            for(int i=0;i<320;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Sequence=="dlg_ch12_camp")
                {
                    foreach(var key in new[]{outcome,"a3_knows_sigtrygg_truth","a3_sigtrygg_knows_leofrun","a3_grim_dead","ch12_complete"})
                        Assert.IsTrue(state.Flag(key).Truthy,key);
                    int answers=0;
                    foreach(var key in new[]{"a3_sigtrygg_forgiven","a3_sigtrygg_rejected","a3_sigtrygg_killed","a3_sigtrygg_captive"})
                        if(state.Flag(key).Truthy)answers++;
                    Assert.AreEqual(1,answers);
                    Assert.AreEqual(kin,state.Faction(Faction.Kin));
                    Assert.AreEqual(crown,state.Faction(Faction.Crown));
                    Assert.AreEqual(horse,state.Has("carved_horse"));
                    Assert.IsTrue(state.Has("raven_arm_ring")&&state.Has("osric_penny"));
                    Assert.IsTrue(fought);
                    return;
                }
                if(e.Kind==SagaEventKind.Encounter){fought|=e.Sequence=="dlg_ch12_ambush";runner.Resolve("win");}
                if(e.Kind!=SagaEventKind.Choice)continue;
                int pick=0;
                if(e.Sequence=="dlg_ch12_choice")
                {
                    // Drawing the blade can still be taken back once.
                    if(e.Options.Count==2){pick=sheathed?0:1;sheathed=true;}
                    else pick=answer;
                }
                else if(e.Sequence=="dlg_ch12_truth")pick=e.Options.Count==5?1:0; // "I knelt and lied": 5 kin
                else if(e.Sequence is "dlg_ch12_kill" or "dlg_ch12_ambush")pick=second;
                else while(!e.Options[pick].Visible||e.Options[pick].Locked)pick++;
                Assert.IsTrue(e.Options[pick].Visible&&!e.Options[pick].Locked);
                runner.Choose(pick);
            }
            Assert.Fail("The ice never went out");
        }

        [TestCase(65,false,false,"a3_fen_scouts","tosti")]
        [TestCase(-9,false,false,"a3_informer_caught","forager")]
        [TestCase(-9,true,false,"a3_informer_caught","hogni")]
        [TestCase(-9,false,true,"a3_camp_betrayed","forager")]
        [TestCase(-90,false,false,"a3_camp_betrayed","fenwoman")]
        public void FenOutcomes(int folk,bool bersi,bool wrong,string outcome,string courier)
        {
            var state=new StoryState();
            state.FactionValues[(int)Faction.Folk]=folk;
            state.Flags["a2_saved_leofrun"]=Value.True;
            state.Flags["sq_letters_told_truth"]=Value.True;
            state.Flags["sq_hostages_ignored"]=Value.Of(bersi);
            state.Flags["sq_hostages_protected"]=Value.Of(folk>40);
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch11.saga"),"ch11.saga");
            var runner=new SagaRunner(new SagaProgram(new[]{file}){External={"dlg_ch10_bank"}},state);
            runner.Start("dlg_ch11_punt");
            for(int i=0;i<320;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Sequence=="dlg_ch11_camp")
                {
                    foreach(var key in new[]{outcome,"a3_truce_requested","a3_told_leofrun_truth","ch11_complete"})
                        Assert.IsTrue(state.Flag(key).Truthy,key);
                    Assert.AreEqual(courier,state.Flag("a3_truce_messenger").Text);
                    Assert.AreEqual("oath",state.Flag("a3_boats_how").Text);
                    Assert.AreEqual("spears",state.Flag("a3_forge").Text);
                    return;
                }
                if(e.Kind==SagaEventKind.Encounter)runner.Resolve("win");
                if(e.Kind==SagaEventKind.Choice)
                {
                    int pick=e.Sequence switch{
                        "dlg_ch11_foragers"=>bersi?1:folk< -40?2:0,
                        "dlg_ch11_informer" when e.Options.Count==4=>wrong?0:bersi?2:3,
                        _=>0};
                    Assert.IsFalse(e.Options[pick].Locked);
                    runner.Choose(pick);
                }
            }
            Assert.Fail("No truce");
        }

        [TestCase(0,0,"casks")]
        [TestCase(0,1,"rope")]
        [TestCase(0,2,"lift")]
        [TestCase(1,0,"sluice")]
        [TestCase(1,1,"hide")]
        [TestCase(2,0,"bellrope")]
        [TestCase(2,1,"drain")]
        [TestCase(2,2,"signal")]
        public void TwelfthOutcomes(int route,int solution,string method)
        {
            var state=new StoryState();
            foreach(string key in new[]{"a2_eydis_captured","a2_yard_test_won","a2_minster_drain","sq_letters_told_truth"})
                state.Flags[key]=Value.True;
            state.FactionValues[(int)Faction.Church]=20;
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch10.saga"),"ch10.saga");
            var runner=new SagaRunner(new SagaProgram(new[]{file}){External={"dlg_ch07_roam"}},state);
            runner.Start("dlg_ch10_feast");
            int doors=0,fights=0;
            for(int i=0;i<260;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Sequence=="dlg_ch10_bank")
                {
                    Assert.IsTrue(state.Flag("ch10_complete").Truthy);
                    Assert.IsTrue(state.Flag("a2_eydis_escaped").Truthy);
                    Assert.IsTrue(state.Flag("a2_knows_gate_leak").Truthy);
                    Assert.IsTrue(state.Flag("tenth_"+method).Truthy);
                    Assert.AreEqual(2,doors);
                    Assert.AreEqual(4,fights);
                    for(int j=0;j<3;j++)
                        Assert.AreEqual(j==route,state.Flag("a2_saved_"+new[]{"king","leofrun","wynstan"}[j]).Truthy);
                    Assert.AreEqual(route!=2,state.Flag("a2_monks_died").Truthy);
                    return;
                }
                if(e.Kind==SagaEventKind.Choice)
                {
                    int pick=e.Sequence=="dlg_ch10_fires"?route:e.Sequence.EndsWith("_cross")?solution:0;
                    Assert.IsFalse(e.Options[pick].Locked,e.Sequence);
                    runner.Choose(pick);
                }
                if(e.Kind==SagaEventKind.Encounter)
                {
                    if(e.Encounter.Kind=="combat" && e.Sequence!="dlg_ch10_hold")fights++;
                    runner.Resolve(e.Sequence=="dlg_ch10_hold"&&doors++==0?"lose":"win");
                }
            }
            Assert.Fail("No dawn");
        }
        [TestCase("border",0,"sq_border_split")]
        [TestCase("border",1,"sq_border_saxon")]
        [TestCase("border",2,"sq_border_dane")]
        [TestCase("byre",0,"a2_farm_raid_1")]
        [TestCase("mill",0,"a2_farm_raider_message")]
        [TestCase("mill",1,"a2_farm_raid_2")]
        [TestCase("prayer",0,"a2_prayer")]
        [TestCase("garth",0,"a2_garth")]
        [TestCase("cell",0,"a2_cell_one")]
        [TestCase("cell",1,"a2_cell_two")]
        [TestCase("board",0,"a2_waldric_spared")]
        [TestCase("board",1,"a2_waldric_dead")]
        [TestCase("board",2,"proof_decoy")]
        [TestCase("board",3,"proof_ashby")]
        public void ProofBranches(string start,int path,string flag)
        {
            var state=new StoryState();
            foreach(string key in new[]{"sq_hermit_done","sq_hermit_sobered","sq_wager_won","cenwulf_freed","a2_eydis_witness"})
                state.Flags[key]=Value.True;
            if(path==1)state.Flags["a2_cell_one"]=Value.True;
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch09.saga"),"ch09.saga");
            var runner=new SagaRunner(new SagaProgram(new[]{file}){External={"dlg_ch07_roam"}},state);
            runner.Start("dlg_ch09_"+start);
            for(int i=0;i<240;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Kind==SagaEventKind.Choice)
                {
                    int pick=e.Sequence switch {
                        "dlg_ch09_witness"=>path,
                        "dlg_ch09_ring" when e.Options.Count==3=>path%3,
                        "dlg_ch09_lists" or "dlg_ch09_mill"=>path%2,
                        "dlg_ch09_border" when e.Options.Count==3&&state.Flag("border_bounds").Truthy=>path,
                        _=>0};
                    Assert.IsFalse(e.Options[pick].Locked,e.Sequence);
                    runner.Choose(pick);
                }
                if(e.Kind==SagaEventKind.Encounter)runner.Resolve("win");
                if(e.Kind!=SagaEventKind.Exit)continue;
                Assert.AreEqual("dlg_ch07_roam",e.Message);
                Assert.IsTrue(state.Flag(flag).Truthy,flag);
                if(start=="board")
                {
                    Assert.IsTrue(state.Flag("ch9_complete").Truthy);
                    Assert.IsTrue(state.Has("charter"));
                    Assert.AreEqual(new[]{"self","cenwulf","ealhstan","eydis"}[path],state.Flag("a2_witness").ToString());
                }
                return;
            }
            Assert.Fail("No return to court");
        }

        [TestCase(19,"lose","short",5)]
        [TestCase(20,"betrayed","mid",10)]
        [TestCase(39,"betrayed","mid",10)]
        [TestCase(40,"betrayed","long",15)]
        [TestCase(48,"win","long",15)]
        public void AshbyRewardsTimeHeld(int seconds,string result,string duration,int standing)
        {
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch05.saga"),"ch05.saga");
            var state=new StoryState();
            var runner=new SagaRunner(new SagaProgram(new[]{file}),state);
            runner.Start("dlg_ch05_battle_morning");
            for(int i=0;i<150;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Kind==SagaEventKind.Choice) runner.Choose(0);
                if(e.Kind==SagaEventKind.Encounter)
                {
                    Effects.Parse("set mini.survivedSec = "+seconds).Apply(state);
                    runner.Resolve(result);
                }
                if(e.Sequence!="dlg_ch05_collapse") continue;
                Assert.IsTrue(state.Flag("ch5_held_"+duration).Truthy);
                Assert.AreEqual(standing,state.Faction(Faction.Crown));
                return;
            }
            Assert.Fail("The ford did not reach its aftermath.");
        }

        [TestCase(0,0,"a2_claimed_aldric","a2_baptized_true","beornoth")]
        [TestCase(1,1,"a2_claimed_ulfr","a2_baptism_refused","hostages")]
        [TestCase(2,2,"a2_honest_with_eadric","a2_baptized_false","beornoth")]
        public void CourtDecisionsSurviveUntilTheMarket(int claim,int faith,string identity,string river,string bed)
        {
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch06.saga"),"ch06.saga");
            var state=new StoryState();
            if(faith==2)state.Bonds["trust.wynstan"]=3;
            var runner=new SagaRunner(new SagaProgram(new[]{file}),state);
            runner.Start("dlg_ch06_king");
            for(int i=0;i<220;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Kind==SagaEventKind.Choice)runner.Choose(e.Sequence=="dlg_ch06_king"?claim:e.Sequence=="dlg_ch06_baptism"?faith:1);
                if(e.Kind==SagaEventKind.Encounter)runner.Resolve(e.Sequence=="dlg_ch06_yard" && !state.Flag("a2_lesson").Truthy?"lose":"win");
                if(e.Sequence!="dlg_ch06_rumours")continue;
                Assert.IsTrue(state.Flag(identity).Truthy && state.Flag(river).Truthy);
                Assert.AreEqual(bed,state.Flag("a2_lodging").Text);
                Assert.AreEqual(faith!=1,state.Has("pilgrim_badge"));
                Assert.AreEqual(faith==2,state.Flag("a2_lied_to_wynstan").Truthy);
                return;
            }
            Assert.Fail("The court did not reach the market");
        }

        [TestCase(false,false,false,"cold")]
        [TestCase(false,true,true,"steward")]
        [TestCase(true,false,true,"steward")]
        [TestCase(true,true,false,"steward")]
        [TestCase(true,false,false,"cold")]
        public void WelcomeEvidenceAndMemories(bool keys,bool survivor,bool seller,string verdict)
        {
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch07.saga"),"ch07.saga");
            var state=new StoryState();
            foreach(string flag in new[]{"pro_promised_leofrun","a2_baptism_refused","a2_yard_test_won","ch5_spared_scout"})
                state.Flags[flag]=Value.True;
            var runner=new SagaRunner(new SagaProgram(new[]{file}),state);
            runner.Start("dlg_ch07_start");
            var lines=new System.Collections.Generic.HashSet<string>();
            var feast=new System.Collections.Generic.Queue<string>(new[]{"captain","keys","prince"});
            var witnesses=new System.Collections.Generic.Queue<string>(new[]{"wife","boy","maid","guard"});
            var search=new System.Collections.Generic.Queue<string>(new[]{"lock","cloth","jug"});
            int accusations=0;
            for(int i=0;i<330;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Line!=null)lines.Add(e.Line.Text);
                if(e.Kind==SagaEventKind.Choice)
                {
                    int choice=e.Sequence switch
                    {
                        "dlg_ch07_link"=>keys&&!state.Flag("a2_keys_link").Truthy?1:2,
                        "dlg_ch07_market"=>accusations++==0&&seller?2:0,
                        "dlg_ch07_cynewald"=>1,_=>0
                    };
                    Assert.IsTrue(e.Options[choice].CanChoose,e.Sequence);
                    runner.Choose(choice);
                }
                if(e.Kind==SagaEventKind.Encounter)
                    runner.Resolve(e.Sequence switch
                    {
                        "dlg_ch07_feast"=>feast.Dequeue(),"dlg_ch07_witnesses"=>witnesses.Dequeue(),
                        "dlg_ch07_search"=>search.Dequeue(),"dlg_ch07_tannery"=>survivor?"win":"lost",_=>"win"
                    });
                if(e.Sequence!="dlg_ch07_roam")continue;
                Assert.AreEqual(verdict,state.Flag("a2_poison_trail").Text);
                Assert.IsTrue(state.Flag("a2_held_evidence").Truthy);
                foreach(string memory in new[]{"guard my castle","won my yard","refused the river","walk away at Ashby"})
                    Assert.IsTrue(lines.Any(line=>line.Contains(memory)),memory);
                return;
            }
            Assert.Fail("The inquiry did not reach free roam.");
        }

        [TestCase(0,false,false)]
        [TestCase(1,false,false)]
        [TestCase(1,true,true)]
        [TestCase(2,true,false)]
        [TestCase(2,true,true)]
        public void ErrandReturnsToTheCourt(int branch,bool trusted,bool honest)
        {
            var state=new StoryState();
            state.Flags["eydis_saw_betrayal"]=Value.True;
            if(trusted)state.Flags["sq_wager_won"]=Value.True;
            if(branch==2)state.FactionValues[(int)Faction.Kin]=15;
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch08.saga"),"ch08.saga");
            var runner=new SagaRunner(new SagaProgram(new[]{file}){External={"dlg_ch07_roam"}},state);
            runner.Start("dlg_ch08_test");
            for(int i=0;i<300;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Kind==SagaEventKind.Choice)
                {
                    if(e.Sequence=="dlg_ch08_river")Assert.AreEqual(branch!=2,e.Options[2].Locked);
                    int choice=e.Sequence switch{"dlg_ch08_river"=>branch,"dlg_ch08_terms"=>honest?0:2,"dlg_ch08_ride"=>2,_=>0};
                    runner.Choose(choice);
                }
                if(e.Kind==SagaEventKind.Encounter)runner.Resolve(e.Sequence=="dlg_ch08_pen"&&!honest?"lost":"win");
                if(e.Kind!=SagaEventKind.Exit)continue;
                Assert.AreEqual("dlg_ch07_roam",e.Message);
                Assert.IsTrue(state.Flag("ch8_complete").Truthy);
                Assert.IsTrue(state.Flag(new[]{"a2_eydis_captured","a2_eydis_freed","a2_eydis_bargain"}[branch]).Truthy);
                Assert.AreEqual(branch!=0,state.Has("eydis_wire"));
                Assert.AreEqual(branch==1&&trusted,state.Flag("a2_beornoth_covered").Truthy);
                Assert.AreEqual(branch==2&&honest,state.Flag("a2_translated_straight").Truthy);
                Assert.AreEqual(branch==2&&honest,state.Flag("a2_pen_saved").Truthy);
                return;
            }
            Assert.Fail("The errand never returned to court.");
        }

        [TestCase("wager",true,"sq_wager_won")]
        [TestCase("wager",false,"sq_wager_done")]
        [TestCase("letters",true,"sq_letters_agent")]
        [TestCase("letters",false,"sq_letters_betrayed")]
        [TestCase("hermit",true,"sq_hermit_sobered")]
        [TestCase("hermit",false,"sq_hermit_threatened")]
        [TestCase("tafl",true,"sq_tafl_won")]
        [TestCase("tafl",false,"a2_tafl_2")]
        public void CourtSideQuestsHaveOutcomes(string quest,bool good,string flag)
        {
            var state=new StoryState();
            state.Bonds["bond.leofrun"]=1;
            if(good)for(int j=7;j<=12;j++)state.Flags["a2_memory_"+j]=Value.True;
            if(quest=="tafl")state.Flags["a2_tafl_1"]=Value.True;
            var file=SagaParser.Parse(File.ReadAllText("Assets/_Wolf/Content/Saga/act1/ch08.saga"),"ch08.saga");
            var runner=new SagaRunner(new SagaProgram(new[]{file}){External={"dlg_ch07_roam"}},state);
            runner.Start("dlg_sq_"+quest);
            for(int i=0;i<180;i++)
            {
                var e=runner.Next();
                Assert.AreNotEqual(SagaEventKind.Error,e.Kind,e.Message);
                if(e.Kind==SagaEventKind.Choice)
                {
                    var available=e.Options.Where(x=>x.CanChoose).ToArray();
                    int index=e.Sequence=="dlg_sq_birthday"&&e.Options[0].Text.StartsWith("The old road")?1:
                        e.Sequence=="dlg_sq_bower"&&e.Options[0].Text.StartsWith("Osric")?0:
                        e.Options.IndexOf(good?available.First():available.Last());
                    runner.Choose(index);
                }
                if(e.Kind==SagaEventKind.Encounter)runner.Resolve(good||quest=="hermit"||quest=="letters"?"win":"lose");
                if(e.Kind!=SagaEventKind.Exit)continue;
                Assert.IsTrue(state.Flag(flag).Truthy,flag);
                if(quest=="letters")Assert.AreEqual(good,state.Has("mother_brooch"));
                if(quest=="hermit")Assert.AreEqual(good?1:0,state.Oath);
                if(quest=="wager")Assert.AreEqual(good?1:0,state.SkillPoints);
                return;
            }
            Assert.Fail("Quest did not end.");
        }

        static void CheckObjectives(string scene, string script, int minimum)
        {
            var objectives = Regex.Matches(script, @"^\s*(?:beat|encounter (?:stealth|combat|shieldwall|minigame)) ([a-zA-Z0-9_]+)", RegexOptions.Multiline);
            Assert.GreaterOrEqual(objectives.Count, minimum);
            scene = scene.Replace("\r", "");
            foreach (Match match in objectives)
                StringAssert.Contains("BeatId: " + match.Groups[1].Value + "\n", scene);
        }

        [Test]
        public void EveryCheckpointedSequenceHasASpawn()
        {
            var scene = SceneText().Replace("\r", "");
            var saga = File.ReadAllText(Saga).Replace("\r", "");
            foreach (var seq in HeldSequences)
            {
                StringAssert.Contains("=== " + seq + "\ncheckpoint ", saga, seq + " has no checkpoint at its top");
                StringAssert.Contains("Sequence: " + seq + "\n", scene, "no spawn for " + seq);
            }
        }
    }
}
