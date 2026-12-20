using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Windows player of the build settings' scenes. Batch: -executeMethod Wolf.EditorTools.PlayerBuild.BuildBatch
    /// -buildout DIR [-wolfdev] [-buildnumber N] (-wolfdev adds the WOLF_DEV tools, such as the -wolfshots tour). Never a
    /// development build. Writes version.txt beside the exe for Box Hub (<see cref="Wolf.Release.BoxHubVersion"/>): the
    /// build number is -buildnumber, else the repository's commit count, so it rises with every commit.
    /// </summary>
    public static class PlayerBuild
    {
        public static void BuildBatch()
        {
            try
            {
                var args = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(args, "-buildout");
                if (i < 0 || i + 1 >= args.Length) throw new ArgumentException("-buildout DIR is required");
                var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = System.IO.Path.Combine(args[i + 1], "WolfOfTwoBloods.exe"),
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.None,
                    extraScriptingDefines = args.Contains("-wolfdev") ? new[] { "WOLF_DEV" } : null,
                };
                var report = BuildPipeline.BuildPlayer(options);
                if (report.summary.result == BuildResult.Succeeded)
                {
                    string line = Wolf.Release.BoxHubVersion.Line(BuildNumber(args));
                    File.WriteAllText(Path.Combine(args[i + 1], Wolf.Release.BoxHubVersion.FileName), line + "\n");
                    File.WriteAllText(Path.Combine(args[i + 1], "WolfOfTwoBloods_Data", Wolf.Release.BoxHubVersion.MarkerName), line + "\n");
                    UnityEngine.Debug.Log("[Build] version " + line);
                }
                UnityEngine.Debug.Log("[Build] " + report.summary.result + ", " + scenes.Length + " scene(s), " + report.summary.totalSize / (1024 * 1024) + " MB, " + report.summary.totalTime);
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
            }
            catch (Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static int BuildNumber(string[] args)
        {
            int i = Array.IndexOf(args, "-buildnumber");
            if (i >= 0 && i + 1 < args.Length) return int.Parse(args[i + 1]);
            try
            {
                var git = Process.Start(new ProcessStartInfo("git", "rev-list --count HEAD")
                {
                    WorkingDirectory = Application.dataPath, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true,
                });
                string count = git.StandardOutput.ReadToEnd().Trim();
                git.WaitForExit();
                if (git.ExitCode == 0 && int.TryParse(count, out int n)) return n;
            }
            catch (Exception) { /* no git here (a copy of the project): fall through */ }
            throw new ArgumentException("no -buildnumber and no git repository to count commits in: pass -buildnumber N");
        }
    }
}
