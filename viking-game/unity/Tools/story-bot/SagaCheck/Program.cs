using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Wolf.Story;
using Wolf.Story.Bot;

// SagaCheck: parse and validate .saga files, then random-walk them.
// dotnet run --project SagaCheck -- [--start <seq>] [--runs N] [--seed S] [--cap N] [--external id,id] <file.saga|dir>...
// Every external.txt in a folder given is read too: jumps to the ids it lists are warnings, and the bot's runs end there.
// Exit 1 on any error, dead end or capped run.
static class Program
{
    static int Main(string[] args)
    {
        string start = null;
        int runs = 200, cap = 5000;
        ulong seed = 1;
        var paths = new List<string>();
        var external = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--start": start = args[++i]; break;
                case "--runs": runs = int.Parse(args[++i]); break;
                case "--seed": seed = ulong.Parse(args[++i]); break;
                case "--cap": cap = int.Parse(args[++i]); break;
                case "--external": external.AddRange(args[++i].Split(',')); break;
                default: paths.Add(args[i]); break;
            }
        }
        if (paths.Count == 0)
        {
            Console.Error.WriteLine("usage: SagaCheck [--start <seq>] [--runs N] [--seed S] [--cap N] <file.saga|dir>...");
            return 2;
        }

        var files = new List<SagaFile>();
        var externalTexts = new List<string> { string.Join("\n", external) };
        foreach (var p in paths)
        {
            if (Directory.Exists(p))
                foreach (var x in Directory.GetFiles(p, "external.txt", SearchOption.AllDirectories)) externalTexts.Add(File.ReadAllText(x));
            var list = Directory.Exists(p) ? Directory.GetFiles(p, "*.saga", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal).ToArray()
                : File.Exists(p) ? new[] { p } : null;
            if (list == null) { Console.Error.WriteLine(p + ": no such file or folder"); return 2; }
            foreach (var f in list) files.Add(SagaParser.Parse(File.ReadAllText(f), f));
        }

        var program = new SagaProgram(files);
        foreach (var t in externalTexts) program.AddExternal(t);
        var report = SagaValidator.Validate(program);
        foreach (var e in report.Errors) Console.WriteLine(e + " [error]");
        foreach (var w in report.Warnings) Console.WriteLine(w + " [warning]");
        Console.WriteLine(files.Count + " file(s), " + program.Count + " sequence(s), " + report.Errors.Count + " error(s), " + report.Warnings.Count + " warning(s)");

        bool deadEnds = false;
        if (start != null && runs > 0)
        {
            var bot = RandomWalker.RunMany(program, start, runs, seed, cap);
            Console.WriteLine("bot from " + start + " (seed " + seed + "): " + bot.Summary(program.Count));
            foreach (var kv in bot.Exits.OrderBy(k => k.Key, StringComparer.Ordinal)) Console.WriteLine("external exit x" + kv.Value + ": " + kv.Key);
            foreach (var kv in bot.DeadEnds.OrderBy(k => k.Key, StringComparer.Ordinal)) Console.WriteLine("dead end x" + kv.Value + ": " + kv.Key);
            var unseen = program.Sequences.Select(s => s.Id).Where(id => !bot.SequencesEntered.Contains(id)).OrderBy(id => id, StringComparer.Ordinal).ToList();
            if (unseen.Count > 0) Console.WriteLine("never entered: " + string.Join(", ", unseen));
            if (bot.CappedRuns > 0) Console.WriteLine("capped runs: " + bot.CappedRuns + " of " + bot.Runs + " hit the step cap (an endless loop?)");
            deadEnds = bot.Failed;
        }
        return report.Errors.Count > 0 || deadEnds ? 1 : 0;
    }
}
