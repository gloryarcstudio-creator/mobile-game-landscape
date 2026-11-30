// Android build for GitHub Actions (game-ci/unity-builder calls TerraMir.Setup.CiBuild.Android).
// It prepares the project like the first open in Unity Hub, then builds a 64-bit APK
// to the path the builder passes in -customBuildPath.
using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TerraMir.Setup
{
    public static class CiBuild
    {
        const string AppId = "com.gloryarcstudio.terramir";

        public static void Android()
        {
            TerraMirSetup.Prepare();

            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, AppId);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;

            var version = Arg("-buildVersion");
            if (!string.IsNullOrEmpty(version) && version != "none") PlayerSettings.bundleVersion = version;
            if (int.TryParse(Arg("-androidVersionCode"), out var code) && code > 0) PlayerSettings.Android.bundleVersionCode = code;

            var path = Arg("-customBuildPath");
            if (string.IsNullOrEmpty(path)) path = "Builds/Android/TerraMir.apk";

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { TerraMirSetup.ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            });

            var summary = report.summary;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            // Lines starting with ::error:: become annotations on the GitHub check, which can be read without the full log.
            foreach (var step in report.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        Debug.Log("::error title=Unity build::" + OneLine(m.content));
            Debug.Log($"TerraMir build: {summary.result}, {summary.totalErrors} errors, {summary.totalSize / 1048576f:0.0} MB, {summary.totalTime.TotalMinutes:0.0} min -> {path}");
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.Log($"::error title=Unity build::Build {summary.result} with {summary.totalErrors} errors");
                EditorApplication.Exit(1);
            }
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }

        static string OneLine(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\r", " ").Replace("\n", " | ");
            return s.Length > 600 ? s.Substring(0, 600) + "…" : s;
        }
    }
}
