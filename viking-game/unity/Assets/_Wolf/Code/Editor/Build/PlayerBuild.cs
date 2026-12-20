using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>
    /// Windows player of the build settings' scenes. Batch: -executeMethod Wolf.EditorTools.PlayerBuild.BuildBatch
    /// -buildout DIR [-wolfdev] (-wolfdev adds the WOLF_DEV tools, such as the -wolfshots tour). Never a development build.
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
                Debug.Log("[Build] " + report.summary.result + ", " + scenes.Length + " scene(s), " + report.summary.totalSize / (1024 * 1024) + " MB, " + report.summary.totalTime);
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
