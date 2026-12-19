using System.Linq;
using NUnit.Framework;
using Wolf.Story;

namespace Wolf.Tests
{
    public class SagaParserTests
    {
        static SagaFile Ok(string text)
        {
            var f = SagaParser.Parse(text, "t.saga");
            Assert.IsEmpty(f.Errors, string.Join("\n", f.Errors));
            return f;
        }

        static SagaError OneError(string text)
        {
            var f = SagaParser.Parse(text, "t.saga");
            Assert.IsNotEmpty(f.Errors, "expected a parse error");
            return f.Errors[0];
        }

        static SagaReport Validate(string text) => SagaValidator.Validate(new SagaProgram(new[] { SagaParser.Parse(text, "t.saga") }));

        static T Only<T>(string body) where T : SagaStatement
        {
            var f = Ok("=== s\n" + body + "\nreturn\n");
            return (T)f.Sequences[0].Body[0];
        }

        // The tech 7.1 example's shape (with // comments, as the format contract has them).
        const string Example =
            "// file: Content/Saga/act1/ch01_holmgang.saga\n" +
            "=== dlg_ch01_holmgang_eve  place=sigtrygg_steading  checkpoint=ch01_cp3\n" +
            "[stage: night; the hall emptying; Eydis by the hearth]\n" +
            "[music: night_before]\n" +
            "eydis(mood=worried): You haven't slept. #ln:ch01_hg_001\n" +
            "player: Neither have you. #ln:ch01_hg_002\n" +
            "think: Bjarki is faster than me. He is not smarter. #ln:ch01_hg_003 voiced\n" +
            "choice \"What do you tell Eydis?\":\n" +
            "    -> \"I'm afraid.\" { set ch1_told_eydis_afraid; bond.eydis +1 } #ln:ch01_hg_004\n" +
            "        eydis(mood=soft): Good. Afraid men keep their shields up. #ln:ch01_hg_005\n" +
            "    -> \"[N] Thor will guide my axe.\" { set ch1_prayed_thor } if weapon == dane_axe #ln:ch01_hg_006\n" +
            "        goto dlg_ch01_holmgang_dawn\n" +
            "    -> \"Leave me be.\" default #ln:ch01_hg_007\n" +
            "goto dlg_ch01_holmgang_dawn\n" +
            "\n" +
            "=== dlg_ch01_holmgang_dawn\n" +
            "cutscene cs_ch01_cloak\n" +
            "beat ch01_b07_holmgang  type=C,D  minutes=4.5  systems=CombatDirector,DialogueRunner\n" +
            "encounter holmgang enc_ch01_holmgang:\n" +
            "    win:\n" +
            "        choice \"Bjarki yields.\" key:\n" +
            "            -> \"Kill him.\" { set bjarki_dead } #ln:ch01_hg_020\n" +
            "            -> \"Spare him.\" { set bjarki_spared } #ln:ch01_hg_021\n" +
            "            -> \"Three marks of silver.\" { set ch1_bjarki_ransomed } #ln:ch01_hg_022\n" +
            "    lose:\n" +
            "        { set lost_to_bjarki }\n" +
            "        hrolf(mood=sneer, lang=norse): The fosterling falls. #ln:ch01_hg_030\n" +
            "checkpoint ch01_cp4\n" +
            "goto dlg_ch01_aftermath\n" +
            "\n" +
            "=== dlg_ch01_aftermath\n" +
            "end act1\n";

        [Test]
        public void TheTechExampleParses()
        {
            var f = Ok(Example);
            Assert.AreEqual(3, f.Sequences.Count);
            var eve = f.Sequences[0];
            Assert.AreEqual("dlg_ch01_holmgang_eve", eve.Id);
            Assert.AreEqual("sigtrygg_steading", eve.Place);
            Assert.AreEqual("ch01_cp3", eve.Checkpoint);
            Assert.AreEqual(7, eve.Body.Count);

            var choice = (ChoiceStatement)eve.Body[5];
            Assert.AreEqual("What do you tell Eydis?", choice.Prompt);
            Assert.AreEqual(3, choice.Options.Count);
            Assert.AreEqual("ch01_hg_004", choice.Options[0].LineId);
            Assert.AreEqual(1, choice.Options[0].Body.Count);
            Assert.IsNotNull(choice.Options[1].If);
            Assert.AreEqual(1, choice.Options[1].Effects.Count);
            Assert.IsTrue(choice.Options[2].IsDefault);

            var dawn = f.Sequences[1];
            var enc = (EncounterStatement)dawn.Body[2];
            Assert.AreEqual("holmgang", enc.Kind);
            Assert.AreEqual(new[] { "win", "lose" }, enc.Results.Select(r => r.Label).ToArray());
            Assert.IsTrue(((ChoiceStatement)enc.Results[0].Body[0]).Key);
            Assert.AreEqual(2, enc.Results[1].Body.Count);
            Assert.IsTrue(Validate(Example).Ok);
        }

        [Test]
        public void SpokenLineWithKeysAndEscapes()
        {
            var l = Only<LineStatement>("hrolf(mood=sneer, lang=norse, name=\"The \\\"Loud\\\", Hrolf\", cam=close): Ha: {playerName} \"falls\".\\nAgain \\\\ #ln:x_1");
            Assert.AreEqual("hrolf", l.Speaker);
            Assert.AreEqual("sneer", l.Mood);
            Assert.AreEqual("norse", l.Lang);
            Assert.AreEqual("The \"Loud\", Hrolf", l.Name);
            Assert.AreEqual("close", l.Cam);
            Assert.AreEqual("Ha: {playerName} \"falls\".\nAgain \\", l.Text);
            Assert.AreEqual("x_1", l.LineId);
        }

        [Test]
        public void ThinkVoicedAndNot()
        {
            Assert.IsTrue(Only<ThinkStatement>("think: Quiet. #ln:t_1 voiced").Voiced);
            var t = Only<ThinkStatement>("think: Quiet. #ln:t_1");
            Assert.IsFalse(t.Voiced);
            Assert.AreEqual("Quiet.", t.Text);
        }

        [TestCase("[stage: rain, wind]", "stage", "rain, wind")]
        [TestCase("[cam: over the shoulder]", "cam", "over the shoulder")]
        [TestCase("[music: night_before]", "music", "night_before")]
        [TestCase("[sfx: door]", "sfx", "door")]
        [TestCase("[amb: hall]", "amb", "hall")]
        [TestCase("[anim: eydis kneel]", "anim", "eydis kneel")]
        [TestCase("[look: eydis player]", "look", "eydis player")]
        [TestCase("[move: eydis hearth]", "move", "eydis hearth")]
        public void Staging(string line, string kind, string text)
        {
            var s = Only<StageStatement>(line);
            Assert.AreEqual(kind, s.Kind);
            Assert.AreEqual(text, s.Text);
        }

        [Test]
        public void EffectsLine()
        {
            var e = Only<EffectsStatement>("{ kin +10; set met_eydis; thought \"a } brace\" }");
            Assert.AreEqual(3, e.Effects.Count);
        }

        [Test]
        public void ChoiceHeaderAndAllOptionClauses()
        {
            var c = Only<ChoiceStatement>(
                "choice \"Pay?\" timer=8 key:\n" +
                "    -> \"Say \\\"no\\\" \\\\ there\" { silver -5; thought \"if default requires\" } if !broke && kin > -10 requires silver >= 5 \"Not \\\"enough\\\" silver\" default #ln:o_1\n" +
                "    -> \"Walk away.\" #ln:o_2");
            Assert.AreEqual("Pay?", c.Prompt);
            Assert.AreEqual(8, c.Timer);
            Assert.IsTrue(c.Key);
            var o = c.Options[0];
            Assert.AreEqual("Say \"no\" \\ there", o.Text);
            Assert.AreEqual(2, o.Effects.Count);
            Assert.AreEqual("!broke && kin > -10", o.If.Source);
            Assert.AreEqual("silver >= 5", o.Requires.Source);
            Assert.AreEqual("Not \"enough\" silver", o.LockReason);
            Assert.IsTrue(o.IsDefault);
            Assert.AreEqual("o_1", o.LineId);
            Assert.IsNull(c.Options[1].Effects);
            Assert.IsNull(c.Options[1].If);
        }

        [Test]
        public void ChoiceWithoutPrompt()
        {
            var c = Only<ChoiceStatement>("choice:\n    -> \"A\" #ln:a\n    -> \"B\" #ln:b");
            Assert.IsNull(c.Prompt);
            Assert.AreEqual(0, c.Timer);
            Assert.AreEqual(2, c.Options.Count);
        }

        [Test]
        public void IfElifElse()
        {
            var i = Only<IfStatement>(
                "if kin >= 10:\n    player: A. #ln:i_1\nelif tier(army) >= trusted:\n    player: B. #ln:i_2\nelse:\n    player: C. #ln:i_3");
            Assert.AreEqual(3, i.Branches.Count);
            Assert.IsNull(i.Branches[2].Condition);
            Assert.AreEqual(1, i.Branches[1].Body.Count);
        }

        [Test]
        public void JumpsAndCommands()
        {
            var f = Ok(
                "=== a\n" +
                "call b\n" +
                "cutscene cs_x part=open\n" +
                "beat b07 type=C,D minutes=4.5 systems=A,B\n" +
                "checkpoint cp1\n" +
                "chapter ch02 \"The Ford\" place=ford year=871\n" +
                "quest sq_x active \"Find the ford\"\n" +
                "hub steading state=yule\n" +
                "=== b\nreturn\n" +
                "=== c\ngoto a\n" +
                "=== d\nend game\n");
            var a = f.Sequences[0].Body;
            Assert.AreEqual(JumpKind.Call, ((JumpStatement)a[0]).Kind);
            Assert.AreEqual("b", ((JumpStatement)a[0]).Target);
            var cs = (CommandStatement)a[1];
            Assert.AreEqual("cs_x", cs.Id);
            Assert.AreEqual("open", cs.Arg("part"));
            Assert.AreEqual("4.5", ((CommandStatement)a[2]).Arg("minutes"));
            var ch = (CommandStatement)a[4];
            Assert.AreEqual("The Ford", ch.Title);
            Assert.AreEqual("871", ch.Arg("year"));
            var q = (CommandStatement)a[5];
            Assert.AreEqual("active", q.Value);
            Assert.AreEqual("Find the ford", q.Title);
            Assert.IsNotNull(q.Effects);
            Assert.AreEqual("yule", ((CommandStatement)a[6]).Arg("state"));
            Assert.AreEqual(JumpKind.Return, ((JumpStatement)f.Sequences[1].Body[0]).Kind);
            Assert.AreEqual("game", ((CommandStatement)f.Sequences[3].Body[0]).Id);
        }

        [Test]
        public void EncounterConfig()
        {
            var e = Only<EncounterStatement>("encounter combat enc_x mode=duel enemies=raider,raider lose=retry tutorial=true:\n    win:\n        return\n    yield:\n        return");
            Assert.AreEqual("raider,raider", e.Config["enemies"]);
            Assert.AreEqual("true", e.Config["tutorial"]);
            Assert.AreEqual(2, e.Results.Count);
        }

        [Test]
        public void CommentsBlankLinesAndCrlf()
        {
            var f = Ok("=== s\r\n\r\n    // indented comment\r\n// comment\r\nplayer: Hi. #ln:c_1\r\nreturn\r\n");
            Assert.AreEqual(2, f.Sequences[0].Body.Count);
            Assert.AreEqual(5, f.Sequences[0].Body[0].Line);
        }

        // ---- errors ----

        [Test]
        public void BadIndent()
        {
            var e = OneError("=== s\n  player: Hi. #ln:a\nreturn\n");
            Assert.AreEqual(2, e.Line);
            StringAssert.Contains("multiple of 4", e.Message);
        }

        [Test]
        public void UnexpectedIndent() => StringAssert.Contains("unexpected indentation", OneError("=== s\nplayer: A. #ln:a\n    player: B. #ln:b\nreturn\n").Message);

        [Test]
        public void Tabs()
        {
            var e = OneError("=== s\nif kin > 1:\n\tplayer: Hi. #ln:a\nreturn\n");
            Assert.AreEqual(3, e.Line);
            StringAssert.Contains("tabs", e.Message);
        }

        [Test]
        public void UnknownStatement() => StringAssert.Contains("unknown statement", OneError("=== s\nwander off\nreturn\n").Message);

        [Test]
        public void UnclosedQuote() => StringAssert.Contains("unclosed quote", OneError("=== s\nchoice:\n    -> \"Never closed #ln:a\nreturn\n").Message);

        [Test]
        public void MissingLineId() => StringAssert.Contains("#ln:", OneError("=== s\nplayer: Hi.\nreturn\n").Message);

        [Test]
        public void StatementOutsideSequence() => StringAssert.Contains("outside a sequence", OneError("player: Hi. #ln:a\n").Message);

        [Test]
        public void BadConditionCarriesItsLine()
        {
            var e = OneError("=== s\nplayer: A. #ln:a\nif tier(army) >= trustd:\n    player: B. #ln:b\nreturn\n");
            Assert.AreEqual(3, e.Line);
        }

        [Test]
        public void BadEffectCarriesItsLine() => Assert.AreEqual(2, OneError("=== s\n{ fly +1 }\nreturn\n").Line);

        [Test]
        public void ElseWithoutIf() => StringAssert.Contains("without a matching if", OneError("=== s\nelse:\n    return\nreturn\n").Message);

        [Test]
        public void ErrorsAreCollectedNotThrown() => Assert.AreEqual(3, SagaParser.Parse("=== s\nwander\n{ fly +1 }\n  x\nreturn\n", "t").Errors.Count);

        // ---- validator ----

        [Test]
        public void BadGoto()
        {
            var r = Validate("=== s\ngoto nowhere\n");
            Assert.AreEqual(1, r.Errors.Count);
            StringAssert.Contains("unknown sequence nowhere", r.Errors[0].Message);
        }

        [Test]
        public void BadCall() => StringAssert.Contains("unknown sequence", Validate("=== s\ncall nowhere\nreturn\n").Errors[0].Message);

        [Test]
        public void FallOffEnd() => StringAssert.Contains("falls off", Validate("=== s\nplayer: Hi. #ln:a\n").Errors[0].Message);

        [Test]
        public void DuplicateLineIds()
        {
            var r = Validate("=== s\nplayer: A. #ln:a\nchoice:\n    -> \"x\" #ln:a\nreturn\n");
            StringAssert.Contains("duplicate line id a", r.Errors.Single().Message);
        }

        [Test]
        public void DuplicateIdsAcrossFiles()
        {
            var p = SagaProgram.FromTexts("=== s\nplayer: A. #ln:a\nreturn\n", "one.saga", "=== s\nplayer: B. #ln:a\nreturn\n", "two.saga");
            Assert.AreEqual(1, p.Errors.Count(e => e.Message.Contains("duplicate sequence id s")));
            var q = SagaProgram.FromTexts("=== s\nplayer: A. #ln:a\nreturn\n", "one.saga", "=== t\nplayer: B. #ln:a\nreturn\n", "two.saga");
            Assert.AreEqual("two.saga", q.Errors.Single().File);
        }

        [Test]
        public void TimerWithoutDefault()
        {
            var r = Validate("=== s\nchoice timer=5:\n    -> \"A\" #ln:a\n    -> \"B\" #ln:b\nreturn\n");
            StringAssert.Contains("exactly one default", r.Errors.Single().Message);
            Assert.IsTrue(Validate("=== s\nchoice timer=5:\n    -> \"A\" #ln:a\n    -> \"B\" default #ln:b\nreturn\n").Ok);
        }

        [Test]
        public void EncounterWithoutResults() => StringAssert.Contains("no result", Validate("=== s\nencounter combat enc_x:\nreturn\n").Errors.Single().Message);

        [Test]
        public void FlagWarnings()
        {
            var r = Validate("=== s\n{ set made }\nif needed:\n    return\nreturn\n");
            Assert.IsTrue(r.Ok);
            Assert.AreEqual(2, r.Warnings.Count);
            Assert.IsTrue(r.Warnings.Any(w => w.Message == "flag needed is read but never set"));
            Assert.IsTrue(r.Warnings.Any(w => w.Message == "flag made is set but never read"));
        }
    
        // ---- review fixes ----

        [Test]
        public void EveryQuotedStringReadsBackslashNAsANewline()
        {
            var f = Ok("=== s\nbob(name=\"Old\\nBob\"): Hi. #ln:a\nchoice \"P\\nQ\":\n    -> \"one\\ntwo \\\"q\\\" \\\\\" requires silver >= 9 \"r\\ns\" #ln:o\n" +
                       "chapter c \"A\\nB\" place=p year=870\nend act1\n");
            var body = f.Sequences[0].Body;
            Assert.AreEqual("Old\nBob", ((LineStatement)body[0]).Name);
            var ch = (ChoiceStatement)body[1];
            Assert.AreEqual("P\nQ", ch.Prompt);
            Assert.AreEqual("one\ntwo \"q\" \\", ch.Options[0].Text);
            Assert.AreEqual("r\ns", ch.Options[0].LockReason);
            Assert.AreEqual("A\nB", ((CommandStatement)body[2]).Title);
        }

        [Test]
        public void LineTextMayHoldTheLnMarker()
        {
            var l = Only<LineStatement>("bob: tag #ln:here is text #ln:x1");
            Assert.AreEqual("tag #ln:here is text", l.Text);
            Assert.AreEqual("x1", l.LineId);
            var t = Only<ThinkStatement>("think: a #ln:b #ln:x2 voiced");
            Assert.AreEqual("a #ln:b", t.Text);
            Assert.IsTrue(t.Voiced);
        }

        [Test]
        public void OptionClausesMayOpenWithAParenthesis()
        {
            var o = Only<ChoiceStatement>("choice:\n    -> \"o\" if(flag_a) requires(silver >= 2) \"r\" #ln:o1").Options[0];
            Assert.IsNotNull(o.If);
            Assert.IsNotNull(o.Requires);
            Assert.AreEqual("r", o.LockReason);
            StringAssert.Contains("unexpected", OneError("=== s\nchoice:\n    -> \"o\" default(x) #ln:o1\nreturn\n").Message);
        }

        [TestCase("=== s place=a place=b\nreturn\n", "sequence key 'place' given twice")]
        [TestCase("=== s\nencounter combat e1 mode=duel mode=x:\n    win:\n        return\nreturn\n", "encounter key 'mode' given twice")]
        [TestCase("=== s\ncutscene cs_a part=a part=b\nreturn\n", "cutscene key 'part' given twice")]
        [TestCase("=== s\nbob(mood=a, mood=b): Hi. #ln:a\nreturn\n", "line key 'mood' given twice")]
        public void DuplicateKeysAreErrors(string text, string message) => StringAssert.Contains(message, OneError(text).Message);

        [Test]
        public void EndingOnACallFallsOff()
        {
            var r = Validate("=== a\ncall b\n=== b\nbob: hi #ln:x1\nreturn\n");
            StringAssert.Contains("sequence a falls off its end", r.Errors.Single().Message);
        }

        [TestCase("requires flag_a \"r\" default")]
        [TestCase("if flag_a default")]
        public void ATimedChoicesDefaultMustAlwaysBeChoosable(string clauses)
        {
            var r = Validate("=== s\n{ set flag_a }\nchoice timer=5:\n    -> \"a\" #ln:a\n    -> \"o\" " + clauses + " #ln:o\nreturn\n");
            StringAssert.Contains("must always be choosable", r.Errors.Single().Message);
        }
}
}
