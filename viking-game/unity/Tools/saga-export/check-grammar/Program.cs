using System;
using System.IO;
using System.Text.Json;
using Wolf.Story;

// Usage: dotnet run -- [path to out/grammar-strings.json]. Exit 1 if any string fails to parse.
static class Program
{
    static int Main(string[] args)
    {
        string file = args.Length > 0 ? args[0] : Path.Combine("..", "out", "grammar-strings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(file));
        int ok = 0, bad = 0;
        foreach (var kind in new[] { "conditions", "effects" })
        {
            int n = 0;
            foreach (var e in doc.RootElement.GetProperty(kind).EnumerateArray())
            {
                string text = e.GetProperty("text").GetString();
                try
                {
                    if (kind == "conditions") Condition.Parse(text).Test(new StoryState());
                    else Effects.Parse(text).Apply(new StoryState());
                    ok++; n++;
                }
                catch (Exception ex)
                {
                    bad++;
                    Console.WriteLine("FAIL " + kind + " at " + e.GetProperty("where").GetString() + ": " + ex.Message);
                }
            }
            Console.WriteLine(kind + ": " + n + " parsed");
        }
        Console.WriteLine(bad == 0 ? "grammar check: all " + ok + " strings parse" : "grammar check: " + bad + " failed, " + ok + " parsed");
        return bad == 0 ? 0 : 1;
    }
}
